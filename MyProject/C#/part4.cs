using System;

class Calculator
{
    public static double Calculate(double a, double b, char op)
    {
        return op switch
        {
            '+' => a + b,
            '-' => a - b,
            '*' => a * b,
            '/' => a / b,
            _ => throw new ArgumentException("Invalid operator")
        };
    }

    static void Main()
    {
        Console.WriteLine(Calculate(5, 2.5, '+')); 
        Console.WriteLine(Calculate(10, 3, '/'));  
    }
}
