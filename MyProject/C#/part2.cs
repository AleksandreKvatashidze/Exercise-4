using System;

class Program
{
    static void Main()
    {
        dynamic x = 10;
        Console.WriteLine($"x = {x}, type = {x.GetType()}");

        x = "ten";
        Console.WriteLine($"x = {x}, type = {x.GetType()}");

        x = true;
        Console.WriteLine($"x = {x}, type = {x.GetType()}");
    }
}
