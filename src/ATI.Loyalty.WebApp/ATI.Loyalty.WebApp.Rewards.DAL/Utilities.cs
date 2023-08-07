using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Security.Cryptography;
using System.IO;

namespace ATI.Loyalty.Rewards.DAL.Utilities
{
    //This is the SafeDataUtil class from ATI.Loyalty.Common.Shared. That project is .NET 4 where as this is 3.5, when we migrate this to 4
    //this should be replaced by the one in that project
    public class SafeDataUtil
    {
        private SafeDataUtil() { }

        public static int SafeInt(object obj)
        {
            if (obj == null || obj == DBNull.Value)
            {
                return 0;
            }
            else
            {
                if (obj is string && ((string)obj).Trim().Length == 0)
                    return 0;
                try
                {
                    return (int)Convert.ToInt32(obj);
                }
                catch (Exception)
                {
                    return 0;
                }

            }
        }

        public static long SafeLong(object obj)
        {
            if (obj == null || obj == DBNull.Value)
            {
                return 0;
            }
            else
            {
                if (obj is string && ((string)obj).Trim().Length == 0)
                    return 0;
                try
                {
                    return (long)Convert.ToInt64(obj);
                }
                catch
                {
                    return 0;
                }
            }
        }

        public static bool SafeBool(object obj)
        {
            if (obj is String)
            {
                string str = (string)obj;
                if (String.IsNullOrEmpty(str))
                {
                    return false;
                }
                else
                {
                    var bstr = str.Trim().ToUpper();
                    if ((bstr == "TRUE") || (bstr == "Y") || (bstr == "YES") || (bstr == "1") || (bstr == "S2S_ALL"))
                        return true;
                    else
                        return false;
                }
            }
            else
            {
                if (obj == null || obj == DBNull.Value)
                {
                    return false;
                }
                else
                {
                    try
                    {
                        return (bool)obj;
                    }
                    catch (Exception)
                    {
                        return false;
                    }
                }
            }
        }

        public static DateTime SafeDateTime(string obj)
        {
            if (String.IsNullOrEmpty(obj))
            {
                return DateTime.MinValue;
            }
            else
            {
                try
                {

                    return DateTime.Parse(obj);
                }
                catch
                {
                    return DateTime.MinValue;
                }
            }
        }

        public static DateTime SafeDateTime(object obj)
        {
            if (obj == null || obj == DBNull.Value)
            {
                return DateTime.MinValue;
            }
            else
            {
                try
                {
                    return (DateTime)obj;
                }
                catch
                {
                    return DateTime.MinValue;
                }
            }
        }

        public static DateTime? SafeNullableDateTime(object obj)
        {
            if (obj == null || obj is DBNull)
            {
                return null;
            }
            else
            {
                try
                {
                    return (DateTime)obj;
                }
                catch
                {
                    return DateTime.MinValue;
                }
            }
        }

        public static TimeSpan SafeTime(object obj)
        {
            if (obj == null || obj == DBNull.Value)
            {
                return TimeSpan.MinValue;
            }
            else
            {
                if (obj is DateTime)
                {
                    DateTime datetime = (DateTime)obj;
                    return datetime.TimeOfDay;
                }
                else if (obj is TimeSpan)
                {
                    return (TimeSpan)obj;
                }
                else
                {
                    //Try casting, if conversion supporte it will return.
                    try
                    {
                        return (TimeSpan)obj;
                    }
                    catch
                    {
                        return TimeSpan.MinValue;
                    }
                }
            }
        }


        public static byte SafeByte(object obj)
        {
            if (obj == null || obj == DBNull.Value)
            {
                return 0;
            }
            else
            {
                try
                {

                    return Convert.ToByte(obj);
                }
                catch
                {
                    return 0;
                }
            }
        }

        public static decimal SafeDecimal(object obj)
        {
            if (obj == null || obj == DBNull.Value)
            {
                return 0;
            }
            else
            {
                try
                {

                    return Convert.ToDecimal(obj);
                }
                catch
                {
                    return 0;
                }
            }
        }

        public static float SafeFloat(object obj)
        {
            if (obj == null || obj == DBNull.Value)
            {
                return 0;
            }
            else
            {
                try
                {

                    return Convert.ToSingle(obj);
                }
                catch
                {
                    return 0;
                }
            }
        }


        public static double SafeDouble(object obj)
        {
            if (obj == null || obj == DBNull.Value)
            {
                return 0.0;
            }
            else
            {
                try
                {

                    return Convert.ToDouble(obj);
                }
                catch
                {
                    return 0.0;
                }
            }
        }

        public static string SafeUpperStringNull(string obj)
        {
            var str = SafeStringNull(obj);
            if (str == null)
                return null;
            else
                return str.ToUpper().Trim();
        }

        public static string SafeStringNull(string obj)
        {
            if (obj == null )
                return null;
            if (obj.Trim().Length > 0)
                return obj.Trim();
            else
                return null;
        }

        public static string SafeString(object obj)
        {
            if (obj == null || obj == DBNull.Value)
            {
                return "";
            }
            else
            {
                try
                {

                    return Convert.ToString(obj);
                }
                catch
                {
                    return "";
                }
            }
        }


        public static string GetFormattedFlightDateString(DateTime startDate, DateTime endDate)
        {
            string fmtStr = null;
            if (!startDate.Equals(null) && !endDate.Equals(null))
            {
                fmtStr = startDate.ToShortDateString() + " - " + endDate.ToShortDateString();
            }
            return fmtStr;
        }
    }
    
    //This is the encryption Library from ATI Common, it should be migrated to use the ATI Common version when
    //this project is updated to .NET 4
    public class Cryptography
    {
        public static string CreatePassword(int length)
        {
            string str = string.Empty;
            Random random = new Random();
            while (length-- > 0)
            {
                str = str + "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnpqrstuvwxyz23456789"[random.Next("ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnpqrstuvwxyz23456789".Length)];
            }
            return str;
        }

        public static string CreatePassword(int length, bool strong)
        {
            if (strong)
            {
                return RandomPassword.Generate(length, length);
            }
            return CreatePassword(length);
        }

        public static string Decrypt(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return string.Empty;
            }
            StringBuilder builder = new StringBuilder();
            string str = "kl7C-13TL?@fz{|}~jMPQ_`acNOiefgg#$%JKye8omni+,hGxH !0WBE2VD./)*dIgA6F&(XYZ[5vuUpq4RSrsbtw9:;<=>";
            for (int i = 0; i < input.Length; i++)
            {
                int startIndex = input.Substring(i, 1)[0];
                if ((startIndex >= 0x20) && (startIndex <= 0x7e))
                {
                    startIndex -= 0x1f;
                    builder.Append(str.Substring(startIndex, 1));
                }
                else
                {
                    builder.Append(input.Substring(i, 1));
                }
            }
            return builder.ToString();
        }

        public static string DecryptString(string InputText)
        {
            try
            {
                if (string.IsNullOrEmpty(InputText))
                {
                    return string.Empty;
                }
                string strPassword = "sdf778dfm5";
                RijndaelManaged managed = new RijndaelManaged();
                byte[] buffer = Convert.FromBase64String(InputText);
                byte[] rgbSalt = Encoding.ASCII.GetBytes(strPassword.Length.ToString());
                PasswordDeriveBytes bytes = new PasswordDeriveBytes(strPassword, rgbSalt);
                ICryptoTransform transform = managed.CreateDecryptor(bytes.GetBytes(0x20), bytes.GetBytes(0x10));
                MemoryStream stream = new MemoryStream(buffer);
                CryptoStream stream2 = new CryptoStream(stream, transform, CryptoStreamMode.Read);
                byte[] buffer3 = new byte[buffer.Length];
                int count = stream2.Read(buffer3, 0, buffer3.Length);
                stream.Close();
                stream2.Close();
                return Encoding.Unicode.GetString(buffer3, 0, count);
            }
            catch
            {
                return "";
            }
        }

        public static string Encrypt(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return string.Empty;
            }
            StringBuilder builder = new StringBuilder();
            string str = "kl7C-13TL?@fz{|}~jMPQ_`acNOiefgg#$%JKye8omni+,hGxH !0WBE2VD./)*dIgA6F&(XYZ[5vuUpq4RSrsbtw9:;<=>";
            for (int i = 0; i < input.Length; i++)
            {
                for (int j = 0; j < str.Length; j++)
                {
                    if ((input.Substring(i, 1)[0] < ' ') || (input.Substring(i, 1)[0] > '~'))
                    {
                        builder.Append(input.Substring(i, 1));
                        break;
                    }
                    if (str.Substring(j, 1)[0] == input.Substring(i, 1)[0])
                    {
                        builder.Append((char)(j + 0x1f));
                        break;
                    }
                }
            }
            return builder.ToString();
        }

        public static string EncryptString(string InputText)
        {
            try
            {
                if (string.IsNullOrEmpty(InputText))
                {
                    return string.Empty;
                }
                string strPassword = "sdf778dfm5";
                RijndaelManaged managed = new RijndaelManaged();
                byte[] buffer = Encoding.Unicode.GetBytes(InputText);
                byte[] rgbSalt = Encoding.ASCII.GetBytes(strPassword.Length.ToString());
                PasswordDeriveBytes bytes = new PasswordDeriveBytes(strPassword, rgbSalt);
                ICryptoTransform transform = managed.CreateEncryptor(bytes.GetBytes(0x20), bytes.GetBytes(0x10));
                MemoryStream stream = new MemoryStream();
                CryptoStream stream2 = new CryptoStream(stream, transform, CryptoStreamMode.Write);
                stream2.Write(buffer, 0, buffer.Length);
                stream2.FlushFinalBlock();
                byte[] inArray = stream.ToArray();
                stream.Close();
                stream2.Close();
                return Convert.ToBase64String(inArray);
            }
            catch
            {
                return InputText;
            }
        }
    }

    public class RandomPassword
    {
        private static int DEFAULT_MAX_PASSWORD_LENGTH = 10;
        private static int DEFAULT_MIN_PASSWORD_LENGTH = 8;
        private static string PASSWORD_CHARS_LCASE = "abcdefgijkmnpqrstwxyz";
        private static string PASSWORD_CHARS_NUMERIC = "23456789";
        private static string PASSWORD_CHARS_SPECIAL = "@%$!*";
        private static string PASSWORD_CHARS_UCASE = "ABCDEFGHJKLMNPQRSTWXYZ";

        public static string Generate()
        {
            return Generate(DEFAULT_MIN_PASSWORD_LENGTH, DEFAULT_MAX_PASSWORD_LENGTH);
        }

        public static string Generate(int length)
        {
            return Generate(length, length);
        }

        public static string Generate(int minLength, int maxLength)
        {
            if (((minLength <= 0) || (maxLength <= 0)) || (minLength > maxLength))
            {
                return null;
            }
            char[][] chArray = new char[][] { PASSWORD_CHARS_LCASE.ToCharArray(), PASSWORD_CHARS_UCASE.ToCharArray(), PASSWORD_CHARS_NUMERIC.ToCharArray(), PASSWORD_CHARS_SPECIAL.ToCharArray() };
            int[] numArray = new int[chArray.Length];
            for (int i = 0; i < numArray.Length; i++)
            {
                numArray[i] = chArray[i].Length;
            }
            int[] numArray2 = new int[chArray.Length];
            for (int j = 0; j < numArray2.Length; j++)
            {
                numArray2[j] = j;
            }
            byte[] data = new byte[4];
            new RNGCryptoServiceProvider().GetBytes(data);
            int seed = ((((data[0] & 0x7f) << 0x18) | (data[1] << 0x10)) | (data[2] << 8)) | data[3];
            Random random = new Random(seed);
            char[] chArray2 = null;
            if (minLength < maxLength)
            {
                chArray2 = new char[random.Next(minLength, maxLength + 1)];
            }
            else
            {
                chArray2 = new char[minLength];
            }
            int maxValue = numArray2.Length - 1;
            for (int k = 0; k < chArray2.Length; k++)
            {
                int num4;
                int num6;
                if (maxValue == 0)
                {
                    num6 = 0;
                }
                else
                {
                    num6 = random.Next(0, maxValue);
                }
                int index = numArray2[num6];
                int num7 = numArray[index] - 1;
                if (num7 == 0)
                {
                    num4 = 0;
                }
                else
                {
                    num4 = random.Next(0, num7 + 1);
                }
                chArray2[k] = chArray[index][num4];
                if (num7 == 0)
                {
                    numArray[index] = chArray[index].Length;
                }
                else
                {
                    if (num7 != num4)
                    {
                        char ch = chArray[index][num7];
                        chArray[index][num7] = chArray[index][num4];
                        chArray[index][num4] = ch;
                    }
                    numArray[index]--;
                }
                if (maxValue == 0)
                {
                    maxValue = numArray2.Length - 1;
                }
                else
                {
                    if (maxValue != num6)
                    {
                        int num10 = numArray2[maxValue];
                        numArray2[maxValue] = numArray2[num6];
                        numArray2[num6] = num10;
                    }
                    maxValue--;
                }
            }
            return new string(chArray2);
        }
    }
}
