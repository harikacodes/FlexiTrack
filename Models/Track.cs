using SQLite;
using Color = Microsoft.Maui.Graphics.Color;

namespace FlexiTrack.Models;

public class Track
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;

    // What user types (can be hex or color name)
    public string ColorHex { get; set; } = "#5B8DEE";

    // Used only for UI display (not stored in DB)
    [Ignore]
    public Color DisplayColor
    {
        get
        {
            // Default brand color
            var fallback = Color.FromArgb("#5B8DEE");

            if (string.IsNullOrWhiteSpace(ColorHex))
                return fallback;

            // Try to parse any valid color string
            if (Color.TryParse(ColorHex.Trim(), out var parsed))
                return parsed;

            return fallback;
        }
    }
}
