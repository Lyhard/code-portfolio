float Add(float a, float b)
{
    return a + b;
}
float Subtract(float a, float b)
{
    return a - b;
}
float Multiply(float a, float b)
{
    return a * b;
}
float Divide(float a, float b)
{
    return a / b;
}
while (true)
{
    Console.Write("Enter an expression (or exit): ");
    string input = Console.ReadLine();
    if (input == "exit")
        break;
    string[] parts = input.Split(' ');
    float a = Convert.ToSingle(parts[0]);
    string sign = parts[1];
    float b = Convert.ToSingle(parts[2]);
    if (sign == "+")
        Console.WriteLine($"Result: {Add(a, b)}");
    else if (sign == "-")
        Console.WriteLine($"Result: {Subtract(a, b)}");
    else if (sign == "*")
        Console.WriteLine($"Result: {Multiply(a, b)}");
    else if (sign == "/")
        Console.WriteLine($"Result: {Divide(a, b)}");
}
Console.WriteLine("Program finished");