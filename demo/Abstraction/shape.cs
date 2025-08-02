using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace demo.Abstraction
{
    // Abstact Class : Partial class [Not fully impelemnted class]
    // concert Class : fully impelemnted class
    internal abstract class Shape
    {
        public double Dim01 { get; set; }
        public double Dim02 { get; set; }

        // Abstarct Method : Like Virtual method without implementation
        public abstract double GetArea();

        // Abstract Property : Like Virtual method without implementation
        public abstract double Perimeter { get; }

        public void print()
        {
            Console.WriteLine("hallo");
        }

    }
}
