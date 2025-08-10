using System;
namespace verzorgingsgravenzande.Helpers
{
    public static class DateTimeExtensions
    {
        public static bool InRange(this DateTime dateToCheck, DateTime startDate, DateTime endDate)
        {
            return dateToCheck >= startDate && dateToCheck < endDate;
        }

        public static string GetDateString(this DateTime date)
        {
            string part = date.ToString("dd");
            string _ret = string.Empty; //Only for .NET Framework 4++
            var culture = new System.Globalization.CultureInfo("nl-NL"); 
            _ret = culture.DateTimeFormat.GetDayName(date.DayOfWeek); //<- Get the Name
            var month = culture.DateTimeFormat.GetMonthName(date.Month);
            _ret = culture.TextInfo.ToTitleCase(_ret.ToLower()); //<- Convert to Capital title
            return $"{_ret} {part} {month}";
        }
    }
}
