using DF.Helios.HelperAPI.BL;
using DF.Helios.Integration.BL;

namespace DF.Helios.HelperAPI.DTO;

public class NewOrderDto
{
    /// <summary>
    /// Customer id (TabCisOrg.ID) if available
    /// </summary>
    [HeliosName("TabDokladyZbozi.CisloOrg")]
    public int? CustomerId { get; set; }

    /// <summary>
    /// Delivery place (TabCisOrg.ID)
    /// </summary>
    [HeliosName("TabDokladyZbozi.MistoUrceni")]
    public int? DeliveryPlaceOrgId { get; set; }

    /// <summary>
    /// Delivery place (TabCisOrg.ID)
    /// </summary>
    [HeliosName("TabDokladyZbozi.KontaktOsoba")]
    public int? ContactPersonId { get; set; }

    /// <summary>
    /// Simplified customer data for non registered customers
    /// </summary>
    public SimplifiedCustomerData? SimplifiedCustomerData { get; set; }

    /// <summary>
    /// List of items (id,amount) on order. Item is identified by ID (TabKmenZbozi.ID)
    /// </summary>
    public List<OrderItem> Items { get; set; } = new List<OrderItem>();

    /// <summary>
    /// Selected transport mode - id int value
    /// </summary>    
    public int TransportTypeId { get; set; }

    /// <summary>
    /// Selected transport mode - text value
    /// </summary>    
    [HeliosName("TabDokladyZbozi.FormaDopravy")]
    public string TransportType
    {
        get
        {
            var transportTypes = new Dictionary<int, string>
            {
                { 1, "vozidlem dodavatele" },
                { 2, "vlastní doprava" },
                { 3, "přepravní službou" },
                { 4, "EXW" },
                { 5, "elektronicky" },
                { 7, "osobní odběr Litoměřice" },
                { 8, "osobní odběr Brno" },
                { 9, "2" },
                { 10, "osobní odběr Vrbičany" }
            };

            return transportTypes[this.TransportTypeId];
        }
    }

    /// <summary>
    /// Selected payment mode - id int value
    /// </summary>    
    public int PaymentTypeId { get; set; }

    /// <summary>
    /// Selected payment mode - text value
    /// </summary>    
    [HeliosName("TabDokladyZbozi.FormaUhrady")]
    public string PaymentType
    {
        get
        {
            var paymentTypes = new Dictionary<int, string>
            {
                { 1, "platebním příkazem" },
                { 2, "hotově" },
                { 3, "inkasem" },
                { 4, "NEPLAŤTE" },
                { 6, "dobírkou" },
                { 7, "platební kartou" },
                { 8, "payment order" },
                { 9, "zálohově" },
                { 11, "na fakturu se splatností" },
                { 12, "platební brána - online" }
            };

            return paymentTypes[this.PaymentTypeId];
        }
    }

    /*
        Kontaktní osoba – není vyplněno
    */

    /// <summary>
    /// TabDokladyZbozi.CisloZakazky, counted value from <see cref="Accountant"/>
    /// </summary>
    [HeliosName("TabDokladyZbozi.CisloZakazky")]
    public string OrderNr { get { return this.Accountant.ToString().First().ToString(); } }

    /// <summary>
    /// Order id created by eshop
    /// </summary>
    [HeliosName("TabDokladyZbozi.NavaznaObjednavka")]
    public string EshopOrderId { get; set; }

    /// <summary>
    /// Optional order Note
    /// </summary>
    [HeliosName("TabDokladyZbozi.Poznamka")]
    public string? Note { get; set; }

    /// <summary>
    /// Object with delivery address - optional if differs from invoice address
    /// </summary>
    public Address? ShippingAddress { get; set; }

    /*
    /// <summary>
    /// Object with invoice address - optional if not set customer address is used
    /// </summary>
    public Address? InvoicingAddress { get; set; }
    */

    /// <summary>
    /// Accounting unit (NakladoveStredisko)
    /// </summary>
    [HeliosName("TabDokladyZbozi.StredNaklad")]
    public int Accountant { get; set; }

    /// <summary>
    /// Numbering sequence (Rada)
    /// </summary>
    [HeliosName("TabDokladyZbozi.RadaDokladu")]
    public int Sequence { get; set; }

    /// <summary>
    /// Warehouse ID for order fulfillment (IDSklad)
    /// </summary>
    [HeliosName("TabDokladyZbozi.IDSklad")]
    public int WarehouseId { get; set; }

    /// <summary>
    /// Type of operation on item
    /// 0=Příjem na sklad\r1=Storno příjmu\r2=Výdej ze skladu\r3=Storno výdeje\r4=Výdej v evid. ceně\r5=Průbežka\r6=Vydaná objednávka\r7=Reklamace dod\r8=Reklamace odb\r9=Expediční příkaz\r10=Rezervace\r11=Nabídka\r12=Sestava\r13=Faktura vydaná\r14=Dobropis vydaný\r15=Dopravní služby\r16=Výdaj z pokladny\r17=Příjem do pokladny\r18=Faktura přijatá\r19=Dobropis přijatý\r20=Majetek-účetní pohyby\r21=Účetní deník\r22=Mzdy\r23=Majetek-umístění\r24=Celní sklad - Příjem na sklad\r25=Celní sklad - Storno příjmu\r26=Celní sklad - Výdej ze skladu\r27=Celní sklad - Storno výdeje\r28=Saldokonto-kurz.rozdíl k úhradě\r29=Saldokonto-kurz.rozdíl k bil.dni\r30=Pokladní prodej\r31=ŘV - Výdej materiálu\r32=ŘV - Výdej polotovaru\r33=ŘV - Evidence oper. kmen. střediska\r34=ŘV - Evidence oper. jiného střediska\r35=ŘV - Evidence kooperací\r36=ŘV - Ostatní přímé náklady\r37=ŘV - Odvedení na sklad\r38=ŘV - Odvedení vedlejšího produktu\r39=ŘV - Odvedení do zmetků\r40=ŘV - Odvedení do úbytku\r41=ŘV - Příjem do nadříz. výr. příkazu\r42=ŘV - Odvedení z podříz. výr. příkazu\r56=ŘV - Inventurní narovnání\r43=Saldokonto-dorovnání setin měny\r44=Stav účtu - kurzový rozdíl\r45=Penalizační faktury\r46=Timesheet\r47=Expensheet\r48=Kartové centrum\r49=Dodatečné související náklady\r50=Období DPH\r51=Zádržné\r52=Opravné položky\r53=Došlé objednávky\r54=Saldokonto-přeúčtování\r55=Leasing\r57=Výrobní plán\r58=Výrobní příkaz\r59=MOSS/OSS\r60=Saldokonto-úhrada faktury\r61=Saldokonto-srážková daň\r62=Proj - Výkaz práce\r63=Proj - Výkaz nákladů (nepers. zdroj)\r64=Proj - Výkaz nákladů (mat. zdroj)\r65=Proj - Odvedení nákladů\r66=Proj - Odvedení do úbytku\r67=Hlavička aktivity\r68=Položka aktivity\r69=Kooperační objednávka
    /// </summary>
    [HeliosName("TabDokladyZbozi.DruhPohybuZbo")]
    public int ItemHandlingType { get; set; } = 9;

    //
}