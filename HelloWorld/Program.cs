using System;

namespace HelloWorld //cú pháp khai báo namespace
{
    
    internal class Program
    {
        // Constants as a fields
        const double PI = 3.14159; //cú pháp khai báo hằng số
        const int NumberOfWeeksInYear = 52; //cú pháp khai báo hằng số
        const int NumberOfMonthsInYear = 12; //cú pháp khai báo hằng số
        const string MyBirthday = "01/01/2000"; //cú pháp khai báo hằng số
        /* những số hoặc những dữ liệu nào mà chúng ta biết chắc rằng nó sẽ không thay đổi như là số pi, số tuần trong một năm, số tháng trong một năm thì chúng ta sẽ khai báo nó là const (hằng số) để đảm bảo rằng nó sẽ không bị thay đổi trong quá trình thực thi của chương trình
         * nếu cố gán giá trị khác cho biến const thì sẽ xuất hiện thông báo lỗi.
         * Lưu ý: hằng số const phải được khởi tạo giá trị ngay khi khai báo, nếu không sẽ xuất hiện thông báo lỗi.
         * */
        static void Main(string[] args)
        {
            double radius = 10;
            //NumberOfMonthsInYear = 13; //gán giá trị cho const sẽ báo lỗi
            Console.WriteLine("My birthday is {0}", MyBirthday);//cái nào được dùng sẽ có màu đậm, còn không dù thì sẽ có màu mờ
            Console.WriteLine(radius * radius * PI);
            Console.ReadKey();//giống read() xài nào cũng được

        }
    }
}