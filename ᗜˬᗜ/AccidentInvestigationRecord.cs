namespace ᗜˬᗜ;

internal sealed class AccidentInvestigationRecord
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public bool Posted { get; set; }
    public DateTime DocumentDate { get; set; } = DateTime.Now;
    public string Number { get; set; } = string.Empty;
    public string? SourceAccidentId { get; set; }
    public string SourceAccidentNumber { get; set; } = string.Empty;
    public DateTime? AccidentDateTime { get; set; }
    public string Victims { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string Organization { get; set; } = string.Empty;
    public string Circumstances { get; set; } = string.Empty;
    public string Conclusion { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime ModifiedAt { get; set; } = DateTime.Now;
    public List<TrainingSimpleTreeHistoryEntry> History { get; set; } = [];

    public string AccidentSummary
    {
        get
        {
            var num = string.IsNullOrWhiteSpace(SourceAccidentNumber) ? Number : SourceAccidentNumber;
            var when = AccidentDateTime.HasValue
                ? AccidentDateTime.Value.ToString("dd.MM.yyyy HH:mm:ss")
                : DocumentDate.ToString("dd.MM.yyyy");
            return $"Несчастный случай на производстве {num} от {when}";
        }
    }

    public bool IsGroupAccident =>
        !string.IsNullOrWhiteSpace(Victims) &&
        (Victims.Contains(';') || Victims.Contains(',') || Victims.Contains('\n'));
}
