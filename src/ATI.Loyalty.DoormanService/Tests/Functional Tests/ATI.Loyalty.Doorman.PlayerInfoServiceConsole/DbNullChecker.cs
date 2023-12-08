using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using ATI.Loyalty.Common.Utilities;

namespace PlayerInfoServiceConsole
{
    public class DBNullChecker
    {
        private static SafeData _data = new SafeData();
        public String GetString(SqlDataReader reader, int index)
        {
            try
            {
                if (reader.IsDBNull(index))
                    return String.Empty;

                return _data.SafeString(reader.GetString(index));
            }
            catch { }

            return String.Empty;
        }

        public decimal GetDecimal(SqlDataReader reader, int index, decimal defaultVal)
        {
            try
            {
                if (reader.IsDBNull(index))
                    return defaultVal;

                return _data.SafeDecimal(reader.GetDecimal(index), defaultVal);
            }
            catch { }

            return defaultVal;
        }

        public DateTime GetDateTime(SqlDataReader reader, int index, DateTime defaultVal)
        {
            try
            {
                if (reader.IsDBNull(index))
                    return defaultVal;

                return reader.GetDateTime(index);
            }
            catch { }

            return defaultVal;
        }

        public bool GetBool(SqlDataReader reader, int index, bool defaultVal)
        {
            try
            {
                if (reader.IsDBNull(index))
                    return defaultVal;

                return reader.GetBoolean(index);
            }
            catch { }

            return defaultVal;
        }

        public long GetLong(SqlDataReader reader, int index, long defaultVal)
        {
            try
            {
                if (reader.IsDBNull(index))
                    return defaultVal;

                return reader.GetInt64(index);
            }
            catch { }

            return defaultVal;
        }

        public int GetInt(SqlDataReader reader, int index, int defaultVal)
        {
            try
            {
                if (reader.IsDBNull(index))
                    return defaultVal;

                return reader.GetInt32(index);
            }
            catch { }

            return defaultVal;
        }
    }
}
