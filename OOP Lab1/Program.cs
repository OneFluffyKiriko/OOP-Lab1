using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OOP_Lab1;
namespace OOP_Lab1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int menuControl = 1;
            while (menuControl != 0)
            {
                Console.WriteLine("Select task for Lab1: ");
                Console.WriteLine("0 - Exit");
                Console.WriteLine("1 - Task 1");
                Console.WriteLine("2 - Task 2");
                Console.WriteLine("3 - Task 3");
                string menuInput = Console.ReadLine();
                menuControl = int.Parse(menuInput);
                switch (menuControl)
                {
                    case 0: Console.WriteLine("Exiting"); break;
                    case 1: Task1.square(args); break;
                    case 2: Task2.AskAge(args); break;
                    case 3: Task3.doMath(args); break;
                    default: Console.WriteLine("You chose wrong!!!"); break;
                }
            }

        }
    }
}
