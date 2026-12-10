using System.Drawing;
using System.Drawing.Imaging;

namespace Ean13Barcode
{
    // Draws the encoded modules as black rectangles on a white PNG image.
    static class BarcodeRenderer
    {
        public static void SavePng(string pattern, int moduleWidth, int barHeight, string filePath)
        {
            int quietZoneModules = 11;
            int barcodeWidth = pattern.Length * moduleWidth;
            int imageWidth = barcodeWidth + (quietZoneModules * 2 * moduleWidth);
            int topMargin = 10;
            int bottomMargin = 10;
            int imageHeight = topMargin + barHeight + bottomMargin;
            int startX = quietZoneModules * moduleWidth;

            using (Bitmap image = new Bitmap(imageWidth, imageHeight))
            using (Graphics graphics = Graphics.FromImage(image))
            {
                graphics.Clear(Color.White);

                // Each '1' is drawn as a black bar. Each '0' remains white.
                for (int i = 0; i < pattern.Length; i++)
                {
                    if (pattern[i] == '1')
                    {
                        int x = startX + (i * moduleWidth);
                        graphics.FillRectangle(Brushes.Black, x, topMargin, moduleWidth, barHeight);
                    }
                }

                image.Save(filePath, ImageFormat.Png);
            }
        }
    }
}
