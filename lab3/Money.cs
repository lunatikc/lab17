using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab3
{
    public class Money : Pair
    {
        public long Hrn { get; set; }
        public byte Kop { get; set; }

        public Money(long h, byte k)
        {
            Hrn = h;
            Kop = k;
            Normalize();
        }

        private void Normalize()
        {
            Hrn += Kop / 100;
            Kop %= 100;
        }

        public override Pair Add(Pair other)
        {
            Money m = (Money)other;
            return new Money(Hrn + m.Hrn, (byte)(Kop + m.Kop));
        }

        public override Pair Sub(Pair other)
        {
            Money m = (Money)other;
            long t1 = Hrn * 100 + Kop;
            long t2 = m.Hrn * 100 + m.Kop;

            long res = t1 - t2;
            return new Money(res / 100, (byte)(res % 100));
        }

        public override Pair Mul(Pair other)
        {
            Money m = (Money)other;
            long t1 = Hrn * 100 + Kop;
            long t2 = m.Hrn * 100 + m.Kop;

            long res = (t1 * t2) / 100;
            return new Money(res / 100, (byte)(res % 100));
        }

        public override Pair Div(Pair other)
        {
            Money m = (Money)other;
            long t1 = Hrn * 100 + Kop;
            long t2 = m.Hrn * 100 + m.Kop;

            if (t2 == 0) throw new DivideByZeroException();

            long res = t1 / t2;
            return new Money(res, 0);
        }

        public override string ToString()
        {
            return $"{Hrn} грн {Kop} коп";
        }
    }
}
