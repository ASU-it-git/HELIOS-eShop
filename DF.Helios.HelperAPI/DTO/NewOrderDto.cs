using DF.Helios.HelperAPI.BL;

namespace DF.Helios.HelperAPI.DTO;

public class NewOrderDto
{
    /// <summary>
    /// Customer id (TabCisOrg.ID) if available
    /// </summary>
    [HeliosName("TabDosleObjH02.CisloOrg")]
    public int? CustomerId { get; set; }

    /// <summary>
    /// Simplified customer data for non registered customers
    /// </summary>
    public SimplifiedCustomerData? SimplifiedCustomerData { get; set; }

    /// <summary>
    /// List of items (id,amount) on order. Item is identified by ID (TabKmenZbozi.ID)
    /// </summary>
    public List<OrderItem> Items { get; set; } = new List<OrderItem>();

    /// <summary>
    /// Selected transport mode - text value
    /// </summary>
    [HeliosName("TabDosleObjH02.IDFormaDopravy")]
    public int TransportTypeId { get; set; }

    /// <summary>
    /// Selected payment mode - text value
    /// </summary>
    [HeliosName("TabDosleObjH02.IDFormaUhrady")]
    public int PaymentTypeId { get; set; }

    /// <summary>
    /// Order id created by eshop
    /// </summary>
    [HeliosName("TabDosleObjH02.ExterniCislo")]
    public string EshopOrderId { get; set; }

    /// <summary>
    /// Optional order Note
    /// </summary>
    [HeliosName("TabDosleObjH02.VerejnaPoznamka")]
    public string? Note { get; set; }

    /// <summary>
    /// Object with delivery address - optional if differs from invoice address
    /// </summary>
    public Address? ShippingAddress { get; set; }

    /// <summary>
    /// Object with invoice address - optional if not set customer address is used
    /// </summary>
    public Address? InvoicingAddress { get; set; }

    /// <summary>
    /// Accounting unit (NakladoveStredisko)
    /// </summary>
    [HeliosName("TabDosleObjH02.IDStredNaklad")]
    public int Accountant { get; set; }

    /// <summary>
    /// Numbering sequence (Rada)
    /// </summary>
    [HeliosName("TabDosleObjH02.Rada")]
    public int Sequence { get; set; }

    /// <summary>
    /// Warehouse ID for order fulfillment (IDSklad)
    /// </summary>
    [HeliosName("TabDosleObjH02.IDSklad")]
    public int WarehouseId { get; set; }

}