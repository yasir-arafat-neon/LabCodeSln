using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabCode
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a, b;
            char c;
            Console.Write("Please enter + or - or x or /: ");
            c = Console.ReadLine()[0];

            Console.Write("Please enter 1st number: ");
            a = Convert.ToInt32(Console.ReadLine());

            Console.Write("Please enter 2nd number: ");
            b = Convert.ToInt32(Console.ReadLine());

            if (c == '+')
            {
                Console.WriteLine(a + b);
            }
            else if (c == '-')
            {
                Console.WriteLine(a - b);
            }
            else if (c == 'x')
            {
                Console.WriteLine(a * b);
            }
            else if (c == '/')
            {
                Console.WriteLine(a / b);
            }
            else
            {
                Console.WriteLine("Invalid input");
            }
        }
    }
}
