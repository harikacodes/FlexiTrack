using SQLite;

namespace FlexiTrack.Models;

public class Session
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public int TrackId { get; set; }

    public DateTime ScheduledDate { get; set; } = DateTime.Today;
    public string Time { get; set; } = string.Empty;
    public string Repetition { get; set; } = "Once";
    public bool IsCompleted { get; set; } = false;

    // Not stored in SQLite, only used for display (filled from Track table)
    [Ignore]
    public string TrackName { get; set; } = string.Empty;
}
