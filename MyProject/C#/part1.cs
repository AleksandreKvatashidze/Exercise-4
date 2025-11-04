using System;

class Program
{
    static void Main()
    {
        int a = 5;
        string b = "5";
        double c = 5.0;

        Console.WriteLine("a + c = " + (a + c)); 


        Console.WriteLine("b + c (as string) = " + (b + c)); 

        Console.WriteLine("a + int.Parse(b) = " + (a + int.Parse(b))); 
        Console.WriteLine("Convert.ToDouble(b) + c = " + (Convert.ToDouble(b) + c)); 
    }
}
