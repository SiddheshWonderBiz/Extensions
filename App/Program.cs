using System;
using Extensions;

namespace App
{
    class Program
    {
        public static void Main(string[] args) {
            Console.WriteLine("Enter your Age");
            int age = Convert.ToInt32(Console.ReadLine());
            if(age.isEligible()){
                Console.WriteLine("You can drive");
            }
            else
            {
                Console.WriteLine("You can't drive ");
            }

        }
    }
}