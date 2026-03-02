using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvenOrOddChecker
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Even or Odd Checker");
            Console.Write("Enter a number: ");
            int num = Convert.ToInt32(Console.ReadLine());

            if (num % 2 == 0)
            {
                Console.WriteLine(num + " is Even.");
            }
            else
            {
                Console.WriteLine(num + " is Odd.");
            }
        }
    }
}
