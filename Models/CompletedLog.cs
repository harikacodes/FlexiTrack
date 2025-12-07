using SQLite;

namespace FlexiTrack.Models;

public class CompletedLog
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public DateTime CompletedDate { get; set; }
}
