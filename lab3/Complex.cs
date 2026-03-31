using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab3
{
    public class Complex : Pair
    {
        public double Real { get; set; }
        public double Imag { get; set; }

        public Complex(double r, double i)
        {
            Real = r;
            Imag = i;
        }

        public override Pair Add(Pair other)
        {
            Complex c = (Complex)other;
            return new Complex(Real + c.Real, Imag + c.Imag);
        }

        public override Pair Sub(Pair other)
        {
            Complex c = (Complex)other;
            return new Complex(Real - c.Real, Imag - c.Imag);
        }

        public override Pair Mul(Pair other)
        {
            Complex c = (Complex)other;
            return new Complex(
                Real * c.Real - Imag * c.Imag,
                Real * c.Imag + Imag * c.Real
            );
        }

        public override Pair Div(Pair other)
        {
            Complex c = (Complex)other;
            double denom = c.Real * c.Real + c.Imag * c.Imag;

            if (denom == 0) throw new DivideByZeroException();

            return new Complex(
                (Real * c.Real + Imag * c.Imag) / denom,
                (Imag * c.Real - Real * c.Imag) / denom
            );
        }

        public override string ToString()
        {
            return $"{Real} + {Imag}i";
        }
    }
}

