using System;

namespace HelloWorld //cú pháp khai báo namespace
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int number1 = 10;
            int number2 = 12;
            int number3, number4, number5;//khai báo nhiều biến cùng kiểu trong một dòng

            int sum = number1 + number2;//phép cộng hai số

            Console.WriteLine("Sum of " + number1 + " and " + number2 + ": " + sum);
            Console.Read();//giữ cửa sổ console mở sau khi chạy chương trình

            float floatNumber1 = 1.2f;
            float floatNumber2 = 1.3f;

            float floatSum = floatNumber1 + floatNumber2;//phép cộng hai số thực
            float divFloat = floatNumber1 / floatNumber2;//phép chia hai số thực
            float multiFloat = floatNumber1 * floatNumber2;//phép nhân hai số thực

            Console.WriteLine("Sum of " + floatNumber1 + " and " + floatNumber2 + ": " + floatSum);
            Console.WriteLine("Division of " + floatNumber1 + " by " + floatNumber2 + ": " + divFloat);
            Console.WriteLine("Multiplication of " + floatNumber1 + " and " + floatNumber2 + ": " + multiFloat);
            Console.Read();

        }
    }
}