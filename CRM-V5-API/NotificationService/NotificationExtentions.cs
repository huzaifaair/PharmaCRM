namespace CRM_V5_API.NotificationService
{
    public static class NotificationExtentions
    {
        public static Dictionary<string, object> ToPropertyDictionary<T>(this T obj)
        {
            var dictionary = new Dictionary<string, object>();
            foreach (var propertyInfo in obj.GetType().GetProperties())
            {
                if (propertyInfo.CanRead && propertyInfo.GetIndexParameters().Length == 0)
                {
                    dictionary[propertyInfo.Name] = propertyInfo.GetValue(obj, null);
                }
            }
            return dictionary;
        }

        public static string ReplaceProps(this Dictionary<string, object> props, string template)
        {
            foreach (var prop in props)
            {
                template = template.Replace($"[{prop.Key.ToUpper()}]", prop.Value?.ToString() ?? string.Empty);
            }
            return template;
        }
    }
}
