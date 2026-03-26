using Azure.Identity;
using DF.Helios.Integration.BL;
using DF.Helios.Integration.Helios.DTO;
using DF.Helios.Integration.Services;
using DF.Helios.Integration.Settings;
using DF.Helios.JHZ.Automaton.BO;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.Graph;

namespace DF.Helios.JHZ.Automaton;

/// <summary>
/// Service worker hosting automaton
/// </summary>
public class Worker : BackgroundService
{
    /// <summary>
    /// Mariage status in Helios
    /// </summary>
    public static readonly Dictionary<string, int> States = new Dictionary<string, int>
    {
        { "svobodný(-á)", 0 },
        { "ženatý(vdaná)", 1 },
        { "rozvedený(-á)", 2 },
        { "ovdovělý(-á)", 3 },
        { "druh(družka)", 4 },
        { "registr.partner", 5 },
        { "nezjištěno", 6 }
    };

    /// <summary>
    /// Gender types in Helios
    /// </summary>
    public static readonly Dictionary<string, int> Gender = new Dictionary<string, int>
    {
        { "muž", 0 },
        { "žena", 1 },
        { "nezjištěno", 2 }
    };

    private readonly HeliosApiSettings _heliosSettings;
    private readonly SharePointSettings _spSettings;
    private readonly AutomatonSettings _automatonSettings;
    private readonly HeliosRestApiClientService _heliosService;
    private readonly ILogger<Worker> _logger;

    /// <summary>
    /// Create instnace of worker service
    /// </summary>
    /// <param name="heliosSettings">settings for helios api communication</param>
    /// <param name="spSettings">setting for estabilish sharepoint connection and get data</param>
    /// <param name="automatonSettings">this service settings</param>
    /// <param name="heliosService">http helios api client</param>
    /// <param name="logger">logger</param>
    public Worker(
        IOptions<HeliosApiSettings> heliosSettings,
        IOptions<SharePointSettings> spSettings,
        IOptions<AutomatonSettings> automatonSettings,
        HeliosRestApiClientService heliosService,
        ILogger<Worker> logger)
    {
        _heliosSettings = heliosSettings.Value;
        _spSettings = spSettings.Value;
        _automatonSettings = automatonSettings.Value;
        _heliosService = heliosService;
        _logger = logger;
    }
    
    /// <inheritdoc/>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await RunAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled error during sync run");
            }

            await Task.Delay(TimeSpan.FromMinutes(_automatonSettings.IntervalMinutes), stoppingToken);
        }
    }

    private async Task RunAsync(CancellationToken stoppingToken)
    {
        var credential = new ClientSecretCredential(
            tenantId: _spSettings.TenantId,
            clientId: _spSettings.ClientId,
            clientSecret: _spSettings.ClientSecret
        );

        var graphClient = new GraphServiceClient(credential);

        var site = await graphClient.Sites[_spSettings.SiteUrl]
            .GetAsync(cancellationToken: stoppingToken);

        var items = await graphClient.Sites[site.Id]
            .Lists[_spSettings.ListName]
            .Items
            .GetAsync(
                requestConfig => { requestConfig.QueryParameters.Expand = ["fields"]; },
                cancellationToken: stoppingToken);

        foreach (var item in items.Value)
        {
            if (stoppingToken.IsCancellationRequested) break;

            var spfields = item.Fields.AdditionalData;

            Dictionary<string, object> fields = new Dictionary<string, object>();
            foreach (var field in spfields.Select(q => q.Key))
            {
                fields.Add(field, spfields[field]);
            }

            TabCisZam newEmployee = new TabCisZam();
            // Personal identity
            newEmployee.Prijmeni = GetString(fields, "P_x0159__x00ed_jmen_x00ed_");
            newEmployee.Jmeno = GetString(fields, "Jm_x00e9_no");
            newEmployee.RodnePrijmeni = GetString(fields, "Rodn_x00e9_p_x0159__x00ed_jmen_x");
            newEmployee.DatumNarozeni = GetDateTime(fields, "Datumnarozen_x00ed_");
            newEmployee.MistoNarozeni = GetString(fields, "M_x00ed_stonarozen_x00ed_");
            //newEmployee.RodneCislo = GetString(fields, "Rodn_x00e9__x010d__x00ed_slo");
            newEmployee.RodneCislo = "830915/3578";

            if (!string.IsNullOrWhiteSpace(GetString(fields, "Rodinn_x00fd_stav")))
            {
                newEmployee.RodinnyStav = States[GetString(fields, "Rodinn_x00fd_stav")];
            }

            if (!string.IsNullOrWhiteSpace(GetString(fields, "Pohlav_x00ed__x003a_")))
            {
                string genderVal = GetString(fields, "Pohlav_x00ed__x003a_");
                if (Gender.ContainsKey(genderVal))
                {
                    newEmployee.Pohlavi = Gender[genderVal];
                }
            }

            // Identity documents
            newEmployee.StatniPrislus = GetCountryISO(fields, "St_x00e1_tn_x00ed_p_x0159__x00ed");
            newEmployee.CisloOP = GetString(fields, "_x010c__x00ed_sloOP_x002f_pasu");
            //newEmployee.PL = GetDateTime(fields, "Platnostdo_x003a_");

            // Address — permanent
            newEmployee.AdrTrvUlice = GetString(fields, "Ulice");
            newEmployee.AdrTrvPopCislo = GetString(fields, "_x010c__x00ed_slodomu");
            newEmployee.AdrTrvMisto = GetString(fields, "Obec_x002d__x010d__x00e1_stobce");
            newEmployee.AdrTrvPSC = GetString(fields, "PS_x010c_");
            newEmployee.AdrTrvZeme = GetCountryISO(fields, "St_x00e1_t");

            // Bank
            //newEmployee.CisloUctu = GetString(fields, "_x010c__x00ed_slo_x00fa__x010d_t");
            //newEmployee.IDUstavu = GetString(fields, "Banka");

            // Employment
            //newEmployee.Stredisko = GetString(fields, "_x00da_tvar_x002f_st_x0159_edisk");
            //newEmployee.Zakazka = GetString(fields, "_x010c__x00ed_slozak_x00e1_zky_x");
            //newEmployee.NakladovyOkruh = GetString(fields, "N_x00e1_kladov_x00fd_okruh_x003a");

            var payload = newEmployee.GetHeliosMappedProperties();
            var request = new { row = payload };
            var hid = await _heliosService.PostToProtectedApiAsync<dynamic, HeliosNewObjectIdDto>(
                $"api/v1/browses/data/{_heliosSettings.DbName}/86", request);
        }
    }

    private static string? GetCountryISO(Dictionary<string, object> fields, string key)
    {
        if (fields.TryGetValue(key, out var value) && value is not null)
        {
            if (HeliosCountries.NAME2ISO.ContainsKey(value.ToString() ?? ""))
                return HeliosCountries.NAME2ISO[value.ToString() ?? ""];
        }
        return null;
    }

    private static string? GetString(Dictionary<string, object> fields, string key)
    {
        if (fields.TryGetValue(key, out var value) && value is not null)
            return value.ToString();
        return null;
    }

    private static DateTime? GetDateTime(Dictionary<string, object> fields, string key)
    {
        if (fields.TryGetValue(key, out var value) && value is not null)
        {
            if (value is DateTime dt)
                return dt;
            if (DateTime.TryParse(value.ToString(), out var parsed))
                return parsed;
        }
        return null;
    }
}
