using System;
class Rational
{
    private int num;
    private int den;

    public Rational(int num, int den)
    {
        if (den == 0)
        {
            throw new ArgumentException("Знаменатель не может быть равен нулю");
        }
        if (den < 0)
        {
            num = -num;
            den = -den;
        }
        int g = Gcd(Math.Abs(num), den);
        this.num = num / g;
        this.den = den / g;
    }

    private static int Gcd(int a, int b)
    {
        while (b != 0)
        {
            int t = a % b;
            a = b;
            b = t;
        }
        if (a == 0)
        {
            return 1;
        }
        return a;
    }

    public int GetNum()
    {
        return num;
    }

    public int GetDen()
    {
        return den;
    }

    public static bool operator ==(Rational a, Rational b)
    {
        if (ReferenceEquals(a, b))
        {
            return true;
        }
        if (ReferenceEquals(a, null) || ReferenceEquals(b, null))
        {
            return false;
        }
        return a.num == b.num && a.den == b.den;
    }

    public static bool operator !=(Rational a, Rational b)
    {
        return !(a == b);
    }

    public override bool Equals(object obj)
    {
        Rational other = obj as Rational;
        if (ReferenceEquals(other, null))
        {
            return false;
        }
        return this == other;
    }
    public override int GetHashCode()
    {
        return num.GetHashCode() ^ den.GetHashCode();
    }

    public static bool operator <(Rational a, Rational b)
    {
        return (long)a.num * b.den < (long)b.num * a.den;
    }

    public static bool operator >(Rational a, Rational b)
    {
        return (long)a.num * b.den > (long)b.num * a.den;
    }

    public static bool operator <=(Rational a, Rational b)
    {
        return !(a > b);
    }

    public static bool operator >=(Rational a, Rational b)
    {
        return !(a < b);
    }

    public static Rational operator +(Rational a, Rational b)
    {
        return new Rational(a.num * b.den + b.num * a.den, a.den * b.den);
    }

    public static Rational operator -(Rational a, Rational b)
    {
        return new Rational(a.num * b.den - b.num * a.den, a.den * b.den);
    }

    public static Rational operator *(Rational a, Rational b)
    {
        return new Rational(a.num * b.num, a.den * b.den);
    }

    public static Rational operator /(Rational a, Rational b)
    {
        if (b.num == 0)
        {
            throw new DivideByZeroException("Деление на ноль");
        }
        return new Rational(a.num * b.den, a.den * b.num);
    }

    public static Rational operator %(Rational a, Rational b)
    {
        if (b.num == 0)
        {
            throw new DivideByZeroException("Деление на ноль");
        }
        int n = (a.num * b.den) % (b.num * a.den);
        return new Rational(n, a.den * b.den);
    }

    public static Rational operator ++(Rational a)
    {
        return new Rational(a.num + a.den, a.den);
    }

    public static Rational operator --(Rational a)
    {
        return new Rational(a.num - a.den, a.den);
    }

    public static implicit operator Rational(int n)
    {
        return new Rational(n, 1);
    }

    public static explicit operator int(Rational r)
    {
        return r.num / r.den;
    }

    public static explicit operator float(Rational r)
    {
        return (float)r.num / r.den;
    }

    public static explicit operator Rational(float f)
    {
        return new Rational((int)Math.Round(f * 10000), 10000);
    }

    public override string ToString()
    {
        if (den == 1)
        {
            return num.ToString();
        }
        return num + "/" + den;
    }
}