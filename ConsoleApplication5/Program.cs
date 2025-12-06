using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApplication5
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(" enter first number:");
            int num1 = int.Parse(Console.ReadLine());
            Console.WriteLine(" enter second number:");
            int num2 = int.Parse(Console.ReadLine());
            int result = gcd(num1, num2);
            Console.WriteLine("result:"+ result);
            Console.ReadKey();

        }
        static int gcd(int a, int b)
        {
            if (b == 0)
                return a;
            return gcd(b, a % b);
        }
    }
}
