//const double PI = 3.14;
//Console.Write("Enter radius of circle: ");
//double radius = double.Parse(Console.ReadLine());
//double area = radius * radius * PI;
//Console.WriteLine("Area of circle {0}", area);
//Console.Read();


const double PI = 3.14;
Console.Write("Enter radius of circle: ");
bool isValid = double.TryParse(Console.ReadLine(), out double radius);
if (isValid)
{
    double area = radius * radius * PI;
    Console.WriteLine("Area of circle {0}", area);
}
else
{
    Console.WriteLine("Your radius is not valid.");
}

Console.Read();