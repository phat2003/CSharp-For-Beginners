using System;

namespace HelloWorld //cú pháp khai báo namespace
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string myName = "Pham Anh Tien Phat";//khai báo biến myName kiểu String và gán giá trị "Pham Anh Tien Phat"
            myName = myName.ToUpper();//chuyển đổi chuỗi myName thành chữ hoa bằng phương thức ToUpper() và gán lại cho biến myName
            Console.WriteLine("My name is: " + myName);
            Console.Read();

        }
    }
}