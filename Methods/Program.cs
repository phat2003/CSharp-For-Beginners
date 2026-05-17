using System;   

namespace Methods //cú pháp khai báo namespace
{

    internal class Program
    {

        public static void Main(string[] args)
        {
            Console.WriteLine("Sum of 2 and 3 is: {0}", Add(2, 3));
            Multiple(2, 3);
            Console.Read();

        }
        public static int Add(int number1, int number2) //cú pháp khai báo phương thức, phương thức này có tên là Add, có kiểu trả về là int, có 2 tham số đầu vào là a và b đều có kiểu int
        {
            return number1 + number2; //phương thức này sẽ trả về tổng của a và b
        }
        public static void Multiple(int number1, int number2) //cú pháp khai báo phương thức, phương thức này có tên là Multiple, có kiểu trả về là void (không trả về giá trị nào), có 2 tham số đầu vào là a và b đều có kiểu int
        {
            Console.WriteLine("Multiple {0} and {1} is {2}:",number1,number2, number1 * number2); //phương thức này sẽ in ra tích của a và b
        }
    }
}