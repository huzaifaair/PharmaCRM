using System.Data.SqlClient;

namespace CRM_V5_API.Helper
{
    public static class ExtensionsMethod
    {
      
        public static T TryGetValue<T>(this SqlDataReader reader, string columnName)
        {
            try
            {
                int ordinal = reader.GetOrdinal(columnName);

                if (reader.IsDBNull(ordinal))
                {
                    return default(T);
                }

                object value = reader.GetValue(ordinal);
                if (value is T)
                {
                    return (T)value;
                }
                Type targetType = typeof(T);
                return (T)Convert.ChangeType(value, targetType);
            }
            catch (Exception ex)
            {
                return default(T);
            }
        }    

}
}
