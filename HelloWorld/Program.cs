using System;

namespace HelloWorld //cú pháp khai báo namespace
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string myName = "Pham Anh Tien Phat";//khai báo biến myName kiểu String và gán giá trị "Pham Anh Tien Phat"
            string[] myNames = myName.Split(' ');//chuyển đổi chuỗi myName thành chữ hoa bằng phương thức ToUpper() và gán lại cho biến myName
            GoShopping();//gọi phương thức GoShopping() bên dưới
            /*
             Comment nhiều dòng.
             */
            Console.WriteLine("My name is: " + myName);
            Console.Read();

        }
        /// <summary>
        /// comment dạng xml
        /// </summary>
        static void GoShopping()//muốn gọi phương thức GoShopping() ở chỗ khác thì phải ghi là static,nếu không sẽ báo lỗi.
        {
            //Method content
        }
    }
    class PersonHub
    {

    }
}