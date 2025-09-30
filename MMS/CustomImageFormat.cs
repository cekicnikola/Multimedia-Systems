using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1
{
    public static class CustomImageFormat
    {
        private static byte GetSafe(byte[,] arr, int y, int x)
        {
            int h = arr.GetLength(0);
            int w = arr.GetLength(1);
            if (y >= 0 && y < h && x >= 0 && x < w)
                return arr[y, x];
            return 0;
        }
       
        static void RgbToYuv(Color c, out byte y, out byte u, out byte v)
        {
            double r = c.R, g = c.G, b = c.B;
            y = (byte)MathHelpers.Clamp((0.299 * r + 0.587 * g + 0.114 * b), 0, 255);
            u = (byte)MathHelpers.Clamp((-0.169 * r - 0.331 * g + 0.5 * b + 128), 0, 255);
            v = (byte)MathHelpers.Clamp((0.5 * r - 0.419 * g - 0.081 * b + 128), 0, 255);
        }

        static Color YuvToRgb(byte y, byte u, byte v)
        {
            double Y = y;
            double U = u - 128;
            double V = v - 128;

            int r = MathHelpers.Clamp((int)(Y + 1.402 * V), 0, 255);
            int g = MathHelpers.Clamp((int)(Y - 0.344136 * U - 0.714136 * V), 0, 255);
            int b = MathHelpers.Clamp((int)(Y + 1.772 * U), 0, 255);

            return Color.FromArgb(r, g, b);
        }

        public static void Save(string path, Bitmap bmp)
        {
            int w = bmp.Width;
            int h = bmp.Height;

            byte[,] Y = new byte[h, w];
            byte[,] U = new byte[h, w];
            byte[,] V = new byte[h, w];

            BitmapData bmpData = bmp.LockBits(new Rectangle(0, 0, w, h),
                                              ImageLockMode.ReadOnly,
                                              PixelFormat.Format24bppRgb);

            int stride = bmpData.Stride;
            byte[] rgbValues = new byte[stride * h];
            Marshal.Copy(bmpData.Scan0, rgbValues, 0, rgbValues.Length);
            bmp.UnlockBits(bmpData);

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    int pos = y * stride + x * 3;
                    byte b = rgbValues[pos];
                    byte g = rgbValues[pos + 1];
                    byte r = rgbValues[pos + 2];

                    RgbToYuv(Color.FromArgb(r, g, b), out byte yy, out byte uu, out byte vv);
                    Y[y, x] = yy;
                    U[y, x] = uu;
                    V[y, x] = vv;
                }
            }

            using (BinaryWriter bw = new BinaryWriter(File.Open(path, FileMode.Create)))
            {
                bw.Write(w);
                bw.Write(h);

                // Upis Y kanala ceo
                for (int y = 0; y < h; y++)
                    for (int x = 0; x < w; x++)
                        bw.Write(Y[y, x]);

                // Downsampling U i V po 4x4 blokovima, cuvamo samo gornji levi i donji desni 2x2
                for (int by = 0; by < h; by += 4)
                {
                    for (int bx = 0; bx < w; bx += 4)
                    {
                        // gornji levi 2x2
                        for (int dy = 0; dy < 2; dy++)
                            for (int dx = 0; dx < 2; dx++)
                                if (by + dy < h && bx + dx < w)
                                {
                                    bw.Write(U[by + dy, bx + dx]);
                                }

                        for (int dy = 0; dy < 2; dy++)
                            for (int dx = 0; dx < 2; dx++)
                                if (by + 2 + dy < h && bx + 2 + dx < w)
                                {
                                    bw.Write(U[by + 2 + dy, bx + 2 + dx]);
                                }

                        // isti princip za V
                        for (int dy = 0; dy < 2; dy++)
                            for (int dx = 0; dx < 2; dx++)
                                if (by + dy < h && bx + dx < w)
                                    bw.Write(V[by + dy, bx + dx]);

                        for (int dy = 0; dy < 2; dy++)
                            for (int dx = 0; dx < 2; dx++)
                                if (by + 2 + dy < h && bx + 2 + dx < w)
                                    bw.Write(V[by + 2 + dy, bx + 2 + dx]);
                    }
                }
            }
        }

        public static Bitmap Load(string path)
        {
            using (BinaryReader br = new BinaryReader(File.Open(path, FileMode.Open)))
            {
                int w = br.ReadInt32();
                int h = br.ReadInt32();

                byte[,] Y = new byte[h, w];
                byte[,] U = new byte[h, w];
                byte[,] V = new byte[h, w];

                for (int y = 0; y < h; y++)
                    for (int x = 0; x < w; x++)
                        Y[y, x] = br.ReadByte();

                // rekonstrukcija U i V
                for (int by = 0; by < h; by += 4)
                {
                    for (int bx = 0; bx < w; bx += 4)
                    {
                        byte[,] uBlock = new byte[4, 4];
                        byte[,] vBlock = new byte[4, 4];

                        // ucitavanje gornjeg levog 2x2
                        for (int dy = 0; dy < 2; dy++)
                            for (int dx = 0; dx < 2; dx++)
                                if (by + dy < h && bx + dx < w)
                                    uBlock[dy, dx] = br.ReadByte();

                        for (int dy = 0; dy < 2; dy++)
                            for (int dx = 0; dx < 2; dx++)
                                if (by + 2 + dy < h && bx + 2 + dx < w)
                                    uBlock[2 + dy, 2 + dx] = br.ReadByte();

                        for (int dy = 0; dy < 2; dy++)
                            for (int dx = 0; dx < 2; dx++)
                                if (by + dy < h && bx + dx < w)
                                    vBlock[dy, dx] = br.ReadByte();

                        for (int dy = 0; dy < 2; dy++)
                            for (int dx = 0; dx < 2; dx++)
                                if (by + 2 + dy < h && bx + 2 + dx < w)
                                    vBlock[2 + dy, 2 + dx] = br.ReadByte();

                        // bilinearna interpolacija praznih kvadrata
                        for (int dy = 0; dy < 4; dy++)
                        {
                            for (int dx = 0; dx < 4; dx++)
                            {
                                // prazni pikseli su oni gde dy/dx nisu 0-1 ili 2-3 (koji su ucitani)
                                if (!((dy < 2 && dx < 2) || (dy >= 2 && dx >= 2)))
                                {
                                    // Interpolacija po proseku suseda
                                    byte uVal = (byte)((GetSafe(uBlock, 0, 0) + GetSafe(uBlock, 2, 2)) / 2);
                                    byte vVal = (byte)((GetSafe(vBlock, 0, 0) + GetSafe(vBlock, 2, 2)) / 2);
                                    uBlock[dy, dx] = uVal;
                                    vBlock[dy, dx] = vVal;
                                }
                            }
                        }

                        // Upis u globalne matrice
                        for (int dy = 0; dy < 4; dy++)
                            for (int dx = 0; dx < 4; dx++)
                                if (by + dy < h && bx + dx < w)
                                {
                                    U[by + dy, bx + dx] = uBlock[dy, dx];
                                    V[by + dy, bx + dx] = vBlock[dy, dx];
                                }
                    }
                }

                Bitmap bmp = new Bitmap(w, h, PixelFormat.Format24bppRgb);
                BitmapData bmpData = bmp.LockBits(new Rectangle(0, 0, w, h),
                                                  ImageLockMode.WriteOnly,
                                                  PixelFormat.Format24bppRgb);

                int stride = bmpData.Stride;
                byte[] rgbValues = new byte[stride * h];

                for (int y = 0; y < h; y++)
                    for (int x = 0; x < w; x++)
                    {
                        Color c = YuvToRgb(Y[y, x], U[y, x], V[y, x]);
                        int pos = y * stride + x * 3;
                        rgbValues[pos] = c.B;
                        rgbValues[pos + 1] = c.G;
                        rgbValues[pos + 2] = c.R;
                    }

                Marshal.Copy(rgbValues, 0, bmpData.Scan0, rgbValues.Length);
                bmp.UnlockBits(bmpData);
                return bmp;
            }
        }
    }
    public static class MathHelpers
    {
        public static int Clamp(int value, int min, int max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }

        public static double Clamp(double value, double min, double max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }

        public static float Clamp(float value, float min, float max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }
    }


}
