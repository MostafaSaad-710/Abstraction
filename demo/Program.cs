using System;
using System.Drawing;
using System.Numerics;

namespace demo.Abstraction
{
    //internal abstract class Shape
    //{
    //    public double Dim01 { get; set; }
    //    public double Dim02 { get; set; }

    //    // Abstarct Method : Like Virtual method without implementation
    //    public abstract double GetArea();

    //    // Abstract Property : Like Virtual method without implementation
    //    public abstract double Perimeter { get; }

    //}

    //internal class Rectangle : Shape /* impelement and inherit from shape */
    //{
    //    public override double GetArea()
    //    {
    //        return Dim01 * Dim02;
    //    }

    //    public override double Perimeter
    //    {
    //        get
    //        {
    //            return (Dim01 + Dim02) * 2;
    //        }
    //    }

    //}
     
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Abstraction
            // 4. Abstraction :
            // abstract : C# keyword [class - methods - properties]
            // Abstract class
            // Abstract method
            // Abstract property

            // 2D shape

            //Rectangle rec = new Rectangle() { Dim01 = 10, Dim02 = 10 }; 

            //Console.WriteLine(rec.Perimeter );
            //Console.WriteLine( rec.GetArea() );
            //rec.print();

            #endregion

            #region Operator Overloading
            //Complex number : real , imag
            // 4 + 3 i

            //Operator_Overloading.Complex C01 = new Operator_Overloading.Complex() { Real = 3, Imag = 4 };
            //Operator_Overloading.Complex C02 = new Operator_Overloading.Complex() { Real = 4, Imag = 2 };

            //Console.WriteLine(C01);
            //Console.WriteLine(C02);

            //Console.WriteLine(C01 + C02);

            //++ --
            // Unary operator

            //Console.WriteLine( C01);
            //C01++;
            //Console.WriteLine(C01);

            //Console.WriteLine( );

            //Console.WriteLine(C02);
            //Operator_Overloading.Complex C03 = C02++;

            //Console.WriteLine(C02);



            // Comparsion Operator Binary : > < =< >=


            //if (C01 > C02)
            //{
            //    Console.WriteLine("C01 is greater than C02");
            //}
            //else { Console.WriteLine("C01 is NOT greater than C02"); }


            #endregion

            #region User Define Casting Operator

            //Operator_Overloading.Complex C01 = new Operator_Overloading.Complex() { Real = 3, Imag = 4 };

            //string s = (string) C01;
            //// (string) : Convert Complex Number To String

            ////Operator Overloading
            //// User Define Casting Operator

            //Console.WriteLine(s);

            //int x = (int) C01;
            //Console.WriteLine(x);

            #endregion

            #region Static

            // static means the member belongs to the class, not the object.
            // You can use it without creating an object (no need for 'new').
            // Used with variables, methods, and classes you don’t need to create objects from.

            #endregion

            #region sealed
            // sealed class: cannot be inherited by any other class.
            // sealed method: cannot be overridden in a derived class.
            // sealed property: cannot be overridden if it's part of a virtual/override chain.

            #endregion

            #region partial

            //// partial class: allows splitting the class code into multiple files.
            // partial method: lets you declare a method in one part and define it in another.
            // Used to organize big classes or work in teams without file conflicts.

            #endregion



        }
    }
}
