using System;
using System.Data;

namespace GiftPointsRedemptionClient.Common
{
    /// <summary>
    /// Reader Extension for better exception handling and safe data
    /// </summary>
    public static class ReaderExtensions
    {
        /// <summary>
        /// ToInt16
        /// </summary>
        /// <param name="reader"></param>
        /// <param name="strField"></param>
        /// <param name="defaultValue"></param>
        /// <returns></returns>
        public static Int16 ToInt16(this IDataReader reader, string strField, Int16 defaultValue)
        {
            if (reader == null || strField == null || strField.Length == 0)
                return defaultValue;
            try
            {
                return (reader[strField] == DBNull.Value ? defaultValue : Convert.ToInt16(reader[strField]));
            }
            catch (IndexOutOfRangeException)
            {
                return defaultValue;
            }
        }

        /// <summary>
        /// ToInt32
        /// </summary>
        /// <param name="reader"></param>
        /// <param name="strField"></param>
        /// <param name="defaultValue"></param>
        /// <returns></returns>
        public static Int32 ToInt32(this IDataReader reader, string strField, Int32 defaultValue)
        {
            if (reader == null || strField == null || strField.Length == 0)
                return defaultValue;
            try
            {
                return (reader[strField] == DBNull.Value ? defaultValue : Convert.ToInt32(reader[strField]));
            }
            catch (IndexOutOfRangeException)
            {
                return defaultValue;
            }
        }

        /// <summary>
        /// ToInt64
        /// </summary>
        /// <param name="reader"></param>
        /// <param name="strField"></param>
        /// <param name="defaultValue"></param>
        /// <returns></returns>
        public static Int64 ToInt64(this IDataReader reader, string strField, Int64 defaultValue)
        {
            if (reader == null || strField == null || strField.Length == 0)
                return defaultValue;
            try
            {
                return (reader[strField] == DBNull.Value ? defaultValue : Convert.ToInt64(reader[strField]));
            }
            catch (IndexOutOfRangeException)
            {
                return defaultValue;
            }
        }

        /// <summary>
        /// ToString
        /// </summary>
        /// <param name="reader"></param>
        /// <param name="strField"></param>
        /// <param name="defaultValue"></param>
        /// <returns></returns>
        public static string ToString(this IDataReader reader, string strField, string defaultValue)
        {
            if (reader == null || strField == null || strField.Length == 0)
                return defaultValue;
            try
            {
                return (reader[strField] == DBNull.Value ? defaultValue : Convert.ToString(reader[strField]));
            }
            catch (IndexOutOfRangeException)
            {
                return defaultValue;
            }
        }

        /// <summary>
        /// ToBool
        /// </summary>
        /// <param name="reader"></param>
        /// <param name="strField"></param>
        /// <param name="defaultValue"></param>
        /// <returns></returns>
        public static bool ToBool(this IDataReader reader, string strField, bool defaultValue)
        {
            if (reader == null || strField == null || strField.Length == 0)
                return defaultValue;
            try
            {
                return (reader[strField] == DBNull.Value ? defaultValue : Convert.ToBoolean(reader[strField]));
            }
            catch (IndexOutOfRangeException)
            {
                return defaultValue;
            }
        }

        /// <summary>
        /// ToByte
        /// </summary>
        /// <param name="reader"></param>
        /// <param name="strField"></param>
        /// <param name="defaultValue"></param>
        /// <returns></returns>
        public static byte ToByte(this IDataReader reader, string strField, byte defaultValue)
        {
            if (reader == null || strField == null || strField.Length == 0)
                return defaultValue;
            try
            {
                return (reader[strField] == DBNull.Value ? defaultValue : Convert.ToByte(reader[strField]));
            }
            catch (IndexOutOfRangeException)
            {
                return defaultValue;
            }
        }

        /// <summary>
        /// ToDateTime
        /// </summary>
        /// <param name="reader"></param>
        /// <param name="strField"></param>
        /// <param name="defaultValue"></param>
        /// <returns></returns>
        public static DateTime ToDateTime(this IDataReader reader, string strField, DateTime defaultValue)
        {
            if (reader == null || strField == null || strField.Length == 0)
                return defaultValue;
            try
            {
                return (reader[strField] == DBNull.Value ? defaultValue : Convert.ToDateTime(reader[strField]));
            }
            catch (IndexOutOfRangeException)
            {
                return defaultValue;
            }
        }

        /// <summary>
        /// ToDecimal
        /// </summary>
        /// <param name="reader"></param>
        /// <param name="strField"></param>
        /// <param name="defaultValue"></param>
        /// <returns></returns>
        public static decimal ToDecimal(this IDataReader reader, string strField, decimal defaultValue)
        {
            if (reader == null || strField == null || strField.Length == 0)
                return defaultValue;
            try
            {
                return (reader[strField] == DBNull.Value ? defaultValue : Convert.ToDecimal(reader[strField]));
            }
            catch (IndexOutOfRangeException)
            {
                return defaultValue;
            }
        }

        /// <summary>
        /// ToDecimal
        /// </summary>
        /// <param name="reader"></param>
        /// <param name="strField"></param>
        /// <param name="defaultValue"></param>
        /// <returns></returns>
        public static double ToDecimal(this IDataReader reader, string strField, double defaultValue)
        {
            if (reader == null || strField == null || strField.Length == 0)
                return defaultValue;
            try
            {
                return (reader[strField] == DBNull.Value ? defaultValue : Convert.ToDouble(reader[strField]));
            }
            catch (IndexOutOfRangeException)
            {
                return defaultValue;
            }
        }

        /// <summary>
        /// ToInt16 NULLABLE
        /// </summary>
        /// <param name="reader"></param>
        /// <param name="strField"></param>
        /// <param name="defaultValue"></param>
        /// <returns></returns>
        public static Int16? ToInt16(this IDataReader reader, string strField, Int16? defaultValue)
        {
            if (reader == null || strField == null || strField.Length == 0)
                return defaultValue;
            try
            {
                return (reader[strField] == DBNull.Value ? defaultValue : Convert.ToInt16(reader[strField]));
            }
            catch (IndexOutOfRangeException)
            {
                return defaultValue;
            }
        }

        /// <summary>
        /// ToInt32 NULLABLE
        /// </summary>
        /// <param name="reader"></param>
        /// <param name="strField"></param>
        /// <param name="defaultValue"></param>
        /// <returns></returns>
        public static Int32? ToInt32(this IDataReader reader, string strField, Int32? defaultValue)
        {
            if (reader == null || strField == null || strField.Length == 0)
                return defaultValue;
            try
            {
                return (reader[strField] == DBNull.Value ? defaultValue : Convert.ToInt32(reader[strField]));
            }
            catch (IndexOutOfRangeException)
            {
                return defaultValue;
            }
        }

        /// <summary>
        /// ToInt64 NULLABLE
        /// </summary>
        /// <param name="reader"></param>
        /// <param name="strField"></param>
        /// <param name="defaultValue"></param>
        /// <returns></returns>
        public static Int64? ToInt64(this IDataReader reader, string strField, Int64? defaultValue)
        {
            if (reader == null || strField == null || strField.Length == 0)
                return defaultValue;
            try
            {
                return (reader[strField] == DBNull.Value ? defaultValue : Convert.ToInt64(reader[strField]));
            }
            catch (IndexOutOfRangeException)
            {
                return defaultValue;
            }
        }

        /// <summary>
        /// ToBool NULLABLE
        /// </summary>
        /// <param name="reader"></param>
        /// <param name="strField"></param>
        /// <param name="defaultValue"></param>
        /// <returns></returns>
        public static bool? ToBool(this IDataReader reader, string strField, bool? defaultValue)
        {
            if (reader == null || strField == null || strField.Length == 0)
                return defaultValue;
            try
            {
                return (reader[strField] == DBNull.Value ? defaultValue : Convert.ToBoolean(reader[strField]));
            }
            catch (IndexOutOfRangeException)
            {
                return defaultValue;
            }
        }

        /// <summary>
        /// ToByte NULLABLE
        /// </summary>
        /// <param name="reader"></param>
        /// <param name="strField"></param>
        /// <param name="defaultValue"></param>
        /// <returns></returns>
        public static byte? ToByte(this IDataReader reader, string strField, byte? defaultValue)
        {
            if (reader == null || strField == null || strField.Length == 0)
                return defaultValue;
            try
            {
                return (reader[strField] == DBNull.Value ? defaultValue : Convert.ToByte(reader[strField]));
            }
            catch (IndexOutOfRangeException)
            {
                return defaultValue;
            }
        }

        /// <summary>
        /// ToDateTime NULLABLE
        /// </summary>
        /// <param name="reader"></param>
        /// <param name="strField"></param>
        /// <param name="defaultValue"></param>
        /// <returns></returns>
        public static DateTime? ToDateTime(this IDataReader reader, string strField, DateTime? defaultValue)
        {
            if (reader == null || strField == null || strField.Length == 0)
                return defaultValue;
            try
            {
                return (reader[strField] == DBNull.Value ? defaultValue : Convert.ToDateTime(reader[strField]));
            }
            catch (IndexOutOfRangeException)
            {
                return defaultValue;
            }
        }

        /// <summary>
        /// ToDecimal NULLABLE
        /// </summary>
        /// <param name="reader"></param>
        /// <param name="strField"></param>
        /// <param name="defaultValue"></param>
        /// <returns></returns>
        public static decimal? ToDecimal(this IDataReader reader, string strField, decimal? defaultValue)
        {
            if (reader == null || strField == null || strField.Length == 0)
                return defaultValue;
            try
            {
                return (reader[strField] == DBNull.Value ? defaultValue : Convert.ToDecimal(reader[strField]));
            }
            catch (IndexOutOfRangeException)
            {
                return defaultValue;
            }
        }

        /// <summary>
        /// ToDecimal NULLABLE
        /// </summary>
        /// <param name="reader"></param>
        /// <param name="strField"></param>
        /// <param name="defaultValue"></param>
        /// <returns></returns>
        public static double? ToDecimal(this IDataReader reader, string strField, double? defaultValue)
        {
            if (reader == null || strField == null || strField.Length == 0)
                return defaultValue;
            try
            {
                return (reader[strField] == DBNull.Value ? defaultValue : Convert.ToDouble(reader[strField]));
            }
            catch (IndexOutOfRangeException)
            {
                return defaultValue;
            }
        }
    }
}
