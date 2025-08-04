using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace find_sum_of_natural_numbers
{
    internal class Program
    {
        static void Main(string[] args)
        {
           ///while loop


            Console.Write("enter a N value :");
            int N = Convert.ToInt32(Console.ReadLine());

            Console.Write("enter a sum value :");
            int sum=Convert.ToInt32(Console.ReadLine());

            int i = 1;
            int b = 10;


            while (i <= b)
            {
                sum += N;
                i = i + 1;

            }
            Console.WriteLine("total sum of value is :"+sum);

            Console.ReadKey();



            ///for loop

            //for (int i = 1; i <= 10; sum += N) ;
            //{


            //    Console.WriteLine(sum);
            //}



            //Console.ReadKey();  











        }
    }
}
