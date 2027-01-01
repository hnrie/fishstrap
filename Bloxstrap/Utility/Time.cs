namespace Bloxstrap.Utility
{
    internal static class Time
    {
        public static string FormatTimeSpan(TimeSpan timeSpan)
        {
            if (timeSpan.TotalMinutes < 1)
                return "Dưới 1 phút";

            var parts = new List<string>();
            if (timeSpan.Days > 0)
                parts.Add($"{timeSpan.Days} ngày");
            if (timeSpan.Hours > 0)
                parts.Add($"{timeSpan.Hours} giờ");
            if (timeSpan.Minutes > 0)
                parts.Add($"{timeSpan.Minutes} phút");

            return string.Join(" ", parts);
        }
    }
}
