using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace FizzBuzzDetector
{
    internal class FizzBuzzDetector
    {
        public string output { get; set; }
        public int count { get; set; }

        public FizzBuzzDetector getOverlappings(string str)
        {
            string[] words = Regex.Split(str, @"(\s+|,|[^a-zA-Z0-9'\s,])");

            int fizzBuzzCount = 0;
            int fizzCount = 0;
            int buzzCount = 0;
            int wordCounter = 0;

            for (int i = 0; i < words.Length; i++)
            {
                string word = words[i];

                if (string.IsNullOrWhiteSpace(word) || word == "," || word.Contains("\n") || word.Contains("\r"))
                {
                    continue;
                }

                wordCounter++;

                if (wordCounter % 15 == 0)
                {
                    words[i] = "FizzBuzz";
                    fizzBuzzCount++;
                }
                else if (wordCounter % 3 == 0)
                {
                    words[i] = "Fizz";
                    fizzCount++;
                }
                else if (wordCounter % 5 == 0)
                {
                    words[i] = "Buzz";
                    buzzCount++;
                }
            }

            this.output = string.Join("", words);
            this.count = fizzBuzzCount + fizzCount + buzzCount;

            return this;
        }
    }
}