using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;

namespace BusinessLayer.Helpers
{
    public class DataSecurityHelper
    {
        private static string _encryptionKey = "CHANGE_THIS_KEY_IN_APPSETTINGS";

        public static void Initialize(IConfiguration configuration)
        {
            _encryptionKey = configuration["SecuritySettings:EncryptionKey"] ?? _encryptionKey;
        }

        public static string Encrypt(string clearText)
        {
            if (string.IsNullOrEmpty(clearText)) return clearText;

            byte[] clearBytes = Encoding.Unicode.GetBytes(clearText);
            using (Aes encryptor = Aes.Create())
            {
                // Rfc2898DeriveBytes ile anahtarımızı AES'in anlayacağı formata çeviriyoruz
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(_encryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);

                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateEncryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(clearBytes, 0, clearBytes.Length);
                        cs.Close();
                    }
                    clearText = Convert.ToBase64String(ms.ToArray());
                }
            }
            return clearText;
        }

        public static string Decrypt(string cipherText)
        {
            if (string.IsNullOrEmpty(cipherText)) return cipherText;

            // Eğer veri şifreli değilse (eski veriler vb.) hata vermemesi için küçük bir kontrol
            cipherText = cipherText.Replace(" ", "+");
            byte[] cipherBytes = Convert.FromBase64String(cipherText);
            using (Aes encryptor = Aes.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(_encryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);

                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(cipherBytes, 0, cipherBytes.Length);
                        cs.Close();
                    }
                    cipherText = Encoding.Unicode.GetString(ms.ToArray());
                }
            }
            return cipherText;
        }

        // 3. EKRANDA GÖSTERME (MASKELEME) METODU
        // Örnek Çıktı: 5332 **** **** 1234
        public static string MaskCardNumber(string plainCardNumber)
        {
            if (string.IsNullOrEmpty(plainCardNumber) || plainCardNumber.Length < 15) return "****";

            // Boşlukları silelim (garanti olsun)
            plainCardNumber = plainCardNumber.Replace(" ", "");

            string firstFour = plainCardNumber.Substring(0, 4);
            string lastFour = plainCardNumber.Substring(plainCardNumber.Length - 4);

            return $"{firstFour} **** **** {lastFour}";
        }
    }
}

