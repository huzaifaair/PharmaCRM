namespace CRM_V5_API.Helper
{
    public class DateHelper
    {
        public static string FormatDate(DateTime date)
        {
            return date.ToString("dd MMM yyyy hh:mm tt");
        }
    }
}
