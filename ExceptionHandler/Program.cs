try
{
    int a = 10;
    float b = a / 0;
}
catch (DivideByZeroException divideByZeroEx)
{
    Console.WriteLine("Cannot divide by zero");
}
catch (Exception ex)
{
    throw ex;
}
finally
{
    Console.WriteLine("OK");
}

Console.ReadKey();