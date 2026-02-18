using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Lab1
{
    public class Task3
    {
        public static void doMath(string[] args)
        {
            double r;
            Console.WriteLine("Enter radius");
            r = double.Parse(Console.ReadLine());
            double circ = 2*Math.PI*r;
            double area = Math.PI * r * r;
            double volume = 4/3*Math.PI*r*r*r;
            Console.WriteLine($"- Circumference:{circ}\n- Area:{area}\n- Volume:{volume}");
        }
    }
}

