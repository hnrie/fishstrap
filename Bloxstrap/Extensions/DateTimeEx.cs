namespace Bloxstrap.Extensions
{
    static class DateTimeEx
    {
        public static string ToFriendlyString(this DateTime dateTime)
        {
            return dateTime.ToString("HH:mm:ss dd/MM/yyyy", Locale.CurrentCulture);
        }
    }
}
