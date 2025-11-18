using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrentValue
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Start of CV assignment
            Console.WriteLine("Please input nominal");
            int nominal = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Please input trade price");
            double trade_price = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Please input transaction type");

            var transType = Console.ReadLine();

            var transTypeObject = new TransTypeClass();
            try
            {
                var typeParsed = (int)transTypeObject.parseType(transType);
                var CV = typeParsed * nominal * trade_price;
                Console.WriteLine($"Your Current Value = {CV}");
            }
            catch
            {
                Console.WriteLine("This is not the correct transaction type");
            }

            Console.ReadKey();

            // End of CV assignmnet
            
            // Start of PL assignment


        }
    }
}
