using System.ComponentModel.DataAnnotations;

namespace 重载练习题
{
    internal class Program
    {
        static int Sum(int a,int b)
        {
            
            return a>b?a:b;
        }
        static double Sum(double a, double b) {

            return a > b ? a : b;
        }
        static float Sum(float a, float b) {
            return a > b ? a : b;
        }


        static int Sum2(params int[] a)
        {
            int max = a[0];
            for (int i = 1; i < a.Length; i++)
            {
                if(a[i] > max)
                {
                    max = a[i];
                    
                }
            }
            return max;
        }
        static double Sum2(params double[] a)
        {
            double max = a[0];
            for (int i = 1; i < a.Length; i++)
            {
                if (a[i] > max)
                {
                    max = a[i];

                }
            }
            return max;

        }


        static float Sum2(params float[] a)
        {
           float  max = a[0];
            for (int i = 1; i < a.Length; i++)
            {
                if (a[i] > max)
                {
                    max = a[i];

                }
            }
            return max;

        }
        static void Main(string[] args)
        {
            //Console.WriteLine("Hello, World!");
            Console.WriteLine(Sum2(1,2,3,4,5));
            Console.WriteLine(Sum2(1.5, 2.5,3.5,4.5,5.5));
            Console.WriteLine(Sum2(1.8f, 2.2f,3.3f,4.4f,5.5f));
        }
    }
}
