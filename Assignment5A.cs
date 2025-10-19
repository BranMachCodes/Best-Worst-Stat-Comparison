using Microsoft.VisualBasic;
using System;

namespace Assignment5A
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the number of years: ");
            int numyears = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter the starting year: ");
            int startingyear = Convert.ToInt32(Console.ReadLine());
            int[] careerstats = new int[ numyears];
            int year = 0;
            for (int i = 0; i < careerstats.Length; i++)
                
            {
                 year = i + startingyear;
                Console.WriteLine("Enter the stat for year " + ( year) + ":");
                int stat = Convert.ToInt32(Console.ReadLine());
                careerstats[i] = stat;
                for (int j = 0; j < i; j++)
                {
                   


                    if (careerstats[j] > careerstats[j+1])
                    {
                        int temp = careerstats[j];
                        careerstats[j] = careerstats[j + 1];
                        careerstats[j + 1] = temp;
                    }
                }
            
            
            }
            
            Console.WriteLine("Worst stat was " + careerstats[0] );
            Console.WriteLine("Best stat was " + careerstats[careerstats.Length - 1]);
        }
    }
}
