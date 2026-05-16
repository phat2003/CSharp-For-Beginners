using System;

namespace HelloWorld //cú pháp khai báo namespace
{
    
    internal class Program
    {
        

        static void Main(string[] args)
        {
            string value = "5.0";
            int result;
            bool isValid = int.TryParse(value, out result);

        }
    }
}