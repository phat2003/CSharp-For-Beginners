using System;

namespace HelloWorld //cú pháp khai báo namespace
{
    class Student
    {
        public string StudentName { set; get; }//biến này cho phép nhận và gán giá trị cho nó.
    }
    internal class Program
    {
        /* kiểu tham trị
        static void ChangeValue(int x)
        {
            x = 10;
            Console.WriteLine(x);
        }
        static void Main(string[] args)
        {
            int i = 100;
            Console.WriteLine(i);//in ra giá trị của i trước khi gọi hàm ChangeValue là 100

            ChangeValue(i);//in ra giá trị của i sau khi gọi hàm ChangeValue là 10 nhưng giá trị của i vẫn là 100 vì tham số x trong hàm ChangeValue chỉ là một bản sao của i (biến tham trị), không phải là tham chiếu đến i

            Console.WriteLine(i);//in ra giá trị của i sau khi gọi hàm ChangeValue là 100 vì giá trị của i không bị thay đổi bởi hàm ChangeValue

            Console.Read();
        }
        */


        static void ChangeValue(int x)
        {
            x = 10;
            Console.WriteLine(x);
        }

        static void ChangeReferenceType(Student sdt2)
        {
            sdt2.StudentName = "Steve";//tham chiếu đến StudentName và gán giá trị cho biến StudentName được phép get và set cho biến này như đã khai báo cho class Student ở trên.
        }

        static void Main(string[] args)
        {
            Student sdt1 = new Student();
            sdt1.StudentName = "Bill";

            ChangeReferenceType(sdt1);

            Console.WriteLine(sdt1.StudentName);//in ra giá trị của StudentName sau khi gọi hàm ChangeReferenceType là "Steve" vì tham số sdt2 trong hàm ChangeReferenceType là một tham chiếu đến đối tượng StudentName, nên khi thay đổi giá trị của StudentName thông qua sdt2 thì giá trị của StudentName trong đối tượng sdt1 cũng bị thay đổi theo.

            Console.Read();
        }
    }
}