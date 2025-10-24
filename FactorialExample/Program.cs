using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactorialExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a number:");
            int n = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter factorial number:");
            int fact = Convert.ToInt32(Console.ReadLine());
            for(int i = 1; i <=n; i++)
            {
                fact = fact * i;
            }
            Console.WriteLine("Factorial of " + n + " is : " + fact);
        }
    }
}
