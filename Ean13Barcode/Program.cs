using System;
using System.IO;

namespace Ean13Barcode
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("EAN-13 barcode image generator");
            Console.Write("Enter the first 12 digits: ");

            string firstTwelveDigits = Console.ReadLine();

            if (!Ean13Encoder.IsValidInput(firstTwelveDigits))
            {
                Console.WriteLine("Input must contain exactly 12 digits.");
                WaitForKey();
                return;
            }

            int checkDigit = Ean13Encoder.CalculateCheckDigit(firstTwelveDigits);
            string fullNumber = firstTwelveDigits + checkDigit.ToString();
            string pattern = Ean13Encoder.CreatePattern(fullNumber);

            Console.WriteLine("Complete EAN-13 number: " + fullNumber);
            Console.WriteLine();

            int moduleWidth = ReadNumber("Module width in pixels (1-10, default 3): ", 3, 1, 10);
            int barHeight = ReadNumber("Bar height in pixels (30-600, default 120): ", 120, 30, 600);

            string outputPath = Path.Combine(Environment.CurrentDirectory, "ean13.png");

            BarcodeRenderer.SavePng(pattern, moduleWidth, barHeight, outputPath);

            Console.WriteLine();
            Console.WriteLine("Image saved to: " + Path.GetFullPath(outputPath));
            Console.WriteLine("The file is named ean13.png. A new run will replace it.");
            Console.Write("Print on LC24-200 (LPT3)? (y/n): ");
            if (Console.ReadLine() == "y")
            {
                Lc24Printer.Print(pattern);
                Console.WriteLine("Data sent to LPT3.");
            }
            WaitForKey();
        }

        private static int ReadNumber(string prompt, int defaultValue, int minimum, int maximum)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (input == "")
                {
                    return defaultValue;
                }

                int value;
                if (int.TryParse(input, out value) && value >= minimum && value <= maximum)
                {
                    return value;
                }

                Console.WriteLine("Enter a whole number from " + minimum + " to " + maximum + ".");
            }
        }

        private static void WaitForKey()
        {
            Console.WriteLine("Press any key to close.");
            Console.ReadKey();
        }
    }
}
