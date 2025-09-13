namespace ADOTTA.Backend.Shared.Extensions;

public static class DateTimeExtensions
{
    public static DateTime StartOfDay(this DateTime date)
    {
        return new DateTime(date.Year, date.Month, date.Day, 0, 0, 0, 0, date.Kind);
    }

    public static DateTime EndOfDay(this DateTime date)
    {
        return new DateTime(date.Year, date.Month, date.Day, 23, 59, 59, 999, date.Kind);
    }

    public static DateTime StartOfWeek(this DateTime date, DayOfWeek startOfWeek = DayOfWeek.Monday)
    {
        int diff = (7 + (date.DayOfWeek - startOfWeek)) % 7;
        return date.AddDays(-1 * diff).StartOfDay();
    }

    public static DateTime EndOfWeek(this DateTime date, DayOfWeek startOfWeek = DayOfWeek.Monday)
    {
        return date.StartOfWeek(startOfWeek).AddDays(6).EndOfDay();
    }

    public static DateTime StartOfMonth(this DateTime date)
    {
        return new DateTime(date.Year, date.Month, 1).StartOfDay();
    }

    public static DateTime EndOfMonth(this DateTime date)
    {
        return date.StartOfMonth().AddMonths(1).AddDays(-1).EndOfDay();
    }

    public static DateTime StartOfYear(this DateTime date)
    {
        return new DateTime(date.Year, 1, 1).StartOfDay();
    }

    public static DateTime EndOfYear(this DateTime date)
    {
        return new DateTime(date.Year, 12, 31).EndOfDay();
    }

    public static int GetWeekOfYear(this DateTime date)
    {
        var culture = System.Globalization.CultureInfo.CurrentCulture;
        return culture.Calendar.GetWeekOfYear(date, culture.DateTimeFormat.CalendarWeekRule, culture.DateTimeFormat.FirstDayOfWeek);
    }

    public static string ToISO8601String(this DateTime date)
    {
        return date.ToString("yyyy-MM-ddTHH:mm:ss.fffZ");
    }

    public static string ToShortDateString(this DateTime date)
    {
        return date.ToString("yyyy-MM-dd");
    }

    public static string ToLongDateString(this DateTime date)
    {
        return date.ToString("dddd, MMMM dd, yyyy");
    }

    public static bool IsWeekend(this DateTime date)
    {
        return date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday;
    }

    public static bool IsBusinessDay(this DateTime date)
    {
        return !date.IsWeekend();
    }

    public static int BusinessDaysUntil(this DateTime from, DateTime to)
    {
        var count = 0;
        var current = from.Date;
        
        while (current <= to.Date)
        {
            if (current.IsBusinessDay())
                count++;
            current = current.AddDays(1);
        }
        
        return count;
    }

    public static DateTime AddBusinessDays(this DateTime date, int businessDays)
    {
        var current = date.Date;
        var added = 0;
        
        while (added < businessDays)
        {
            current = current.AddDays(1);
            if (current.IsBusinessDay())
                added++;
        }
        
        return current;
    }

    public static string ToRelativeTimeString(this DateTime date)
    {
        var now = DateTime.UtcNow;
        var timeSpan = now - date;

        if (timeSpan.TotalSeconds < 60)
            return "just now";
        
        if (timeSpan.TotalMinutes < 60)
            return $"{(int)timeSpan.TotalMinutes} minutes ago";
        
        if (timeSpan.TotalHours < 24)
            return $"{(int)timeSpan.TotalHours} hours ago";
        
        if (timeSpan.TotalDays < 7)
            return $"{(int)timeSpan.TotalDays} days ago";
        
        if (timeSpan.TotalDays < 30)
            return $"{(int)(timeSpan.TotalDays / 7)} weeks ago";
        
        if (timeSpan.TotalDays < 365)
            return $"{(int)(timeSpan.TotalDays / 30)} months ago";
        
        return $"{(int)(timeSpan.TotalDays / 365)} years ago";
    }
}
