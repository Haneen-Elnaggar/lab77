using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab_77
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int grade;

            Console.Write("enter your garde from 0 to 100 : ");
            grade = int.Parse(Console.ReadLine());

            if (grade >= 50 && grade <= 100)
            {
                Console.WriteLine("congratulation! , you passed ");
            }
            else if (grade >= 0 && grade < 50)
            {
                Console.WriteLine("you failed");
            }
            else
            {
                Console.WriteLine("invalid input");
            }
        }
    }
}
