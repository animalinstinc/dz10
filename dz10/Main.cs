using System;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Complex a = new Complex(2, 3);
        Complex b = new Complex(1, -4);
        Complex c = new Complex(2, 3);

        Console.WriteLine("a = " + a);
        Console.WriteLine("b = " + b);
        Console.WriteLine("c = " + c);
        Console.WriteLine();

        Console.WriteLine("a + b = " + (a + b));
        Console.WriteLine("a - b = " + (a - b));
        Console.WriteLine("a * b = " + (a * b));
        Console.WriteLine();

        Console.WriteLine("a == c: " + (a == c));
        Console.WriteLine("a != b: " + (a != b));
        Console.WriteLine("a == b: " + (a == b));
        Console.WriteLine("a.Equals(c): " + a.Equals(c));
    }
}