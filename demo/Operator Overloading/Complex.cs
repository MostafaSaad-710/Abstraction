using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace demo.Operator_Overloading
{
    internal class Complex
    {
        public int Real { get; set; }
        public int Imag { get; set; }


        //Operator Overloading
        // + -
        // Must Be : Public - Static

        // Binary : + - * / %

        public static Complex operator +(Complex left , Complex Right)
        {
            return new Complex()
            {
                 Real = (left?.Real ?? 0) + (Right?.Real ?? 0),
                 Imag = (left?.Imag ?? 0) + (Right?.Imag ?? 0 )
            };
        }

        public static Complex operator -(Complex left, Complex Right)
        {
            return new Complex()
            {
                Real = (left?.Real ?? 0) - (Right?.Real ?? 0),
                Imag = (left?.Imag ?? 0) - (Right?.Imag ?? 0)
            };
        }


        //Operator Overloading
        // ++ --
        // Must Be : Public - Static
        // Unary

        public static Complex operator ++(Complex comp)
        {
            if (comp != null)
            {
                    comp.Real++;
                    return comp;
            };
            return new Complex();
        }

        public static Complex operator --(Complex comp)
        {
            if (comp != null)
            {
                comp.Real--;
                return comp;
            }
            ;
            return new Complex();
        }

        // Comparsion Operator Binary : > < =< >=
        // Return Must Be : Boolean

        public static bool operator >(Complex left, Complex Right)
        {
            if(left.Real == Right.Real)
            {
                return left.Imag > Right.Imag;
            }
            return left.Real > Right.Real;
        }
        public static bool operator <(Complex left, Complex Right)
        {
            if (left.Real == Right.Real)
            {
                return left.Imag < Right.Imag;
            }
            return left.Real < Right.Real;
        }
        public static bool operator >=(Complex left, Complex Right)
        {
            if (left.Real == Right.Real)
            {
                return left.Imag >= Right.Imag;
            }
            return left.Real >= Right.Real;
        }
        public static bool operator <=(Complex left, Complex Right)
        {
            if (left.Real == Right.Real)
            {
                return left.Imag <= Right.Imag;
            }
            return left.Real <= Right.Real;
        }


        // User Define Casting Operator
        // Complex -----> string
        // Function : public - static

        // Implicit - Explicit
        public static explicit operator string(Complex comp)
        {
            return comp.ToString();
        }
        public static explicit operator int(Complex comp)
        {
            return comp.Real;
        }

        public override string ToString()
        {
            return $"{Real} + {Imag}i ";
        }
    } 
}
