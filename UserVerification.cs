using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Oopsconcept
{
    public class InvalidPhoneNumberException : Exception
    {
        public InvalidPhoneNumberException(string msg) : base(msg) { }

    }
    public class user
    {
        public string Name, PhoneNumber;

        public user(string Name, string PhoneNumber)
        {
            Name = Name;
            PhoneNumber = PhoneNumber;

        }


    }
    public class userver
    {
        public user ValidatePhoneNumber(string Name, string PhoneNumber)
        {
            {
                if (PhoneNumber != null && PhoneNumber.Length == 10)
                    return new user(Name, PhoneNumber);

                else
                {
                    throw new InvalidPhoneNumberException("Invalid phone number");
                }

            }

        }

    }

    public class UserVerification
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("enter name");
            string name = Console.ReadLine();
            Console.WriteLine("enter password");
            string PhoneNumber = Console.ReadLine();
            try
            {
                userver v = new userver();
                v.ValidatePhoneNumber(name, PhoneNumber);
                Console.WriteLine("verified successfully");
            }
            catch (InvalidPhoneNumberException e)
            {
                Console.WriteLine(e.Message);
            }
        }
    }
}
       
        

       