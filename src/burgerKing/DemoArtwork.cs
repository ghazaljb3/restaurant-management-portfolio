using System.Drawing;
using System.Drawing.Drawing2D;

namespace burgerKing
{
    // Original code-drawn placeholders replace images with undocumented provenance.
    internal static class DemoArtwork
    {
        public static Bitmap Product(string name)
        {
            var bitmap = new Bitmap(250, 218);
            using (var canvas = Graphics.FromImage(bitmap))
            using (var bun = new SolidBrush(Color.FromArgb(222, 162, 72)))
            using (var filling = new SolidBrush(Color.FromArgb(91, 54, 36)))
            using (var leaf = new Pen(Color.FromArgb(100, 146, 80), 9))
            using (var font = new Font("Segoe UI", 10))
            {
                canvas.Clear(Color.White);
                canvas.SmoothingMode = SmoothingMode.AntiAlias;
                canvas.FillPie(bun, 40, 25, 170, 130, 180, 180);
                canvas.DrawLine(leaf, 42, 106, 208, 106);
                canvas.FillRectangle(filling, 40, 116, 170, 25);
                canvas.FillRectangle(bun, 40, 150, 170, 22);
                canvas.DrawString("Demo menu illustration", font, Brushes.DimGray, 45, 190);
            }
            return bitmap;
        }

        public static Bitmap Badge()
        {
            var bitmap = new Bitmap(170, 170);
            using (var canvas = Graphics.FromImage(bitmap))
            using (var brush = new SolidBrush(Color.FromArgb(174, 0, 48)))
            using (var font = new Font("Segoe UI", 19, FontStyle.Bold))
            using (var caption = new Font("Segoe UI", 11))
            {
                canvas.Clear(Color.White);
                canvas.SmoothingMode = SmoothingMode.AntiAlias;
                canvas.FillEllipse(brush, 5, 5, 160, 160);
                canvas.DrawString("Restaurant", font, Brushes.White, 14, 56);
                canvas.DrawString("2022 capstone", caption, Brushes.White, 30, 100);
            }
            return bitmap;
        }
    }
}
