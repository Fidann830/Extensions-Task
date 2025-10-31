namespace Extensions
{
    internal class Program
    {
        static void Main()
        {
            int num = 99;
            bool result1 = num.IsOdd();
            bool result2 = num.IsEven();

            Console.WriteLine("IsOdd method:" + result1);
            Console.WriteLine("IsEven method:" + result2);

            string text = "bu 1 Extensions Taskıdır.";
            string capitalized = text.Capitalize();
            string substringed = text.CustomSubstring(2, 4);


            Console.WriteLine("Capitalize method:" + capitalized);
            Console.WriteLine("CustomSubstring method:" + substringed);


            bool found1 = text.CustomContains("bu");
            bool found2 = text.HasDigit();

            Console.WriteLine("Contains method:" + found1);
            Console.WriteLine("HasDigit method:" + found2);
        }
    }
}
