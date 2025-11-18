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

            // End of CV assignmnet

            // Start of PL assignment
            if (transType == "Sell")
            {
                Console.WriteLine("Please provide sell price");
                var priceTrade = new PvCalculator();
                int priceTrade2 = priceTrade.CalculationPV();
                var PL = ((priceTrade2 - trade_price) * nominal);
                var wynik = PL > 0 ? $"Your Profit = {PL}" : $"Your loss = {PL}";
                Console.WriteLine(wynik);
            }
            else
            {
                Console.WriteLine("I can't calculate PV for buy trade");
            }

            // End of PL assignment
            Console.ReadKey();



        }
    }
}
