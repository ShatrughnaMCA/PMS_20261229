using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace NST.Noida.ERP.PMS.Common
{
    public static class PMSUtility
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
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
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
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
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

        public static string AESEncrypt(string plaintext, string key, string salt)
        {
            string encryptString = string.Empty;
            try
            {
                using (Aes encryptor = Aes.Create())
                {
                    byte[] clearBytes = Encoding.Unicode.GetBytes(plaintext);
                    byte[] iv = Encoding.Unicode.GetBytes(salt);

                    Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(key, iv);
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
                    return encryptString;
                }
            }
            catch (Exception e)
            {
                //return Encoding.ASCII.GetBytes(e.Message);
                using (Aes encryptor = Aes.Create())
                {
                    byte[] clearBytes = Encoding.Unicode.GetBytes(e.Message);
                    byte[] iv = Encoding.Unicode.GetBytes(salt);

                    Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(key, iv);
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
                    return encryptString;
                }
            }

        }

        public static string AESDecrypt(string cipherText, string key, string salt)
        {
            try
            {
                cipherText = cipherText.Replace(" ", "+");
                //cipherText = cipherText.Replace(" ", "%");
                byte[] iv = Encoding.Unicode.GetBytes(salt);
                byte[] cipherBytes = Convert.FromBase64String(cipherText);
                using (Aes encryptor = Aes.Create())
                {
                    Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(key, iv);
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
            catch (Exception e)
            {
                return e.Message;
            }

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

        public static int SendSMS(string mobileNo, string msg)
        {
            int flag = 0;
            try
            {
                WebClient client = new WebClient();
                string baseurl = ConfigurationManager.AppSettings["SMSURL"].ToString() + ConfigurationManager.AppSettings["SMSUsername"].ToString() + "&password=" + ConfigurationManager.AppSettings["SMSPassword"].ToString() + "&sendername=" + ConfigurationManager.AppSettings["SMSSenderID"].ToString() + "&mobileno=" + mobileNo + "&message=" + msg;
                Stream data = client.OpenRead(baseurl);
                StreamReader reader = new StreamReader(data);
                string s = reader.ReadToEnd();
                data.Close();
                reader.Close();
                flag = 1;
            }
            catch (Exception e) { }
            return flag;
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

        public static string IndianNumericFormat(Int64 number)
        {
            string result = string.Empty;
            string numberString = number > 0 ? number.ToString() : "";
            if (numberString != "")
            {
                int numberLength = numberString.Length;
                if (numberLength > 3 && numberLength <= 5)
                {
                    result = numberString.Substring(0, numberLength - 3) + "," + numberString.Substring(numberLength - 3, 3);
                }
                else if (numberLength > 5 && numberLength <= 7)
                {
                    result = numberString.Substring(0, numberLength - 5) + "," + numberString.Substring(numberLength - 5, 2) + "," + numberString.Substring(numberLength - 3, 3);
                }
                else if (numberLength > 7)
                {
                    result = numberString.Substring(0, numberLength - 7) + "," + numberString.Substring(numberLength - 7, 2) + "," + numberString.Substring(numberLength - 5, 2) + "," + numberString.Substring(numberLength - 3, 3);
                }
                else
                {
                    result = number.ToString();
                }
            }
            return result;
        }

        #endregion



        //IP Config
        public static string GetLocalIPAddress()
        {
            ////To check if you're connected or not:
            ////System.Net.NetworkInformation.NetworkInterface.GetIsNetworkAvailable();
            //var dd = HttpContext.Current.Request.UserHostAddress;
            //string _IPAddress = string.Empty;
            //var host = Dns.GetHostEntry(Dns.GetHostName());
            //foreach (var ip in host.AddressList)
            //{
            //    if (ip.AddressFamily == AddressFamily.InterNetwork)
            //    {
            //        _IPAddress = _IPAddress + ip.ToString() + ",";
            //    }
            //}
            ////throw new Exception("No network adapters with an IPv4 address in the system!");
            //return _IPAddress;

            string _LocalIP = string.Empty;
            var host = Dns.GetHostEntry(Dns.GetHostName());
            foreach (var ip in host.AddressList)
            {
                // Check for IPv4 and exclude loopback
                if (ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                {
                    _LocalIP = _LocalIP + ip.ToString() + " ";
                }
            }
            //throw new Exception("No network adapters with an IPv4 address in the system!");
            return _LocalIP;
        }
        public static string GetClientIPAddress()
        {
            //string _IPAddress = HttpContext.Current.Request.UserHostAddress;           
            //return _IPAddress;

            string ipaddress;
            ipaddress = HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"];
            if (ipaddress == "" || ipaddress == null)
                ipaddress = HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"];

            return ipaddress;

            //System.Net.IPHostEntry ipList;
            //ipList = Dns.GetHostByAddress(HttpContext.Current.Request.ServerVariables["REMOTE_HOST"].ToString());
            //return ipList.HostName.ToString();
            //return "12.12.12.12";
        }

        public static string GetEnvironmentMachineName()
        {
            return Environment.MachineName;
        }
        public static string GetEnvironmentUserName()
        {
            return Environment.UserName;
        }
        public static string GetEnvironmentUserDomainName()
        {
            return Environment.UserDomainName;
        }
        public static string GetEnvironmentOSVersion()
        {
            return Environment.OSVersion.ToString();
        }
    }
}
