using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Lab1
{
    internal class Task2
    {
        public static void AskAge (string[] args)
        {   
            int age;
            string name;
            Console.WriteLine("Hello! What is your name?");
            name = Console.ReadLine();
            Console.WriteLine($"Nice to meet you {name}! How old are you?");
            age = int.Parse(Console.ReadLine());
            Console.WriteLine($"Your name is {name}, and you are {age} years old!");
            Console.WriteLine("---------------------------------------------------");
        }
    }
}