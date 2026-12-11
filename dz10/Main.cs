using System;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Rational a = new Rational(1, 2);
        Rational b = new Rational(3, 4);
        Rational c = new Rational(2, 4);
        Console.WriteLine("a = " + a + ", b = " + b + ", c = " + c);
        Console.WriteLine();
        Console.WriteLine("a == c: " + (a == c));
        Console.WriteLine("a != b: " + (a != b));
        Console.WriteLine("a.Equals(c): " + a.Equals(c));
        Console.WriteLine("a < b: " + (a < b));
        Console.WriteLine("a > b: " + (a > b));
        Console.WriteLine("a <= c: " + (a <= c));
        Console.WriteLine("a >= b: " + (a >= b));
        Console.WriteLine();

        Console.WriteLine("a + b = " + (a + b));
        Console.WriteLine("a - b = " + (a - b));
        Console.WriteLine("a * b = " + (a * b));
        Console.WriteLine("a / b = " + (a / b));
        Console.WriteLine("b % a = " + (b % a));
        Console.WriteLine();
        Rational d = new Rational(5, 3);
        d++;
        Console.WriteLine("d++ : " + d);
        d--;
        Console.WriteLine("d-- : " + d);
        Console.WriteLine();
        Rational e = 3;
        float f = (float)b;
        int i = (int)new Rational(7, 2);
        Rational g = (Rational)0.25f;
        Console.WriteLine("int -> Rational: " + e);
        Console.WriteLine("Rational -> float: " + f);
        Console.WriteLine("Rational -> int: " + i);
        Console.WriteLine("float -> Rational: " + g);
    }
}