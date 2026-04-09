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
    public List<string> NotifEmailRecipients {get;set;} = new List<string>(); 

    /// <summary>
    /// Notification Email - Subject text
    /// </summary>
    public string MotifEmailSubject {get;set;} = "Notification";

    /// <summary>
    /// Notification Email - Sender Email
    /// </summary>
    public required string NotifEmailSender {get;set;}    
}
