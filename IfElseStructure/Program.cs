using System.Text;

Console.OutputEncoding = Encoding.UTF8;

//Console.WriteLine("nhập 1 số:");
//int number = int.Parse(Console.ReadLine());

//if (number % 2 == 0)
//{
//    Console.WriteLine("Đây là số chẵn");
//}
//else
//{
//    Console.WriteLine("Đây là số lẻ");
//}
//Console.Read();

//Console.WriteLine("nhập vào giá sản phẩm:");
//double price = double.Parse(Console.ReadLine());
//Console.WriteLine("Đã bao gồm thuế VAT chưa? (y/n)");
//string answer = Console.ReadLine();
//bool includeVAT = answer == "y" ? true : false;

//if (!includeVAT)
//{
//    price += (price * 0.1);
//}

//Console.WriteLine("Giá sản phẩm sau thuế VAT là: " + price);

//Console.Read();

Console.WriteLine("Nhập vào trọng lượng cơ thể (kg) của bạn:");
double weight = double.Parse(Console.ReadLine());
Console.WriteLine("Nhập vào chiều cao (cm) của bạn:");
double height = double.Parse(Console.ReadLine());

double bmiIndex = weight / (height * height);
Console.WriteLine("Chỉ số BMI của bạn là: {0} ", bmiIndex);
if (bmiIndex < 18.5)
{
    Console.WriteLine("Bạn quá gầy");
}
else
{
    if (bmiIndex >= 18.5 && bmiIndex < 25)
    {
        Console.WriteLine("Bạn đã đạt chuẩn");
    }
    else if (bmiIndex > 25 && bmiIndex <= 30)
    {
        Console.WriteLine("Bạn thừa cân");
    }
    else if (bmiIndex > 30 && bmiIndex <= 40)
    {
        Console.WriteLine("Bạn béo phì");
    }
    else
    {
        Console.WriteLine("Bạn rất béo, cần giảm cân ngay");
    }
}    
Console.WriteLine();

Console.Read();