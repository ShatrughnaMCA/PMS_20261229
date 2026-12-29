using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.PMS.Common.Constant
{
    public static class CommonUtility
    {
        public static string FirstCharToUpper(string value)
        {
            value = value.ToLower();
            char[] array = value.ToCharArray();
            // Handle the first letter in the string.
            if (array.Length >= 1)
            {
                if (char.IsLower(array[0]))
                {
                    array[0] = char.ToUpper(array[0]);
                }
            }
            // Scan through the letters, checking for spaces. // ... Uppercase the lowercase letters following spaces.
           
            for (int i = 1; i < array.Length; i++)
            {
                if (array[i - 1] == ' ')
                {
                    if (char.IsLower(array[i]))
                    {
                        array[i] = char.ToUpper(array[i]);
                    }
                }
            }
            return new string(array);
        }
        public static string Encrypt(string encryptString)
        {
            string EncryptionKey = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            byte[] clearBytes = Encoding.Unicode.GetBytes(encryptString);
            using (Aes encryptor = Aes.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] {
            0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76
        });
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateEncryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(clearBytes, 0, clearBytes.Length);
                        cs.Close();
                    }
                    encryptString = Convert.ToBase64String(ms.ToArray());
                }
            }
            return encryptString;
        }
        public static string Decrypt(string cipherText)
        {
            string EncryptionKey = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            cipherText = cipherText.Replace(" ", "+");
            byte[] cipherBytes = Convert.FromBase64String(cipherText);
            using (Aes encryptor = Aes.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] {
            0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76
        });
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

        public static String ConvertToMD5Hash(this String plainText)
        {
            MD5 md5 = new MD5CryptoServiceProvider();

            //compute hash from the bytes of text
            md5.ComputeHash(ASCIIEncoding.ASCII.GetBytes(plainText));

            //get hash result after compute it
            byte[] result = md5.Hash;

            StringBuilder strBuilder = new StringBuilder();
            for (int i = 0; i < result.Length; i++)
            {
                //change it into 2 hexadecimal digits
                //for each byte
                strBuilder.Append(result[i].ToString("x2"));
            }

            return strBuilder.ToString();
        }

        // convert number into words
        #region 
        public static string SingleDigitNumber(int number)
        {
            string result = string.Empty;
            if (number == 1) result = "One";
            if (number == 2) result = "Two";
            if (number == 3) result = "Three";
            if (number == 4) result = "Four";
            if (number == 5) result = "Five";
            if (number == 6) result = "Six";
            if (number == 7) result = "Seven";
            if (number == 8) result = "Eight";
            if (number == 9) result = "Nine";
            if (number == 0) result = string.Empty;
            return result;
        }

        public static string TwoDigitNumber(int number)
        {
            string result = string.Empty;
            if (number >= 0 && number <= 9)
            {
                result = SingleDigitNumber(number);
            }
            else if (number > 9 && number <= 20)
            {
                if (number == 10) result = "Ten";
                if (number == 11) result = "Eleven";
                if (number == 12) result = "Twelve";
                if (number == 13) result = "Thirteen";
                if (number == 14) result = "Forteen";
                if (number == 15) result = "Fifteen";
                if (number == 16) result = "Sixteen";
                if (number == 17) result = "Seventeen";
                if (number == 18) result = "Eighteen";
                if (number == 19) result = "Nineteen";
                if (number == 20) result = "Twenty";
            }
            else if (number > 20 && number <= 99)
            {
                if (number / 10 == 2) result = "Twenty" + " " + SingleDigitNumber(number % 10);
                if (number / 10 == 3) result = "Thirty" + " " + SingleDigitNumber(number % 10);
                if (number / 10 == 4) result = "Forty" + " " + SingleDigitNumber(number % 10);
                if (number / 10 == 5) result = "Fifty" + " " + SingleDigitNumber(number % 10);
                if (number / 10 == 6) result = "Sixty" + " " + SingleDigitNumber(number % 10);
                if (number / 10 == 7) result = "Seventy" + " " + SingleDigitNumber(number % 10);
                if (number / 10 == 8) result = "Eighty" + " " + SingleDigitNumber(number % 10);
                if (number / 10 == 9) result = "Ninety" + " " + SingleDigitNumber(number % 10);
            }
            return result;
        }

        public static string ThreeDigitNumber(int number)
        {
            string result = string.Empty;
            if (number > 0 && number <= 99)
            {
                result = TwoDigitNumber((int)number % 100);
            }
            else if (number >= 100 && number <= 999)
            {
                int hundredNumber = (int)(number / 100);
                result = SingleDigitNumber(hundredNumber) + " Hundred " + TwoDigitNumber((int)number % 100);
            }
            return result;
        }

        public static string FiveDigitNumber(int number)
        {
            string result = string.Empty;
            if (number > 0 && number <= 99)
            {
                result = TwoDigitNumber((int)number % 100);
            }
            else if (number >= 100 && number <= 999)
            {
                int hundredPlace = (int)(number / 100);
                result = SingleDigitNumber(hundredPlace) + " Hundred " + TwoDigitNumber((int)number % 100);
            }
            else if (number >= 1000 && number <= 99999)
            {
                int thousandPlace = (int)(number / 1000);
                int hundredPlace = ((int)(number % 1000) / 100);
                result = (thousandPlace == 0 ? string.Empty : (TwoDigitNumber(thousandPlace) + " Thousand ")) + (hundredPlace == 0 ? string.Empty : (SingleDigitNumber(hundredPlace) + " Hundred ")) + TwoDigitNumber((int)number % 100);
            }
            return result;
        }

        public static string ConvertNumberIntoWords(Int64 number)
        {
            string result = string.Empty;
            string numberString = number > 0 ? number.ToString() : "Zero";
            if (numberString != "Zero")
            {
                int numberLength = numberString.Length;
                if (numberLength <= 3)
                {
                    result = ThreeDigitNumber((int)number);
                }
                else if (numberLength > 3 && numberLength <= 5)
                {
                    int thousandplace = (int)number / 1000;
                    result = TwoDigitNumber(thousandplace) + " Thousand " + ThreeDigitNumber((int)number % 1000);
                }
                else if (numberLength > 5 && numberLength <= 7)
                {
                    int lakhplace = (int)number / 100000;
                    int thousandplace = ((int)number % 100000) / 1000;
                    result = TwoDigitNumber(lakhplace) + " Lakh " + (thousandplace == 0 ? string.Empty : (TwoDigitNumber(thousandplace) + " Thousand ")) + ThreeDigitNumber(((int)number % 100000) % 1000);
                }
                else if (numberLength > 7 && numberLength <= 10)
                {
                    int croreplace = (int)(number / 10000000);//for crore 
                    int lakhplace = (int)(number % 10000000) / 100000; //for lakh
                    int thousandplace = (int)(number % 100000) / 1000; // for thousand
                    int hundredplace = (int)(number % 1000); // for hundred
                    result = (croreplace == 0 ? string.Empty : (ThreeDigitNumber(croreplace) + " Crore ")) + (lakhplace == 0 ? string.Empty : (TwoDigitNumber(lakhplace) + " Lakh ")) + (thousandplace == 0 ? string.Empty : (TwoDigitNumber(thousandplace) + " Thousand ")) + ThreeDigitNumber(hundredplace);
                }
                else if (numberLength > 10 && numberLength <= 12)
                {
                    int croreplace = (int)(number / 10000000);//for crore 
                    int lakhplace = (int)(number % 10000000) / 100000; //for lakh
                    int thousandplace = (int)(number % 100000) / 1000; // for thousand
                    int hundredplace = (int)(number % 1000); // for hundred
                    result = (croreplace == 0 ? string.Empty : (FiveDigitNumber(croreplace) + " Crore ")) + (lakhplace == 0 ? string.Empty : (TwoDigitNumber(lakhplace) + " Lakh ")) + (thousandplace == 0 ? string.Empty : (TwoDigitNumber(thousandplace) + " Thousand ")) + ThreeDigitNumber(hundredplace);
                }
            }
            return result;
        }

        #endregion 

    }
}
