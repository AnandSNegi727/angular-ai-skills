using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net;
using System.IO;
using System.Security.Cryptography;

namespace ATI.Loyalty.WebApp.Business
{
    public class EncryptionUtil
    {
        private string phrase = "";
        private byte[] iV;
        private byte[] key;

        public EncryptionUtil()
        {
           
        }
        
        public string Phrase
        {
            set
            {
                this.phrase = value;
                this.GenerateKey(value);
            }
        }

        private string EncryptEx(string decryptValue, string key)
        {
            CryptoStream encryptStream = null;       // Stream used to encrypt
            RijndaelManaged rijndael = null;         // Rijndael provider
            ICryptoTransform rijndaelEncrypt = null; // Encrypting object
            MemoryStream memStream = new MemoryStream(); // Stream to contain 
            // data

            try
            {
                this.Phrase = key;
                if (decryptValue != null && decryptValue.Length > 0)
                {
                    // Create the crypto objects
                    rijndael = new RijndaelManaged();
                    rijndael.Key = this.key;
                    rijndael.IV = this.iV;
                    rijndaelEncrypt = rijndael.CreateEncryptor();
                    encryptStream = new CryptoStream(
                         memStream, rijndaelEncrypt, CryptoStreamMode.Write);

                    byte[] input = Encoding.UTF8.GetBytes(decryptValue);
                    encryptStream.Write(input, 0, input.Length);
                    encryptStream.FlushFinalBlock();

                    return (Convert.ToBase64String(memStream.ToArray()));
                }
                else
                {
                    return "";
                }
            }
            finally
            {
                if (rijndael != null) rijndael.Clear();
                if (rijndaelEncrypt != null) rijndaelEncrypt.Dispose();
                if (memStream != null) memStream.Close();
            }
        }

        private string DecryptEx(string encryptValue, string key)
        {
            this.Phrase = key;
            byte[] EncryptArray = Convert.FromBase64String(encryptValue);

            ASCIIEncoding encoding = new ASCIIEncoding();

            CryptoStream decryptStream = null;       // Stream used to encrypt
            RijndaelManaged rijndael = null;         // Rijndael provider
            ICryptoTransform rijndaelDecrypt = null; // Decrypting object
            MemoryStream memStream = new MemoryStream(EncryptArray); // Stream to contain 
            // data

            try
            {
                if (encryptValue.Length > 0)
                {
                    rijndael = new RijndaelManaged();
                    rijndael.Key = this.key;
                    rijndael.IV = this.iV;
                    rijndaelDecrypt = rijndael.CreateDecryptor();
                    decryptStream = new CryptoStream(
                         memStream, rijndaelDecrypt, CryptoStreamMode.Read);

                    StreamReader sr = new StreamReader(decryptStream);
                    string result = sr.ReadToEnd();
                    return result;
                }
                else
                {
                    return "";
                }
            }
            finally
            {
                if (rijndael != null) rijndael.Clear();
                if (rijndaelDecrypt != null) rijndaelDecrypt.Dispose();
                if (memStream != null) memStream.Close();
            }
        }

        private void GenerateKey(string secretPhrase)
        {
            this.key = new byte[24];
            this.iV = new byte[16];

            byte[] bytePhrase = Encoding.ASCII.GetBytes(secretPhrase);
            SHA384Managed sha384 = new SHA384Managed();
            sha384.ComputeHash(bytePhrase);
            byte[] result = sha384.Hash;

            for (int loop = 0; loop < 24; loop++) this.key[loop] = result[loop];
            for (int loop = 24; loop < 40; loop++) this.iV[loop - 24] = result[loop];
        }

        public static string Encrypt(string decryptValue, string key)
        {
            EncryptionUtil crypt = new EncryptionUtil();
            return crypt.EncryptEx(decryptValue, key);
        }

        public static string Decrypt(string encryptValue, string key)
        {
            EncryptionUtil crypt = new EncryptionUtil();
            return crypt.DecryptEx(encryptValue, key);
        }

    }
}

