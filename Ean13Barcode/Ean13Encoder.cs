using System;

namespace Ean13Barcode
{
    // Converts a 13-digit EAN-13 number into its 95 black-and-white modules.
    static class Ean13Encoder
    {
        private static readonly string[] LeftPatterns =
        {
            "0001101", "0011001", "0010011", "0111101", "0100011",
            "0110001", "0101111", "0111011", "0110111", "0001011"
        };

        private static readonly string[] LeftGPatterns =
        {
            "0100111", "0110011", "0011011", "0100001", "0011101",
            "0111001", "0000101", "0010001", "0001001", "0010111"
        };

        private static readonly string[] RightPatterns =
        {
            "1110010", "1100110", "1101100", "1000010", "1011100",
            "1001110", "1010000", "1000100", "1001000", "1110100"
        };

        // The first digit selects the L/G pattern used for the six left digits.
        private static readonly string[] FirstDigitPatterns =
        {
            "LLLLLL", "LLGLGG", "LLGGLG", "LLGGGL", "LGLLGG",
            "LGGLLG", "LGGGLL", "LGLGLG", "LGLGGL", "LGGLGL"
        };

        public static bool IsValidInput(string digits)
        {
            if (digits == null || digits.Length != 12)
            {
                return false;
            }

            for (int i = 0; i < digits.Length; i++)
            {
                if (digits[i] < '0' || digits[i] > '9')
                {
                    return false;
                }
            }

            return true;
        }

        public static int CalculateCheckDigit(string firstTwelveDigits)
        {
            int sum = 0;

            // For a 12-digit input, positions from the left use weights 1, 3, 1, 3...
            for (int i = 0; i < firstTwelveDigits.Length; i++)
            {
                int digit = int.Parse(firstTwelveDigits[i].ToString());

                if (i % 2 == 0)
                {
                    sum = sum + digit;
                }
                else
                {
                    sum = sum + digit * 3;
                }
            }

            int remainder = sum % 10;
            return (10 - remainder) % 10;
        }

        public static string CreatePattern(string fullNumber)
        {
            string pattern = "101";
            int firstDigit = int.Parse(fullNumber[0].ToString());
            string leftDigitPattern = FirstDigitPatterns[firstDigit];

            // The first number is represented by the pattern choice, not by a separate digit pattern.
            for (int i = 1; i <= 6; i++)
            {
                int digit = int.Parse(fullNumber[i].ToString());

                if (leftDigitPattern[i - 1] == 'L')
                {
                    pattern = pattern + LeftPatterns[digit];
                }
                else
                {
                    pattern = pattern + LeftGPatterns[digit];
                }
            }

            pattern = pattern + "01010";

            for (int i = 7; i <= 12; i++)
            {
                int digit = int.Parse(fullNumber[i].ToString());
                pattern = pattern + RightPatterns[digit];
            }

            pattern = pattern + "101";
            return pattern;
        }
    }
}
