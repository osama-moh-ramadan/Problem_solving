using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Problem_26
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // problem 26: Write a C# program to print numbers from 1 to n.
            //Console.WriteLine("enter the number : ");
            //int num = int.Parse(Console.ReadLine());
            //for (int i = 1; i <= num; i++)
            //{
            //    Console.WriteLine(i);
            //}


            // problem 27: Write a C# program to print even numbers from n to 1. 
            //Console.WriteLine("enter the number : ");
            //int number = int.Parse(Console.ReadLine());
            //while (number >= 1)
            //{
            //        Console.WriteLine(number);
            //    number--;
            //    if (number == 0)
            //    {
            //        break;
            //    }
            //}

            // problem 28 => PROGRAM to sum odd numbers from 1 to n .
            Console.WriteLine("enter the number : ");
            int n = int.Parse(Console.ReadLine());
            int sum = 0;
            for (int  i = 0;  i <= n;  i++)
            {
                if (i % 2 == 0)
                {
                    sum += i;
                }
            }

            Console.WriteLine(sum);
            Console.ReadKey();


        }
    }
}
