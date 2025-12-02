using System;

namespace OOPLib
{
    public class Fraction : IComparable<Fraction>
    {
        public int Numerator { get; private set; }
        public int Denominator { get; private set; }

        public Fraction()
        {
            Numerator = 0;
            Denominator = 1;
        }

        public Fraction(int numerator)
        {
            Numerator = numerator;
            Denominator = 1;
        }

        public Fraction(int numerator, int denominator)
        {
            if (denominator == 0)
                throw new DivideByZeroException("Знаменник не може дорівнювати нулю.");

            if (denominator < 0)
            {
                numerator = -numerator;
                denominator = -denominator;
            }

            Numerator = numerator;
            Denominator = denominator;
            Reduce();
        }

        public Fraction(Fraction other)
        {
            if (other == null) throw new ArgumentNullException(nameof(other));
            Numerator = other.Numerator;
            Denominator = other.Denominator;
        }

        public void Reduce()
        {
            int g = Gcd(Math.Abs(Numerator), Denominator);
            if (g > 1)
            {
                Numerator /= g;
                Denominator /= g;
            }
        }

        private static int Gcd(int a, int b)
        {
            while (b != 0)
            {
                int t = a % b;
                a = b;
                b = t;
            }
            return a == 0 ? 1 : a;
        }

        public static explicit operator double(Fraction f)
        {
            if (f == null) throw new ArgumentNullException(nameof(f));
            return (double)f.Numerator / f.Denominator;
        }

        public static Fraction operator +(Fraction f)
        {
            if (f == null) throw new ArgumentNullException(nameof(f));
            return new Fraction(f);
        }

        public static Fraction operator -(Fraction f)
        {
            if (f == null) throw new ArgumentNullException(nameof(f));
            return new Fraction(-f.Numerator, f.Denominator);
        }

        public static Fraction operator +(Fraction a, Fraction b)
        {
            if (a == null || b == null) throw new ArgumentNullException();
            int num = a.Numerator * b.Denominator + b.Numerator * a.Denominator;
            int den = a.Denominator * b.Denominator;
            return new Fraction(num, den);
        }

        public static Fraction operator -(Fraction a, Fraction b)
        {
            if (a == null || b == null) throw new ArgumentNullException();
            int num = a.Numerator * b.Denominator - b.Numerator * a.Denominator;
            int den = a.Denominator * b.Denominator;
            return new Fraction(num, den);
        }

        public static Fraction operator *(Fraction a, Fraction b)
        {
            if (a == null || b == null) throw new ArgumentNullException();
            int num = a.Numerator * b.Numerator;
            int den = a.Denominator * b.Denominator;
            return new Fraction(num, den);
        }

        public static Fraction operator /(Fraction a, Fraction b)
        {
            if (a == null || b == null) throw new ArgumentNullException();
            if (b.Numerator == 0)
                throw new DivideByZeroException("Ділення на нульовий дріб заборонено.");

            int num = a.Numerator * b.Denominator;
            int den = a.Denominator * b.Numerator;
            return new Fraction(num, den);
        }

        public static bool operator >(Fraction a, Fraction b)
        {
            return Compare(a, b) > 0;
        }

        public static bool operator <(Fraction a, Fraction b)
        {
            return Compare(a, b) < 0;
        }

        public static bool operator >=(Fraction a, Fraction b)
        {
            return Compare(a, b) >= 0;
        }

        public static bool operator <=(Fraction a, Fraction b)
        {
            return Compare(a, b) <= 0;
        }

        public static bool operator ==(Fraction a, Fraction b)
        {
            if (ReferenceEquals(a, b)) return true;
            if (a is null || b is null) return false;
            return a.Numerator == b.Numerator && a.Denominator == b.Denominator;
        }

        public static bool operator !=(Fraction a, Fraction b)
        {
            return !(a == b);
        }

        private static int Compare(Fraction a, Fraction b)
        {
            if (a == null && b == null) return 0;
            if (a == null) return -1;
            if (b == null) return 1;

            long left = (long)a.Numerator * b.Denominator;
            long right = (long)b.Numerator * a.Denominator;
            return left.CompareTo(right);
        }

        public int CompareTo(Fraction other)
        {
            return Compare(this, other);
        }

        public override bool Equals(object obj)
        {
            if (obj is not Fraction other) return false;
            return this == other;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Numerator, Denominator);
        }

        public override string ToString()
        {
            return $"{Numerator}/{Denominator}";
        }
    }
}
