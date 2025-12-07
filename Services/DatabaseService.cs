using System.Linq;
using SQLite;
using FlexiTrack.Models;

namespace FlexiTrack.Services;

public class DatabaseService
{
    private readonly SQLiteAsyncConnection _db;

    public DatabaseService(string dbPath)
    {
        _db = new SQLiteAsyncConnection(dbPath);

        _db.CreateTableAsync<Track>().Wait();
        _db.CreateTableAsync<Session>().Wait();
        _db.CreateTableAsync<CompletedLog>().Wait();
    }

    // ---------- TRACKS ----------

    public Task<List<Track>> GetTracksAsync() =>
        _db.Table<Track>().ToListAsync();

    public Task<int> SaveTrackAsync(Track track)
    {
        if (track.Id == 0)
        {
            return _db.InsertAsync(track);   // new track
        }
        else
        {
            return _db.UpdateAsync(track);   // existing track
        }
    }

    // Delete track AND all its sessions
    public async Task<int> DeleteTrackAsync(Track track)
    {
        // delete sessions belonging to this track
        var sessions = await _db.Table<Session>()
                                .Where(s => s.TrackId == track.Id)
                                .ToListAsync();

        foreach (var s in sessions)
            await _db.DeleteAsync(s);

        // delete the track itself
        return await _db.DeleteAsync(track);
    }

    // ---------- SESSIONS ----------

    public Task<List<Session>> GetSessionsAsync() =>
        _db.Table<Session>().ToListAsync();

    public Task<int> SaveSessionAsync(Session session)
    {
        if (session.Id == 0)
        {
            return _db.InsertAsync(session);   // new session
        }
        else
        {
            return _db.UpdateAsync(session);   // existing session
        }
    }

    public Task<int> UpdateSessionAsync(Session session) =>
        _db.UpdateAsync(session);

    public Task<int> DeleteSessionAsync(Session session) =>
        _db.DeleteAsync(session);

    // ---------- COMPLETION LOGS ----------

    public Task<int> AddCompletedLogAsync(DateTime completedDate)
    {
        var log = new CompletedLog
        {
            CompletedDate = completedDate.Date
        };
        return _db.InsertAsync(log);
    }

    public Task<List<CompletedLog>> GetCompletedLogsAsync() =>
        _db.Table<CompletedLog>().ToListAsync();
}
