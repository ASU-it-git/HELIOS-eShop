namespace DF.Helios.HelperAPI.DTO;

public class NewOrderDto
{
    /// <summary>
    /// Customer id (TabCisOrg.ID) if available
    /// </summary>
    public int? CustomerId { get; set; }

    /// <summary>
    /// Simplified customer data for non registered customers
    /// </summary>
    public SimplifiedCustomerData? SimplifiedCustomerData {get;set;}

    /// <summary>
    /// List of items (id,amount) on order. Item is identified by ID (TabKmenZbozi.ID)
    /// </summary>
    public List<OrderItem> Items { get; set; } = new List<OrderItem>();

    /// <summary>
    /// Selected transport mode - text value
    /// </summary>
    public string TransportTypeAsName { get; set; }

    /// <summary>
    /// Selected payment mode - text value
    /// </summary>
    public string PaymentTypeAsName { get; set; }

    /// <summary>
    /// Order id created by eshop
    /// </summary>
    public string EshopOrderId { get; set; }

    /// <summary>
    /// Optional order Note
    /// </summary>
    public string? Note { get; set; }

    /// <summary>
    /// Object with delivery address - optional if differs from invoice address
    /// </summary>
    public Address? ShippingAddress { get; set; }

    /// <summary>
    /// Object with invoice address - optional if not set customer address is used
    /// </summary>
    public Address? InvoicingAddress { get; set; }
}