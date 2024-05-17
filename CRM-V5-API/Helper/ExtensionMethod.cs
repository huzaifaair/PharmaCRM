using System.Data.SqlClient;

namespace CRM_V5_API.Helper
{
    public static class ExtensionsMethod
    {
        public static T IsDBNullOrEmpty<T>(this SqlDataReader s , string ObjN = "")
        {
            int ordinal = s.GetOrdinal(ObjN);
            if (s.IsDBNull(ordinal))
            {
                return default(T);
            }
            else
            {
                
                if (typeof(T) == typeof(string))
                {
                    return (T)(object)s.GetString(ordinal);
                }
                else if (typeof(T) == typeof(int))
                {
                    return (T)(object)s.GetInt32(ordinal);
                }
                else if (typeof(T) == typeof(decimal))
                {
                    return (T)(object)s.GetDecimal(ordinal);
                }
                else if (typeof(T) == typeof(DateTime))
                {
                    return (T)(object)s.GetDateTime(ordinal);
                }
                else if (typeof(T) == typeof(bool))
                {
                    return (T)(object)s.GetBoolean(ordinal);
                }
                return default(T);
            }
        }
    }
}
