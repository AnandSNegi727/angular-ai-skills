using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using ATI.Loyalty.Common.Utilities;

namespace ATI.Loyalty.Lite.Business
{
    public class DBNullChecker
    {
        private static SafeData _data = new SafeData();
        public String GetString(IDataReader reader, int index)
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

        public int GetInt(IDataReader reader, string columnName, int strDefaultValue)
        {

            if (((reader == null) || (columnName == null)) || (columnName.Length == 0))
            {
                return strDefaultValue;
            }
            try
            {
                int ordinal = reader.GetOrdinal(columnName);
                return (reader.IsDBNull(ordinal) ? strDefaultValue : reader.GetInt32(ordinal));
            }
            catch (IndexOutOfRangeException)
            {
                return strDefaultValue;
            }
        }

        public string GetString(IDataReader reader, string columnName, string strDefaultValue)
        {
            if (((reader == null) || (columnName == null)) || (columnName.Length == 0))
            {
                return strDefaultValue;
            }
            try
            {
                int ordinal = reader.GetOrdinal(columnName);
                return (reader.IsDBNull(ordinal) ? strDefaultValue : reader.GetString(ordinal));
            }
            catch (IndexOutOfRangeException)
            {
                return strDefaultValue;
            }
        }

        public decimal GetDecimal(IDataReader reader, string columnName, decimal defaultVal)
        {
            if (((reader == null) || (columnName == null)) || (columnName.Length == 0))
            {
                return defaultVal;
            }
            try
            {
                int ordinal = reader.GetOrdinal(columnName);
                return (reader.IsDBNull(ordinal) ? defaultVal : reader.GetDecimal(ordinal));
            }
            catch (IndexOutOfRangeException)
            {
                return defaultVal;
            }
        }

        public decimal GetDecimal(IDataReader reader, int index, decimal defaultVal)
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

        public DateTime GetDateTime(IDataReader reader, int index, DateTime defaultVal)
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

        public DateTime GetDateTime(IDataReader reader, string columnName, DateTime defaultVal)
        {
            if (((reader == null) || (columnName == null)) || (columnName.Length == 0))
            {
                return defaultVal;
            }
            try
            {
                int ordinal = reader.GetOrdinal(columnName);
                return (reader.IsDBNull(ordinal) ? defaultVal : reader.GetDateTime(ordinal));
            }
            catch (IndexOutOfRangeException)
            {
                return defaultVal;
            }
        }

        public bool GetBool(IDataReader reader, int index, bool defaultVal)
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

        public bool GetBool(IDataReader reader, string columnName, bool defaultVal)
        {
            if (((reader == null) || (columnName == null)) || (columnName.Length == 0))
            {
                return defaultVal;
            }
            try
            {
                int ordinal = reader.GetOrdinal(columnName);
                return (reader.IsDBNull(ordinal) ? defaultVal : reader.GetBoolean(ordinal));
            }
            catch (IndexOutOfRangeException)
            {
                return defaultVal;
            }
        }

        public long GetLong(IDataReader reader, int index, long defaultVal)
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

        public long GetLong(IDataReader reader, string columnName, long defaultVal)
        {
            if (((reader == null) || (columnName == null)) || (columnName.Length == 0))
            {
                return defaultVal;
            }
            try
            {
                int ordinal = reader.GetOrdinal(columnName);
                return (reader.IsDBNull(ordinal) ? defaultVal : reader.GetInt64(ordinal));
            }
            catch (IndexOutOfRangeException)
            {
                return defaultVal;
            }
        }

        public int GetInt(IDataReader reader, int index, int defaultVal)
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
