using System;
using System.IO;

namespace CSAttributes
{
    public struct Fraction
    {
        public int numerator { get; set; }
        public int denominator { get; set; }

        public Fraction(int numerator, int denominator)
        {
            this.numerator = numerator;
            this.denominator = denominator;
        }

        public override string ToString() => $"{numerator}/{denominator}";
    }
}
