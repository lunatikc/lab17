using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab3
{
    public abstract class Pair
    {
        public abstract Pair Add(Pair other);
        public abstract Pair Sub(Pair other);
        public abstract Pair Mul(Pair other);
        public abstract Pair Div(Pair other);

        public abstract string ToString();
    }
}
