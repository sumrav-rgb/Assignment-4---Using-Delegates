using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_4___Using_Delegates
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // I created a string array called words which contains
            // a list of words with varying lengths
            string[] words = { "sky", "forest", "wood", "cloud", "falcon", "owl",
                           "ocean", "water", "bow", "tiny", "arc" };

            // I defined a Func delegate called HasThreeCharacters
            // It takes a string as input and returns a bool (true or false)
            // The lambda expression checks if the length of the string is equal to 3
            // If the word has 3 characters it returns true, otherwise false
            Func<string, bool> HasThreeCharacters = str => str.Length == 3;

            // I created a variable called threeLetterWords with the type IEnumerable<string>
            // I used the Where() LINQ method to filter the words array
            // I passed the HasThreeCharacters Func delegate into the Where() method
            // This will return only the words that have exactly 3 characters
            IEnumerable<string> threeLetterWords = words.Where(HasThreeCharacters);

            // I created a foreach loop to go through each word
            // in the threeLetterWords list and print it to the console
            foreach (string word in threeLetterWords)
            {
                // This will print each three letter word on a new line
                Console.WriteLine(word);
            }
        }
    }
}