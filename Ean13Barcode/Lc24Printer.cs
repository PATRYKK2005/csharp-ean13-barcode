using System.Collections.Generic;
using System.Diagnostics;
using System.IO;

namespace Ean13Barcode
{
    static class Lc24Printer
    {
        public static void Print(string pattern)
        {
            int dotsPerModule = 3;
            int quietZoneModules = 11;
            int stripes = 6;

            int modules = quietZoneModules + pattern.Length + quietZoneModules;
            int columns = modules * dotsPerModule;

            List<byte> data = new List<byte>();

            // ESC @ - reset printer
            data.Add(27);
            data.Add(64);

            // ESC 3 24 - line spacing 24/180 inch
            data.Add(27);
            data.Add(51);
            data.Add(24);

            for (int stripe = 0; stripe < stripes; stripe++)
            {
                // ESC * 39 n1 n2 - 24-bit graphics, 180 dpi, n1 + n2 * 256 columns
                data.Add(27);
                data.Add(42);
                data.Add(39);
                data.Add((byte)(columns % 256));
                data.Add((byte)(columns / 256));

                for (int i = 0; i < modules; i++)
                {
                    byte value = 0;

                    if (i >= quietZoneModules && i < quietZoneModules + pattern.Length)
                    {
                        if (pattern[i - quietZoneModules] == '1')
                        {
                            value = 255;
                        }
                    }

                    for (int d = 0; d < dotsPerModule * 3; d++)
                    {
                        data.Add(value);
                    }
                }

                // CR LF - next line
                data.Add(13);
                data.Add(10);
            }

            // ESC 2 - default line spacing
            data.Add(27);
            data.Add(50);

            // LF x3 - feed paper
            data.Add(10);
            data.Add(10);
            data.Add(10);

            File.WriteAllBytes("lc24.prn", data.ToArray());
            Process process = Process.Start("cmd.exe", "/c copy /b lc24.prn LPT3");
            process.WaitForExit();
        }
    }
}