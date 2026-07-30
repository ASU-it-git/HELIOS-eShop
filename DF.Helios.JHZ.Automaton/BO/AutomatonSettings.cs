using DF.Helios.Integration.Settings;

namespace DF.Helios.JHZ.Automaton.BO;

/// <summary>
/// Settings DTO holdind various automaton settings not related to connections to external systems
/// </summary>
public class AutomatonSettings
{
    /// <summary>
    /// Pooling interval
    /// </summary>
    public int IntervalMinutes { get; set; } = 5;

    /// <summary>
    /// Notification Email - to recipients list
    /// </summary>
    public List<string> NotifEmailRecipients { get; set; } = new List<string>();

    /// <summary>
    /// Notification Email - Subject text
    /// </summary>
    public string MotifEmailSubject { get; set; } = "Notification";

    /// <summary>
    /// Notification Email - Sender Email
    /// </summary>
    public required string NotifEmailSender { get; set; }

    /// <summary>
    /// Maps canonical SP field names (dotaznik format) to actual field names in the target SharePoint list.
    /// Empty = identity (field name equals canonical name).
    /// </summary>
    public Dictionary<string, string> FieldNameMapping { get; set; } = new Dictionary<string, string>();

    /// <summary>
    /// Maps company names to Helios database names. Overrides the hardcoded DbMapper dictionary.
    /// </summary>
    public Dictionary<string, string> DatabaseMapping { get; set; } = new Dictionary<string, string>();

    /// <summary>
    /// True/False switch to enable email sending
    /// </summary>
    public bool EnableEmailing { get; set; } = false;

    /// <summary>
    /// True/False if running test mode -> all data to <see cref="HeliosApiSettings.DbName"/>
    /// </summary>
    public bool IsTestMode { get; set; } = true;

    /// <summary>
    /// Employee number to use as first available
    /// </summary>
    public int InitialEmployeeNumber { get; set; } = 1;
}
