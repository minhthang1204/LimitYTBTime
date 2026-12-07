using System.Text.RegularExpressions;

namespace LimitYT.Core;

/// <summary>"7h", "90m", "1h30m", "-30m", "45" (phút) → số phút.</summary>
public static partial class DurationParser
{
    [GeneratedRegex(@"^(?<sign>[-+])?(?:(?<h>\d+)h)?(?:(?<m>\d+)m?)?$", RegexOptions.IgnoreCase)]
    private static partial Regex Pattern();

    public static bool TryParseMinutes(string text, out int minutes)
    {
        minutes = 0;
        if (string.IsNullOrWhiteSpace(text)) return false;
        var m = Pattern().Match(text.Trim());
        if (!m.Success || (!m.Groups["h"].Success && !m.Groups["m"].Success)) return false;

        long hours = 0;
        if (m.Groups["h"].Success && !long.TryParse(m.Groups["h"].Value, out hours)) return false;
        long mins = 0;
        if (m.Groups["m"].Success && !long.TryParse(m.Groups["m"].Value, out mins)) return false;

        if (hours > int.MaxValue / 60) return false;
        var total = hours * 60 + mins;
        if (total > int.MaxValue) return false;

        minutes = m.Groups["sign"].Value == "-" ? -(int)total : (int)total;
        return true;
    }

    /// <param name="roundUp">true cho thời gian còn lại ("còn 30 phút" thay vì "còn 29 phút" khi còn 29 phút 50 giây).</param>
    public static string Format(long ms, bool roundUp = false)
    {
        var minutes = Math.Max(0, ms) / 60_000.0;
        var totalMinutes = (long)(roundUp ? Math.Ceiling(minutes) : Math.Floor(minutes));
        var h = totalMinutes / 60;
        var m = totalMinutes % 60;
        return h > 0 ? $"{h} giờ {m:00} phút" : $"{m} phút";
    }
}
