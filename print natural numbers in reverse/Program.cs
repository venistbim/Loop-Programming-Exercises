using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace print_natural_numbers_in_reverse
{
    internal class Program
    {
        static void Main(string[] args)
        {



            int i = 10;

            while (i >= 1)
            {
                Console.Write( i +",");
                i--;
            }

            Console.ReadKey();  
        }
    }
}
