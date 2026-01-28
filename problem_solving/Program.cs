using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace problem_solving
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, Please Enter your Age :");
            double age = int.Parse(Console.ReadLine());
            if (18 <= age && age <= 45)
            {
                    Console.WriteLine("valid age !");
            }
            else
            {
                while (true)
                {
                    Console.WriteLine("invalid age !");
                    Console.WriteLine("enter a valid age : ");
                    age = int.Parse(Console.ReadLine());
                    if (18 <= age && age <= 45)
                    {
                        return;
                    }

                }
                
            }

            Console.ReadKey ();
        }
    }
}
