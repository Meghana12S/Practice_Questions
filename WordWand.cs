using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Oopsconcept
{
    public class WordWand
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Enter the sentence");
            string sentence = Console.ReadLine();
            foreach(char ch in sentence)
            {
                if(!char.IsLetter(ch) && ch != ' ')
                {
                    Console.WriteLine("Invalid Sentence");
                }
                return;
            }


        }
    }
}
