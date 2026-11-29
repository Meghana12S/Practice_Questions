using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualBasic;

namespace Oopsconcept
{
    class PasswordMismatchException : Exception
    {
        public PasswordMismatchException(string message) : base(message) { }
    }
    public class User
    {
        public string Name;
        public string Password;
        public string ConfirmationPassword;
        public static User ValidatePassword(string name, string password, string confirmationPassword)
        {
            if (password != confirmationPassword)
                throw new PasswordMismatchException("Password entered does not match");
            return new User();

        }
    }

    public class UserAuthentication
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("enter name");
            string name = Console.ReadLine();
            Console.WriteLine("enter password ");
            string password = Console.ReadLine();
            Console.WriteLine("confirm password");
            string confirmationPassword = Console.ReadLine();
            try
            {
                User.ValidatePassword(name, password, confirmationPassword);
                Console.WriteLine("Registered successfully");
            }
            catch (PasswordMismatchException e)
            {
                Console.WriteLine(e.Message);

            }
        }
    }
}

