using Azure.Identity;
using DF.Helios.Integration.BL;
using DF.Helios.Integration.Helios.DTO;
using DF.Helios.Integration.Services;
using DF.Helios.Integration.Settings;
using DF.Helios.JHZ.Automaton.BO;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Graph;
using Serilog;
namespace DF.Helios.JHZ.Automaton;

/// <summary>
/// Test app for Sharepoint and helios integration.
/// </summary>
public class Program
{
    public static readonly Dictionary<string, int> states = new Dictionary<string, int>
{
    { "svobodný(-á)", 0 },
    { "ženatý(vdaná)", 1 },
    { "rozvedený(-á)", 2 },
    { "ovdovělý(-á)", 3 },
    { "druh(družka)", 4 },
    { "registr.partner", 5 },
    { "nezjištěno", 6 }
};

    public static readonly Dictionary<string, int> gender = new Dictionary<string, int>
{
    { "muž", 0 },
    { "žena", 1 },
    { "nezjištěno", 2 }
};


    private static async Task Main(string[] args)
    {
        try
        {
            IConfiguration configuration = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
                .Build();

            HeliosApiSettings settings = configuration.GetSection("HeliosApiSettings").Get<HeliosApiSettings>()
                ?? throw new InvalidOperationException("HeliosApiSettings section is missing from appsettings.json");
            SharePointSettings spSettings = configuration.GetSection("SharePointSettings").Get<SharePointSettings>()
                ?? throw new InvalidOperationException("SharePointSettings section is missing from appsettings.json");
            Log.Logger = new LoggerConfiguration()
                .WriteTo.Console()
                .WriteTo.File(
                    path: "logs/automaton-.log",
                    rollingInterval: RollingInterval.Day,
                    retainedFileCountLimit: 14)
                .CreateLogger();

            using ILoggerFactory loggerFactory = LoggerFactory.Create(builder => builder.AddSerilog());
            ILogger<HeliosRestApiClientService> logger = loggerFactory.CreateLogger<HeliosRestApiClientService>();
            ILogger<Program> appLogger = loggerFactory.CreateLogger<Program>();
            HeliosRestApiClientService heliosService = new HeliosRestApiClientService(settings, logger);

            var credential = new ClientSecretCredential(
                tenantId: spSettings.TenantId,
                clientId: spSettings.ClientId,
                clientSecret: spSettings.ClientSecret
            );

            var graphClient = new GraphServiceClient(credential);

            var site = await graphClient.Sites[spSettings.SiteUrl]
                .GetAsync();

            var items = await graphClient.Sites[site.Id]
                .Lists[spSettings.ListName]
                .Items
                .GetAsync(requestConfig =>
                {
                    requestConfig.QueryParameters.Expand = ["fields"];
                });

            foreach (var item in items.Value)
            {
                var spfields = item.Fields.AdditionalData;
                //if ((decimal)spfields["Id0"] != 18) { continue; }

                Dictionary<string, object> fields = new Dictionary<string, object>();
                foreach (var field in spfields.Select(q => q.Key))
                {
                    fields.Add(field, spfields[field]);
                }

                // Console.WriteLine($"\t{GetString(fields, "St_x00e1_tn_x00ed_p_x0159__x00ed")}");
                // continue;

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
                    newEmployee.RodinnyStav = states[GetString(fields, "Rodinn_x00fd_stav")];
                }

                if (!string.IsNullOrWhiteSpace(GetString(fields, "Pohlav_x00ed__x003a_")))
                {
                    string genderVal = GetString(fields, "Pohlav_x00ed__x003a_");
                    if (gender.ContainsKey(genderVal))
                    {
                        newEmployee.Pohlavi = gender[genderVal];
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
                Console.WriteLine();
                Console.WriteLine();

                foreach (var payloadItem in payload) { Console.WriteLine($"\t{payloadItem.Key}:{payloadItem.Value}"); }

                Console.WriteLine();
                Console.WriteLine();

                Console.Write("calling helios -> fill 205...");
                var request = new
                {
                    row = payload
                };
                var hid = await heliosService.PostToProtectedApiAsync<dynamic, HeliosNewObjectIdDto>($"api/v1/browses/data/{settings.DbName}/86", request);
                Console.WriteLine($"\t done\r{hid.Id}");

                

                // //Console.WriteLine(fields["Title"]);
                // Dictionary<string, object> allData = new Dictionary<string, object>();

                // foreach (var field in fields.Select(q => q.Key))
                // {
                //     if ((decimal)fields["Id0"] == 18)
                //     {
                //         Console.WriteLine($"\t{field}\t{fields[field]}");
                //     }
                //     allData.Add(field, fields[field]);
                // }
                // firstIteration = false;
                // Console.WriteLine();
                // Console.WriteLine();
                //Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(allData));
            }
        }
        catch (Exception generalEx)
        {
            Console.WriteLine("General Error");
            Console.WriteLine(generalEx.Message);
            Console.WriteLine();
            Console.WriteLine(generalEx.ToString());
        }
    }


    private static string? GetCountryISO(Dictionary<string, object> fields, string key)
    {
        if (fields.TryGetValue(key, out var value) && value is not null)
        {
            if (HeliosCountries.NAME2ISO.ContainsKey(value.ToString() ?? ""))
            {
                return HeliosCountries.NAME2ISO[value.ToString() ?? ""];
            }
            else
            {
                return null;
            }
        }
        else
        {
            return null;
        }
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