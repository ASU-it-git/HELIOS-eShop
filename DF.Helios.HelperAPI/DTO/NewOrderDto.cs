namespace DF.Helios.HelperAPI.DTO;

public class NewOrderDto
{
    /// <summary>
    /// Customer id (TabCisOrg.ID)
    /// </summary>
    public int CustomerId { get; set; }

    /// <summary>
    /// List of items (id,amount) on order. Item is identified by ID (TabKmenZbozi.ID)
    /// </summary>
    public List<OrderItem> Items { get; set; } = new List<OrderItem>();

    /// <summary>
    /// Selected transport mode
    /// </summary>
    public int TransportId { get; set; }

    /// <summary>
    /// Object with delivery address
    /// </summary>
    public Address ShippingAddress { get; set; }
}