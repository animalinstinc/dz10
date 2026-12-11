using System;

class Complex
{
    private double re;
    private double im;

    public Complex(double re, double im)
    {
        this.re = re;
        this.im = im;
    }

    public double GetRe()
    {
        return re;
    }

    public double GetIm()
    {
        return im;
    }

    public static Complex operator +(Complex a, Complex b)
    {
        return new Complex(a.re + b.re, a.im + b.im);
    }

    public static Complex operator -(Complex a, Complex b)
    {
        return new Complex(a.re - b.re, a.im - b.im);
    }

    public static Complex operator *(Complex a, Complex b)
    {
        return new Complex(a.re * b.re - a.im * b.im,
                           a.re * b.im + a.im * b.re);
    }

    public static bool operator ==(Complex a, Complex b)
    {
        if (ReferenceEquals(a, b))
        {
            return true;
        }
        if (ReferenceEquals(a, null) || ReferenceEquals(b, null))
        {
            return false;
        }
        return a.re == b.re && a.im == b.im;
    }

    public static bool operator !=(Complex a, Complex b)
    {
        return !(a == b);
    }

    public override bool Equals(object obj)
    {
        Complex other = obj as Complex;
        if (ReferenceEquals(other, null))
        {
            return false;
        }
        return this == other;
    }

    public override int GetHashCode()
    {
        return re.GetHashCode() ^ im.GetHashCode();
    }

    public override string ToString()
    {
        if (im >= 0)
        {
            return re + " + " + im + "i";
        }
        return re + " - " + Math.Abs(im) + "i";
    }
}