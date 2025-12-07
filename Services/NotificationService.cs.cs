namespace FlexiTrack.Services;

public class NotificationService
{
    public async Task ShowInfoAsync(string title, string message)
    {
        if (Application.Current?.MainPage is not null)
        {
            await Application.Current.MainPage.DisplayAlert(title, message, "OK");
        }
    }

    // This could later schedule real local notifications using platform APIs or a plugin.
    public async Task NotifySessionScheduledAsync(DateTime date, string time, string trackName)
    {
        string msg = $"Session for '{trackName}' scheduled on {date:MMM dd} at {time}.";
        await ShowInfoAsync("Session scheduled", msg);
    }
}
