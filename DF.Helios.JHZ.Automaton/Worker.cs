using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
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
using Microsoft.Graph.Models;
using Microsoft.Graph.Users.Item.SendMail;

namespace DF.Helios.JHZ.Automaton;

/// <summary>
/// Service worker hosting automaton
/// </summary>
public class Worker : BackgroundService
{
    private readonly HeliosApiSettings _heliosSettings;
    private readonly SharePointSettings _spSettings;
    private readonly AutomatonSettings _automatonSettings;
    private readonly HeliosRestApiClientService _heliosService;
    private readonly ILogger<Worker> _logger;

    private GraphServiceClient graphClient;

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
                this._logger.LogInformation("Checking SharePoint records for new items 2 process");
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
        try
        {
            var credential = new ClientSecretCredential(
                tenantId: _spSettings.TenantId,
                clientId: _spSettings.ClientId,
                clientSecret: _spSettings.ClientSecret
            );

            this.graphClient = new GraphServiceClient(credential);

            var site = await graphClient.Sites[_spSettings.SiteUrl]
                .GetAsync(cancellationToken: stoppingToken);

            var items = await graphClient.Sites[site.Id]
                .Lists[_spSettings.ListName]
                .Items
                .GetAsync(
                    requestConfig =>
                    {
                        requestConfig.QueryParameters.Expand = ["fields"];
                        requestConfig.QueryParameters.Filter = $"fields/{ResolveKey("PrevedenoDoHelios")} eq false or fields/{ResolveKey("PrevedenoDoHelios")} eq null";
                        requestConfig.Headers.Add("Prefer", "HonorNonIndexedQueriesWarningMayFailRandomly");
                    },
                    cancellationToken: stoppingToken);

            //get all column names + debug data
            /*
            var columns = await graphClient.Sites[site.Id]
                .Lists[_spSettings.ListName]
                .Columns
                .GetAsync(cancellationToken: stoppingToken);

            Dictionary<string, string> columnsTranslator = columns.Value.ToDictionary(k => k.Name, v => v.DisplayName);
            foreach (var spitem in items.Value)
            {
                if (spitem.Id != "134") { continue; }
                var spfields2 = spitem.Fields.AdditionalData;

                StringBuilder sb = new StringBuilder();
                int counter = 0;
                foreach (var col in columnsTranslator)
                {
                    if (spfields2.ContainsKey(col.Key))
                    {
                        if (col.Key == "Datumnarozen_x00ed_")
                        {
                            Dictionary<string, object> data = new Dictionary<string, object>();
                            data.Add("Datumnarozen_x00ed_", spfields2[col.Key]);
                            sb.AppendLine($"{col.Value}[{col.Key}]->type {GetDateTime(data, "Datumnarozen_x00ed_")}");
                        }
                        else
                        {
                            sb.AppendLine($"{col.Value}[{col.Key}]->{spfields2[col.Key]}");
                        }
                        counter++;
                    }
                    else
                    {
                        sb.AppendLine($"{col.Value}[{col.Key}]-> ---null---");
                    }
                }

                File.WriteAllText(Path.Combine("/Users/polenius/Work/df/aseta/sample_payloads", $"{counter}_{spitem.Id}.txt"), sb.ToString());
            }
            return;
            */

            foreach (var item in items.Value)
            {
                if (stoppingToken.IsCancellationRequested) break;

                string employeeName = "???";

                try
                {
                    this._logger.LogInformation($"Start processing of record with sp id {item.Id}");
                    var spfields = item.Fields.AdditionalData;

                    Dictionary<string, object> fields = new Dictionary<string, object>();
                    foreach (var field in spfields.Select(q => q.Key))
                    {
                        fields.Add(field, spfields[field]);
                    }

                    employeeName = $"{GetString(fields, "Jm_x00e9_no")} {GetString(fields, "P_x0159__x00ed_jmen_x00ed_")}";

                    string dbName = _heliosSettings.DbName;
                    if (!string.IsNullOrWhiteSpace(GetString(fields, "Spole_x010d_nost_x003a_")))
                    {
                        string? db = DbMapper.GetDatabaseName(_automatonSettings.DatabaseMapping, GetString(fields, "Spole_x010d_nost_x003a_") ?? "", false);
                        if (db != null)
                        {
                            dbName = db;
                        }
                        else
                        {
                            this._logger.LogWarning($"No db name for company {GetString(fields, "Spole_x010d_nost_x003a_")} -> using default {dbName}");
                        }
                    }
                    else
                    {
                        throw new Exception("No company value in form - cannot determine db to use");
                    }

                    if (this._automatonSettings.IsTestMode)
                    {
                        this._logger.LogInformation($"TEST MODE -> real db will be {dbName}");
                        dbName = _heliosSettings.DbName;
                    }
                    else
                    {
                        this._logger.LogInformation($"using db {dbName}");
                    }

                    List<string> errorLog = new List<string>();

                    string rc = GetString(fields, "Rodn_x00e9__x010d__x00ed_slo") ?? "";
                    //test if we have. already this RC
                    bool isNewRc = true;
                    int? employeeSYSID = null;
                    if (!string.IsNullOrWhiteSpace(rc))
                    {
                        var callRes = await this._heliosService.CallProtectedApiAsync<HeliosListResponseDto<TabCisZam>>($"api/v1/browses/data/{dbName}/86?filter=TabCisZam.RodneCislo like '{rc}'");
                        if (callRes.Count > 0)
                        {
                            employeeSYSID = callRes.Rows.First().Row.ID;
                            this._logger.LogWarning($"EMAIL: Zaměstnanace s tímto RČ už existuje, aktualizujeme [SYSID:{employeeSYSID}]");
                            errorLog.Add($"Zaměstnanace s tímto RČ už existuje, aktualizujeme");
                            isNewRc = false;
                        }
                    }

                    TabCisZam newEmployee = new TabCisZam();
                    // Personal identity
                    newEmployee.Prijmeni = GetString(fields, "P_x0159__x00ed_jmen_x00ed_");
                    newEmployee.Jmeno = GetString(fields, "Jm_x00e9_no");
                    newEmployee.RodnePrijmeni = GetString(fields, "Rodn_x00e9_p_x0159__x00ed_jmen_x");
                    newEmployee.DatumNarozeni = GetDateTime(fields, "Datumnarozen_x00ed_");
                    newEmployee.MistoNarozeni = GetString(fields, "M_x00ed_stonarozen_x00ed_");
                    newEmployee.RodneCislo = rc;
                    newEmployee.Narodnost = GetString(fields, "N_x00e1_rodnost") ?? "";
                    newEmployee.StatNarozeni = GetCountryISO(fields, "Zem_x011b_narozen_x00ed_") ?? "";
                    if (!string.IsNullOrWhiteSpace(GetString(fields, "Rodinn_x00fd_stav")))
                    {
                        newEmployee.RodinnyStav = HeliosSupportLists.MARIAGESTATE2CODE[GetString(fields, "Rodinn_x00fd_stav")];
                    }

                    if (!string.IsNullOrWhiteSpace(GetString(fields, "Pohlav_x00ed__x003a_")))
                    {
                        string genderVal = GetString(fields, "Pohlav_x00ed__x003a_");
                        if (HeliosSupportLists.GENDER2CODE.ContainsKey(genderVal))
                        {
                            newEmployee.Pohlavi = HeliosSupportLists.GENDER2CODE[genderVal];
                        }
                    }

                    // Identity documents
                    string rawForeignFlag = GetString(fields, "Jsteciz_x00ed_st_x00e1_tn_x00ed_") ?? "NE";

                    newEmployee.StatniPrislus = GetCountryISO(fields, "St_x00e1_tn_x00ed_p_x0159__x00ed");
                    if (rawForeignFlag == "NE")
                    {
                        newEmployee.CisloOP = GetString(fields, "_x010c__x00ed_sloOP_x002f_pasu_C");
                        newEmployee.PlatnostOp = GetDateTime(fields, "PlatnostOP_x002f_pasu_CZ");
                    }
                    else
                    {
                        newEmployee.CisloPasu = GetString(fields, "_x010c__x00ed_sloOP_x002f_pasu");
                        newEmployee.PlatnostPasu = GetDateTime(fields, "PlatnostOP_x002f_pasu_CZ");
                        newEmployee.PasCountry = GetCountryISO(fields, "St_x00e1_tvyd_x00e1_n_x00ed__x000");
                        //newEmployee.SSN = GetString(fields, "Eviden_x010d_n_x00ed__x010d__x00");
                        //newEmployee.FRC = GetString(fields, "Eviden_x010d_n_x00ed__x010d__x00");
                        newEmployee.FRC = rc;
                    }

                    // Driving license
                    newEmployee.DrivingLicense = GetString(fields, "_x0158_idi_x010d_sk_x00fd_pr_x010");
                    //newEmployee.DrivingLicenseValid = GetDateTime(fields, "PlatnostOP_x002f_pasu_CZ");

                    // Address — permanent
                    newEmployee.AdrTrvUlice = GetString(fields, "Ulice");
                    newEmployee.AdrTrvPopCislo = GetString(fields, "_x010c__x00ed_slodomu");
                    newEmployee.AdrTrvOrCislo = GetString(fields, "_x010c__x00ed_sloeviden_x010d_n_") ?? "";
                    newEmployee.AdrTrvMisto = GetString(fields, "Obec_x002d__x010d__x00e1_stobce");
                    string zip = GetString(fields, "PS_x010c_") ?? "";
                    if (!string.IsNullOrWhiteSpace(zip))
                    {
                        string formattedZip2 = zip;
                        if (formattedZip2.Length >= 5)
                        {
                            formattedZip2 = $"{zip.Substring(0, 3)} {zip.Substring(3)}";
                        }
                        newEmployee.AdrTrvPSC = formattedZip2;
                    }
                    newEmployee.AdrTrvZeme = GetCountryISO(fields, "St_x00e1_t");

                    // Address — contact
                    newEmployee.AdrKorUlice = GetString(fields, "Ulice1");
                    newEmployee.AdrKorPopCislo = GetString(fields, "_x010c__x00ed_slodomu1");
                    newEmployee.AdrKorOrCislo = GetString(fields, "_x010c__x00ed_sloeviden_x010d_n_1") ?? "";
                    newEmployee.AdrKorMisto = GetString(fields, "Obec_x002d__x010d__x00e1_stobce1");
                    string zip2 = GetString(fields, "PS_x010c_1") ?? "";
                    string formattedZip = zip2;
                    if (!string.IsNullOrWhiteSpace(zip2))
                    {
                        if (formattedZip.Length >= 5)
                        {
                            formattedZip = $"{zip2.Substring(0, 3)} {zip2.Substring(3)}";
                        }
                        newEmployee.AdrKorPSC = formattedZip;
                    }
                    newEmployee.AdrKorZeme = GetCountryISO(fields, "St_x00e1_t1");

                    // Address — contact - duplicate requested by customer
                    newEmployee.AdrPrechUlice = GetString(fields, "Ulice1");
                    newEmployee.AdrPrechPopCislo = GetString(fields, "_x010c__x00ed_slodomu1");
                    newEmployee.AdrPrechOrCislo = GetString(fields, "_x010c__x00ed_sloeviden_x010d_n_1") ?? "";
                    newEmployee.AdrPrechMisto = GetString(fields, "Obec_x002d__x010d__x00e1_stobce1");
                    if (!string.IsNullOrWhiteSpace(zip2))
                    {
                        newEmployee.AdrPrechPSC = formattedZip;
                    }
                    newEmployee.AdrPrechZeme = GetCountryISO(fields, "St_x00e1_t1");

                    // Bank
                    //newEmployee.CisloUctu = GetString(fields, "_x010c__x00ed_slo_x00fa__x010d_t");
                    //newEmployee.IDUstavu = GetString(fields, "Banka");

                    // Employment


                    //todo match list in helios
                    // newEmployee.Stredisko = "00100003001";
                    // newEmployee.Zakazka = "1100230867";

                    //test existence
                    string? rawCostCenter = GetString(fields, "N_x00e1_kladov_x00fd_okruh_x003a");
                    if (!string.IsNullOrWhiteSpace(rawCostCenter))
                    {
                        var callRes = await this._heliosService.CallProtectedApiAsync<HeliosListResponseDto<object>>($"api/v1/browses/data/{dbName}/82?filter=TabNakladovyOkruh.Cislo like '{rawCostCenter}'");
                        if (callRes.Count > 0)
                        {
                            newEmployee.NakladovyOkruh = rawCostCenter;
                        }
                        else
                        {
                            this._logger.LogWarning($"EMAIL: Nakladove stredisko {rawCostCenter} v db {dbName} nenalezeno");
                            errorLog.Add($"Nakladove stredisko {rawCostCenter} v db {dbName} nenalezeno");
                        }
                    }
                    string? rawOrder = GetString(fields, "_x010c__x00ed_slozak_x00e1_zky_x");
                    if (!string.IsNullOrWhiteSpace(rawOrder))
                    {
                        var callRes = await this._heliosService.CallProtectedApiAsync<HeliosListResponseDto<object>>($"api/v1/browses/data/{dbName}/59?filter=TabZakazka.CisloZakazky like '{rawOrder}'");
                        if (callRes.Count > 0)
                        {
                            newEmployee.Zakazka = rawOrder;
                        }
                        else
                        {
                            this._logger.LogWarning($"EMAIL: Zakazka {rawOrder} v db {dbName} nenalezena");
                            errorLog.Add($"Zakazka {rawOrder} v db {dbName} nenalezena");
                        }
                    }

                    //REQESTED REMOVE BY ASETA
                    // string? rawDepartment = GetString(fields, "_x00da_tvar_x002f_st_x0159_edisk");
                    // if (!string.IsNullOrWhiteSpace(rawDepartment))
                    // {
                    //     // get period info
                    //     var periods = await this._heliosService.CallProtectedApiAsync<HeliosListResponseDto<TabObdobi>>($"api/v1/browses/data/{dbName}/72?filter=TabObdobi.DatumUzaverky is null");

                    //     var callRes = await this._heliosService.CallProtectedApiAsync<HeliosListResponseDto<object>>($"api/v1/browses/data/{dbName}/4?period={periods.Rows.Max(q => q.Row.ID)}&filter=TabStrom.Cislo like '{rawDepartment}'");
                    //     if (callRes.Count > 0)
                    //     {
                    //         newEmployee.Stredisko = rawDepartment;
                    //     }
                    //     else
                    //     {
                    //         this._logger.LogWarning($"EMAIL: Stredisko {rawDepartment} v db {dbName} nenalezena");
                    //         errorLog.Add($"Stredisko {rawDepartment} v db {dbName} nenalezena");
                    //     }
                    // }


                    // profese se neresi -> helios api neumi
                    // string? position = GetString(fields, "Pracovn_x00ed_pozice_x003a_");
                    // if (!string.IsNullOrWhiteSpace(position))
                    // {
                    //     //newEmployee.Position = position;
                    //     newEmployee.Position = "602";
                    // }


                    if (isNewRc)
                    {
                        // get all employee numbers and find first free
                        var existingEmployes = await this._heliosService.CallProtectedApiAsync<HeliosListResponseDto<TabCisZam>>($"api/v1/browses/data/{dbName}/86?select=TabCisZam.Cislo");
                        int counter = this._automatonSettings.InitialEmployeeNumber;
                        while (existingEmployes.Rows.Select(q => q.Row.PersonalNumber).OrderBy(q => q).Contains(counter))
                        {
                            counter++;
                        }

                        newEmployee.PersonalNumber = counter;
                    }

                    var payload = newEmployee.GetHeliosMappedProperties();
                    var request = new { row = payload };
                    this._logger.LogDebug($"Item {item.Id} -> calling helios - create record on view 86");
                    if (isNewRc)
                    {
                        employeeSYSID = (await _heliosService.PostToProtectedApiAsync<dynamic, HeliosNewObjectIdDto>(
                            $"api/v1/browses/data/{dbName}/86", request)).Id;
                    }
                    else
                    {
                        await _heliosService.PutToProtectedApiAsync<dynamic, HeliosNewObjectIdDto>(
                                                    $"api/v1/browses/data/{dbName}/86/{employeeSYSID}", request);
                    }
                    this._logger.LogInformation($"Item {item.Id} -> record in TabCisZam {(isNewRc ? "created" : "updated")} with helios id {employeeSYSID}");

                    // contacts
                    // email
                    string? rawemail = GetString(fields, "E_x002d_mail_x003a_");

                    if (!string.IsNullOrWhiteSpace(rawemail))
                    {
                        // manage update query if needed
                        int? mailrecId = null;
                        if (!isNewRc)
                        {
                            var callRes = await this._heliosService.CallProtectedApiAsync<HeliosListResponseDto<TabKontakty>>($"api/v1/browses/data/{dbName}/116?filter=TabKontakty.IDCisZam={employeeSYSID ?? -1} and TabKontakty.Druh=10");
                            if (callRes.Count > 0)
                            {
                                mailrecId = callRes.Rows.First().Row.ID;
                            }
                            this._logger.LogInformation($"Email update - {mailrecId != null}");
                        }
                        Dictionary<string, object> contactPayload = new Dictionary<string, object>()
                        {
                            {"TabKontakty.IDCisZam",employeeSYSID??-1},
                            {"TabKontakty.Spojeni",rawemail},
                            {"TabKontakty.Kam",0},
                            {"TabKontakty.Druh",10},
                            {"TabKontakty.IDHromProEMailDef",1}
                        };
                        request = new
                        {
                            row = contactPayload
                        };
                        try
                        {
                            if (mailrecId == null)
                            {
                                await this._heliosService.PostToProtectedApiAsync<dynamic, HeliosNewObjectIdDto>($"api/v1/browses/data/{dbName}/116", request);
                            }
                            else
                            {
                                await this._heliosService.PutToProtectedApiAsync<dynamic, HeliosNewObjectIdDto>($"api/v1/browses/data/{dbName}/116/{mailrecId}", request);
                            }
                        }
                        catch (Exception semiEx)
                        {
                            this._logger.LogError(semiEx, "Failed to create associated email record");
                            errorLog.Add($"Nepodařilo se nastavit email");
                        }
                    }

                    // telefon
                    string? rawphone = GetString(fields, "Telefon_x003a_");
                    if (!string.IsNullOrWhiteSpace(rawphone))
                    {
                        // manage update query if needed
                        int? phonerecId = null;
                        if (!isNewRc)
                        {
                            var callRes = await this._heliosService.CallProtectedApiAsync<HeliosListResponseDto<TabKontakty>>($"api/v1/browses/data/{dbName}/116?filter=TabKontakty.IDCisZam={employeeSYSID ?? -1} and TabKontakty.Druh=2");
                            if (callRes.Count > 0)
                            {
                                phonerecId = callRes.Rows.First().Row.ID;
                            }
                            this._logger.LogInformation($"Phone update - {phonerecId != null}");
                        }
                        Dictionary<string, object> contactPayload = new Dictionary<string, object>()
                        {
                            {"TabKontakty.IDCisZam",employeeSYSID??-1},
                            {"TabKontakty.Spojeni",rawphone},
                            {"TabKontakty.Kam",0},
                            {"TabKontakty.Druh",2}
                        };
                        request = new
                        {
                            row = contactPayload
                        };
                        try
                        {
                            if (phonerecId == null)
                            {
                                await this._heliosService.PostToProtectedApiAsync<dynamic, HeliosNewObjectIdDto>($"api/v1/browses/data/{dbName}/116", request);
                            }
                            else
                            {
                                await this._heliosService.PutToProtectedApiAsync<dynamic, HeliosNewObjectIdDto>($"api/v1/browses/data/{dbName}/116/{phonerecId}", request);
                            }
                        }
                        catch (Exception semiEx)
                        {
                            this._logger.LogError(semiEx, "Failed to create associated phone record");
                            errorLog.Add($"Nepodařilo se nastavit telefon");
                        }
                    }

                    await this.SendEmail(employeeName, true, errorLog, stoppingToken);
                }
                catch (Exception itemFailEx)
                {
                    this._logger.LogError(itemFailEx, $"Failed to create helios record for item {item.Id} - {itemFailEx.Message}");
                    // send error email
                    await this.SendEmail(employeeName, false, new List<string>() { itemFailEx.Message }, stoppingToken);
                }

                // mark in sp
                try
                {
                    var markFields = new FieldValueSet();
                    markFields.AdditionalData = new Dictionary<string, object> { { ResolveKey("PrevedenoDoHelios"), true } };
                    await graphClient.Sites[site.Id]
                        .Lists[_spSettings.ListName]
                        .Items[item.Id]
                        .Fields
                        .PatchAsync(markFields, cancellationToken: stoppingToken);
                }
                catch (Exception updateex)
                {
                    this._logger.LogError(updateex, "Cannot update item in sp");
                }
            }
        }
        catch (Exception sharepointEx)
        {
            this._logger.LogError(sharepointEx, $"Failed to handle SharePoint data get - {sharepointEx.Message}");
        }
    }

    private async Task SendEmail(string name, bool recordCreated, List<string> errMessages, CancellationToken stoppingToken)
    {
        if (!this._automatonSettings.EnableEmailing)
        {
            this._logger.LogDebug("Email Send Disabled, skipping mail send");
            return;
        }
        string status = "OK";
        if (recordCreated && errMessages.Count > 0)
        {
            status = "Založeno se změnami";
        }
        else if (!recordCreated)
        {
            status = "nepodařilo se založit záznam";
        }

        string contentDetail = "<p>";
        if (recordCreated)
        {
            if (errMessages.Count > 0)
            {
                contentDetail += "<span style='color:Orange'>položka založena, níže seznam problematikcých hodnot<span><br/>";
                contentDetail += "<ul>";
                contentDetail += $"{string.Join("", errMessages.Select(q => $"<li>{q}</li>"))}";
                contentDetail += "</ul>";
            }
            else
            {
                contentDetail += "<span style='color:MediumSeaGreen'>vše v pořádku</span>";
            }
        }
        else
        {
            contentDetail += $"chyba vrácená helios: <span style='color:Tomato'>{string.Join("<br/>", errMessages)}</span>";
        }
        contentDetail += "</p>";

        await graphClient.Users[this._automatonSettings.NotifEmailSender]
            .SendMail
            .PostAsync(new SendMailPostRequestBody
            {
                Message = new Message
                {
                    Subject = string.Format(this._automatonSettings.MotifEmailSubject, status),
                    Body = new ItemBody
                    {
                        ContentType = BodyType.Html,
                        Content = $"<p>Importovaný zaměstnanec: <i>{name}</i></p><br/><br/>{contentDetail}"
                    },
                    ToRecipients = new List<Recipient>(this._automatonSettings.NotifEmailRecipients.Select(q => new Recipient() { EmailAddress = new EmailAddress() { Address = q } })),
                    BccRecipients = new List<Recipient>() { new Recipient() { EmailAddress = new EmailAddress() { Address = "jindrich.brezina@datafriends.cz" } } }
                },
                SaveToSentItems = false
            },
            cancellationToken: stoppingToken);
        this._logger.LogInformation("notification email sent");
    }
    private string ResolveKey(string key) =>
        _automatonSettings.FieldNameMapping.TryGetValue(key, out var mapped) ? mapped : key;

    private string? GetCountryISO(Dictionary<string, object> fields, string key)
    {
        if (fields.TryGetValue(ResolveKey(key), out var value) && value is not null)
        {
            if (HeliosSupportLists.COUNTRYNAME2ISO.ContainsKey(value.ToString() ?? ""))
                return HeliosSupportLists.COUNTRYNAME2ISO[value.ToString() ?? ""];
        }
        return null;
    }

    private string? GetString(Dictionary<string, object> fields, string key)
    {
        this._logger.LogDebug($"orig key:{key}, translated:{ResolveKey(key)}");
        if (fields.TryGetValue(ResolveKey(key), out var value) && value is not null)
            return value.ToString();
        return null;
    }

    private DateTime? GetDateTime(Dictionary<string, object> fields, string key)
    {
        if (fields.TryGetValue(ResolveKey(key), out var value) && value is DateTime dt)
        {
            // SharePoint date-only fields are stored as midnight local time in UTC.
            // Adding 12 hours before taking the date avoids historical DST rule discrepancies.
            return dt.AddHours(12).Date;
        }
        return null;
    }
}
