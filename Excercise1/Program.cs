int a;
int b;

Console.Write("Enter number a:");// chỗ nào cần nhập giá trị từ bàn phím thì dùng Write
a = Convert.ToInt32(Console.ReadLine());//chuyển đổi kiểu dữ liệu nếu biết chắc 2 kiểu chuyển đổi được dùng Convert, không chắc dùng TryParse
Console.Write("Enter number b:");// chỗ nào cần nhập giá trị từ bàn phím thì dùng Write
b = Convert.ToInt32(Console.ReadLine());
int total = a + b;
Console.WriteLine("Sum of {0} and {1} is: {2} ", a, b, total);// a truyền vào {0}, b truyền vào {1}, total truyền vào {2}

Console.Read();