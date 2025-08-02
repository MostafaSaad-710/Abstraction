using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace demo.Abstraction
{
    internal class Rectangle : Shape /* impelement and inherit from shape */
    {
        public override double GetArea()
        {
            return Dim01 * Dim02;
        }

        public override double Perimeter
        {
            get
            {
                return (Dim01 + Dim02) * 2;
            }
        }



    }
}
