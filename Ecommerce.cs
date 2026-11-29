using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Oopsconcept
{
    class InsufficientWalletBalanceException : Exception
    {
        public bool message;

        public InsufficientWalletBalanceException(string message) : base(message) { }
    }
    public class ECommerceShop
    {
        public string name;
        public double balance, amount;
        public static ECommerceShop MakePayment(string name, double balance, double amount)
        {
            if (balance < amount)
            
                throw new InsufficientWalletBalanceException(" Insufficient balance in your digital wallet.");
            return new ECommerceShop();




        }
    }
    public class Ecommerce
    {
        public static void Main(string[] args)
        {
            string name = Console.ReadLine();
            double balance = double.Parse(Console.ReadLine());
            double amount = double.Parse(Console.ReadLine());
            try
            {
                ECommerceShop.MakePayment(name, balance, amount);
                Console.WriteLine("Payment successful.");

            }
            catch (InsufficientWalletBalanceException e)
            {
                Console.WriteLine(e.message);
            }
        }
    }
}
