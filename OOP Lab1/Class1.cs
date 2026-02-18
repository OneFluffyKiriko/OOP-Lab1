using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Lab1
{
    public class Task1
    {
        public static void square(string[] args)
        {
            int a = 0;
            Console.WriteLine("Input size of square");
            a = int.Parse(Console.ReadLine());
            int side = a*4;
            int area = a*a;
            Console.WriteLine($"Sum of all sides:{side}\nArea of square:{area}");
            Console.WriteLine("------------------------------------------------");
        }

    }
}

