using System;
using System;
using RomanNumerals;



namespace RomanNumerals
{
    public class RomanNumerals
    {
        // Part 1: Int to Roman String
        public static string ToRoman(int number)
        {
            string result = "";

            // We use two simple parallel arrays. 
            // We include the "weird" subtraction ones like IV and CM so we don't have to write complex logic.
            int[] values = { 1000, 900, 500, 400, 100, 90, 50, 40, 10, 9, 5, 4, 1 };
            string[] numerals = { "M", "CM", "D", "CD", "C", "XC", "L", "XL", "X", "IX", "V", "IV", "I" };

            // Loop through our values from largest to smallest
            for (int i = 0; i < values.Length; i++)
            {
                // While the number is bigger than or equal to the current value, 
                // add the roman letter to our string and subtract the value from the number.
                while (number >= values[i])
                {
                    result += numerals[i];
                    number -= values[i];
                }
            }

            return result;
        }

        // Part 2: Roman String to Int
        public static int ToNumber(string roman)
        {
            int result = 0;

            // Loop through the string character by character
            for (int i = 0; i < roman.Length; i++)
            {
                int currentValue = GetValueOfNumeral(roman[i]);

                // Check if we are at the end of the string
                if (i + 1 < roman.Length)
                {
                    int nextValue = GetValueOfNumeral(roman[i + 1]);

                    // If the current letter is smaller than the next letter (like 'I' before 'V'),
                    // we subtract it. Otherwise, we add it.
                    if (currentValue < nextValue)
                    {
                        result -= currentValue;
                    }
                    else
                    {
                        result += currentValue;
                    }
                }
                else
                {
                    // If it's the very last letter, we just add it
                    result += currentValue;
                }
            }

            return result;
        }

        // A simple helper method to look up what a single letter is worth
        private static int GetValueOfNumeral(char numeral)
        {
            switch (numeral)
            {
                case 'I': return 1;
                case 'V': return 5;
                case 'X': return 10;
                case 'L': return 50;
                case 'C': return 100;
                case 'D': return 500;
                case 'M': return 1000;
                default: return 0;
            }
        }
    }
}