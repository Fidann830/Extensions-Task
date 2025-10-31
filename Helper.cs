using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Extensions
{
    public static class Helper
    {

        public static bool IsOdd(this int num)
        {
            if (num % 2 == 1)
            {
                return true;
            }
            return false;
        }

        public static bool IsEven(this int num)
        {
            if (num % 2 == 0)
            {
                return true;
            }
            return false;
        }
        public static bool HasDigit(this string text)
        {
            foreach (char t in text)
            {
                if (t >= 0 || t <= 9)
                {
                    return true;
                }
                else
                    return false;
            }
            return false;

        }
        public static bool CheckPassword(this string password)
        {
            if(string.IsNullOrEmpty(password) || password.Length <8)
                return false;

            bool hasUpper = false;
            bool hasLower = false;
            bool hasDigit = HasDigit(password);
            foreach (char t in password)
            {
                if(char.ToUpper(t) == t)
                    hasUpper = true;
                if(char.ToLower(t) == t)
                    hasLower = true;
                if (hasUpper && hasLower && hasDigit)
                    return true;
            }
            return false;  
        }
        public static string Capitalize(this string text)
        {
            if(string.IsNullOrEmpty (text))
                return text;
            return char.ToUpper(text[0])+ text.CustomSubstring(1);
        }
        public static bool CustomContains(this string text, string str)
        {
            if (text == null || str == null)
                return false;
            if (str.Length == 0)
                return true;

            for (int i = 0; i < text.Length - str.Length; i++)
            {
                bool found = true;
                for (global::System.Int32 j = 0; j < str.Length; j++)
                {
                    if (text[i + j] != str[j])
                    {
                        found = false;
                        break;
                    }
                }
                if (found)
                {
                    return true;
                }

            }
            return false;
        }
        public static bool CustomContains(this string text, char c)
        {
            if (text == null)
                return false;
            foreach (char t in text)
            {
                if (t == c) return true;
            }
            return false;

        }
        public static string CustomSubstring(this string text, int startindex)
        {
            if (text == null || startindex <0 || startindex> text.Length)
                return "Uncorrect index";
           
            StringBuilder sba = new StringBuilder();

            for (int i = startindex; i <text.Length ; i++)
            {
                sba.Append(text[i]);
                
            }
            return sba.ToString();

        }
        public static string CustomSubstring(this string text, int startindex, int length)
        {
            if (text == null || startindex < 0 || startindex > text.Length || length < 0 || startindex + length > text.Length)
                return "Uncorrect indexes";

            StringBuilder sba = new StringBuilder();

            for (int i = startindex; i < startindex+length; i++)
            {
                sba.Append(text[i]);

            }
            return sba.ToString();
        }

        //public static string CustomSubstring(this string text, int startindex, int length)
        //{
        //    if (text == null || startindex < 0 || startindex > text.Length || length < 0 || startindex + length > text.Length)
        //        return "Uncorrect indexes";
        //    string result = "";
        //    for (int i = startindex; i < length; i++)
        //    {
        //        result += text[i];

        //    }
        //    return result;
        //}


    }
}
