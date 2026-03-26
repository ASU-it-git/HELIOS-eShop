namespace DF.Helios.JHZ.Automaton.BO;

public class SharePointSettings
{
    public required string TenantId { get; set; }
    public required string ClientId { get; set; }
    public required string ClientSecret { get; set; }
    public required string SiteUrl { get; set; }
    public required string ListName { get; set; }
}
