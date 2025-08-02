namespace Assighment
{
    public class Duration
    {
        public int Hours { get; set; }
        public int Minutes { get; set; }
        public int Seconds { get; set; }

        public Duration()
        {

        }
        public Duration(int h, int m, int s)
        {
            Hours = h;
            Minutes = m;
            Seconds = s;
        }

        public Duration(int n)
        {
            Hours = n / 3600;
            Minutes = (n % 3600) / 60;
            Seconds = (n % 3600) % 60;
        }

        // Operator OverLoading

        public static Duration operator +(Duration a, Duration b)
        {
            return new Duration()
            {
                Hours = a.Hours + b.Hours,
                Minutes = a.Minutes + b.Minutes,
                Seconds = a.Seconds + b.Seconds
            };

        }

        public static Duration operator +(Duration a, int n)
        {
            return new Duration()
            {
                Hours = a.Hours + (n / 3600),
                Minutes = a.Minutes + ((n % 3600) / 60),
                Seconds = a.Seconds + ((n % 3600) % 60)
            };
        }

        public static Duration operator +(int n, Duration a)
        {
            return new Duration()
            {
                Hours = a.Hours + (n / 3600),
                Minutes = a.Minutes + ((n % 3600) / 60),
                Seconds = a.Seconds + ((n % 3600) % 60)
            };
        }
        public static Duration operator ++(Duration a)
        {
            return new Duration()
            {
                Hours = a.Hours,
                Minutes = a.Minutes + 1,
                Seconds = a.Seconds
            };
        }
        public static Duration operator --(Duration a)
        {
            return new Duration()
            {
                Hours = a.Hours,
                Minutes = a.Minutes - 1,
                Seconds = a.Seconds
            };
        }
        public static Duration operator -(Duration a, Duration b)
        {
            return new Duration()
            {
                Hours = a.Hours - b.Hours,
                Minutes = a.Minutes - b.Minutes,
                Seconds = a.Seconds - b.Seconds
            };

        }

        public static bool operator >(Duration a, Duration b)
        {
            if (a.Hours == b.Hours)
            {
                if (a.Minutes == b.Minutes)
                {
                    return a.Seconds > b.Seconds;
                }
                return a.Minutes > b.Minutes;
            }
            return a.Hours > b.Hours;
        }

        public static bool operator <(Duration a, Duration b)
        {
            if (a.Hours == b.Hours)
            {
                if (a.Minutes == b.Minutes)
                {
                    return a.Seconds < b.Seconds;
                }
                return a.Minutes < b.Minutes;
            }
            return a.Hours < b.Hours;
        }
        public override string ToString()
        {
            return $" Hours: {Hours}, Minutes: {Minutes}, Seconds: {Seconds}";
        }

    }


    public static class Maths
    {
        public static double Add(double a, double b)
        {
            return a + b;
        }

        public static double Subtract(double a, double b)
        {
            return a - b;
        }

        public static double Multiply(double a, double b)
        {
            return a * b;
        }

        public static double Divide(double a, double b)
        {
            return a / b;
        }


    }
    internal class Program
    {
        static void Main(string[] args)
        {

            // first Project:

            #region Required Constructors
            //Duration D1 = new Duration(1, 10, 15);
            //Console.WriteLine(D1.ToString());

            //Duration D2 = new Duration(3600);
            //Console.WriteLine(D2.ToString());

            //Duration D3 = new Duration(7800);
            //Console.WriteLine(D3.ToString());

            //Duration D4 = new Duration(666);
            //Console.WriteLine(D4.ToString());

            #endregion

            #region Operator OverLoading

            //Duration D1 = new Duration(1, 10, 15);
            //Duration D2 = new Duration(7800);  
            //Duration D3;

            //Console.WriteLine( D1);
            //Console.WriteLine( D2);

            //// 1. D3 = D1 + D2
            //D3 = D1 + D2;
            //Console.WriteLine( D3);

            //// 2. D3 = D1 + 7800
            //D3 = D1 + 7800;
            //Console.WriteLine( D3);

            //// 3. D3 = 666 + D3
            //D3 = 666 + D3;
            //Console.WriteLine( D3);

            //// 4. D3 = ++D1 (Increase one minute)
            //D3 = ++D1;
            //Console.WriteLine( D3);

            //// 5. D3 = --D2 (Decrease one minute)
            //D3 = --D2;
            //Console.WriteLine( D3);

            //// 6. D1 = D1 - D2
            //D1 = D1 - D2;
            //Console.WriteLine( D1);

            //// 7. if (D1 > D2)
            //if (D1 > D2)
            //{
            //    Console.WriteLine("D1 is greater than D2");
            //}
            //else
            //{
            //    Console.WriteLine("D1 is NOT greater than D2");
            //}

            #endregion

            //Second Project: 

            #region Second Project

            //Console.WriteLine(Maths.Add(5, 3));
            //Console.WriteLine(Maths.Subtract(5, 3));
            //Console.WriteLine(Maths.Multiply(5, 3));
            //Console.WriteLine(Maths.Divide(10, 2)); 
            #endregion

        }
    }
}
