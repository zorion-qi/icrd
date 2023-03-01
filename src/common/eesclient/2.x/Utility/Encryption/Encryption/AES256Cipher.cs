using System;
using System.Security.Cryptography;
using System.IO;
using System.Text;

namespace Encryption
{
    public class AES256Cipher
    {
        public static string Encrypt(string p_text, string p_key, string p_IV)
        {
            if (p_text == null || p_text.Length <= 0)
            {
                throw new ArgumentNullException("Plain Text");
            }
            if (p_key == null || p_key.Length <= 0)
            {
                throw new ArgumentNullException("Key");
            }
            if (p_IV == null || p_IV.Length <= 0)
            {
                p_IV = p_key.Substring(0, 32);  //p_key.Substring(0, 16);
            }

            string encString = null;
            byte[] encrypted;
            // Create an RijndaelManaged object 
            // with the specified key and IV. 
            using (RijndaelManaged rijAlg = new RijndaelManaged())
            {
                rijAlg.Key = HexStringToByte(p_key); //Encoding.ASCII.GetBytes(p_key);
                rijAlg.IV = HexStringToByte(p_IV); //Encoding.ASCII.GetBytes(p_IV);
                rijAlg.Mode = CipherMode.CBC;
                rijAlg.Padding = PaddingMode.PKCS7;

                // Create a decrytor to perform the stream transform.
                ICryptoTransform encryptor = rijAlg.CreateEncryptor(rijAlg.Key, rijAlg.IV);

                // Create the streams used for encryption. 
                using (MemoryStream msEncrypt = new MemoryStream())
                {
                    using (CryptoStream csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                    {
                        using (StreamWriter swEncrypt = new StreamWriter(csEncrypt))
                        {
                            //Write all data to the stream.
                            swEncrypt.Write(p_text);
                        }
                        encrypted = msEncrypt.ToArray();
                    }
                }
                encString = Convert.ToBase64String(encrypted);
            }
            return encString;
        }

        public static string Decrypt(string p_encryptedText, string p_key, string p_IV)
        {
            if (p_encryptedText == null || p_encryptedText.Length <= 0)
            {
                throw new ArgumentNullException("Encrypted Text");
            }
            if (p_key == null || p_key.Length <= 0)
            {
                throw new ArgumentNullException("Key");
            }
            if (p_IV == null || p_IV.Length <= 0)
            {
                p_IV = p_key.Substring(0, 32);  //p_key.Substring(0, 16);
            }

            // Declare the string used to hold 
            // the decrypted text. 
            string plaintext = null;
            byte[] cipherText = Convert.FromBase64String(p_encryptedText);

            using (RijndaelManaged rijAlg = new RijndaelManaged())
            {
                rijAlg.Key = HexStringToByte(p_key); //Encoding.ASCII.GetBytes(p_key);
                rijAlg.IV = HexStringToByte(p_IV); //Encoding.ASCII.GetBytes(p_IV);
                rijAlg.Mode = CipherMode.CBC;
                rijAlg.Padding = PaddingMode.PKCS7;

                // Create a decrytor to perform the stream transform.
                ICryptoTransform decryptor = rijAlg.CreateDecryptor(rijAlg.Key, rijAlg.IV);

                // Create the streams used for decryption. 
                using (MemoryStream msDecrypt = new MemoryStream(cipherText))
                {
                    using (CryptoStream csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                    {
                        using (StreamReader srDecrypt = new StreamReader(csDecrypt))
                        {
                            // Read the decrypted bytes from the decrypting stream 
                            // and place them in a string.
                            plaintext = srDecrypt.ReadToEnd();
                        }
                    }
                }
            }
            return plaintext;
        }

        public static string GenerateKey()
        {
            RijndaelManaged rijndael = new RijndaelManaged();
            rijndael.Mode = CipherMode.CBC;
            rijndael.Padding = PaddingMode.PKCS7;

            rijndael.GenerateIV();
            rijndael.GenerateKey();
            return ByteArrayToHexString(rijndael.Key);
        }

        public static void GenerateKeyAndIV()
        {
            RijndaelManaged rijndael = new RijndaelManaged();
            rijndael.Mode = CipherMode.CBC;
            rijndael.Padding = PaddingMode.PKCS7;

            rijndael.GenerateIV();
            rijndael.GenerateKey();
            string newKey = ByteArrayToHexString(rijndael.Key); //Encoding.ASCII.GetString(rijndael.Key);
            string newinitVector = ByteArrayToHexString(rijndael.IV); //Encoding.ASCII.GetString(rijndael.IV);
        }

        public static byte[] HexStringToByte(string hexString)
        {
            try
            {
                int bytesCount = (hexString.Length) / 2;
                byte[] bytes = new byte[bytesCount];
                for (int x = 0; x < bytesCount; ++x)
                {
                    bytes[x] = Convert.ToByte(hexString.Substring(x * 2, 2), 16);
                }
                return bytes;
            }
            catch
            {
                throw;
            }
        }

        public static string ByteArrayToHexString(byte[] ba)
        {
            StringBuilder hex = new StringBuilder(ba.Length * 2);
            foreach (byte b in ba)
            {
                hex.AppendFormat("{0:x2}", b);
            }
            return hex.ToString();
        }
    }
}
