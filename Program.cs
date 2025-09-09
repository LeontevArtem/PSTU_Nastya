using System;

namespace LAB_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Task_1();
            //Task_2();
            Task_3();
        }
        public static void Task_1()
        {
            int m, n;
            float x;
            Console.Write("n?");
            n = Convert.ToInt32(Console.ReadLine());
            Console.Write("m?");
            m = Convert.ToInt32(Console.ReadLine());
            Console.Write($"n++*m={n++ * m} ");
            Console.Write($"n++*m={m-- < n} ");
            Console.Write($"n++*m={++m > n}");
            Console.Write("\nx?");
            x = Convert.ToInt32(Console.ReadLine());
            if ((x + Math.Pow(Math.Abs(x), 1 / 4)) < 0)
            {
                Console.WriteLine("нельзя вычислить выражение");
            }
            else Console.Write(Math.Sqrt(x + Math.Pow(Math.Abs(x), 1 / 4)) + Math.Abs(x));
        }
        public static void Task_2()
        {
            double x, y;
            Console.Write("x?");
            x = Convert.ToDouble(Console.ReadLine());
            Console.Write("y?");
            y = Convert.ToDouble(Console.ReadLine());
            bool isInArea = (x <= (Math.Sqrt(1 - y * y)) && (y <= (Math.Sqrt(1 - x * x)) && ((x <= 0 && y >= 0) || (x >= 0 && y <= 0))));
            if (isInArea) Console.WriteLine("True");
            else Console.WriteLine("False");
        }
        public static void Task_3()
        {
            Task_3_float((float)1000, (float)0.0001);
            Task_3_double((double)1000, (double)0.0001);
        }
        public static void Task_3_float(float a, float b)
        {
            float res = ((a + b) * (a + b)-(a*a+2*a*b))/b*b;
            Console.WriteLine(res);

        }
        public static void Task_3_double(double a, double b)
        {
            double res = ((a + b) * (a + b) - (a * a + 2 * a * b)) / b * b;
            Console.WriteLine(res);
        }
    }
}
