using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // those are many codes of problem solving 
            // the first is to ask about age and driving license
            Console.WriteLine("Please enter your age:");
            int age = int.Parse(Console.ReadLine());
            Console.WriteLine("Do you have Drivig License ? \n1: YES \n2:NO ");
            int drivingLicense = int.Parse(Console.ReadLine());
            if (age >= 21 && drivingLicense == 1)
            {
                Console.WriteLine("Hired");
            }
            else
            {
                Console.WriteLine("Rejected");
            }
            // this time we will add a new condition to check if he have a Recommendation 
            // if he have we will accept him directly
            // otherwise we will check the age and driving license and then decide
            Console.WriteLine("this is the second part of the code");
            Console.WriteLine("Please enter your Age : ");
            int age2 = int.Parse(Console.ReadLine());
            Console.WriteLine("Do you have Driving License ? \n1: YES \n2:NO ");
            int drivingLicense2 = int.Parse(Console.ReadLine());
            Console.WriteLine("Do you have a Recommendation ? \n1: YES \n2:NO ");
            int recommendation = int.Parse(Console.ReadLine());
            if (recommendation == 1)
            {
                Console.WriteLine("Hired");
            }
            else if (recommendation == 2)
            {
                if (age2 >= 21 && drivingLicense2 == 1)
                {
                    Console.WriteLine("Hired");
                }
                else
                {
                    Console.WriteLine("Rejected");
                }
            }
            else
            {
                Console.WriteLine("Please try again leter and check the conditions well");
            }
               
        }
    }
}
