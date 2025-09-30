using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1
{
    public static class Filters
    {
        #region Sharpen Filter
        public static void Sharpen(Bitmap bmp)
        {
           
            int width = bmp.Width;
            int height = bmp.Height;
            int[,] kernel = new int[3, 3] {
            {  0, -1,  0 },
            { -1,  5, -1 },
            {  0, -1,  0 }
        };

            ApplyConvolution(bmp, kernel, 1, 0);
        }
        #endregion
        #region Pixelate Filter
        public static void Pixelate(Bitmap bmp, int blockSize=10)
        {
            if (blockSize <= 0)
                throw new ArgumentException("Block size must be positive");
            if (blockSize > Math.Min(bmp.Width, bmp.Height))
                blockSize = Math.Min(bmp.Width, bmp.Height);

            int width = bmp.Width;
            int height = bmp.Height;
            Rectangle rect = new Rectangle(0, 0, width, height);
            BitmapData bmpData = bmp.LockBits(rect, ImageLockMode.ReadWrite, PixelFormat.Format24bppRgb);
            int stride = bmpData.Stride;
            int bytes = Math.Abs(stride) * height;
            byte[] rgbValues = new byte[bytes];
            Marshal.Copy(bmpData.Scan0, rgbValues, 0, bytes);

            for (int y = 0; y < height; y += blockSize)
            {
                for (int x = 0; x < width; x += blockSize)
                {
                    //Calculate average block color
                    int totalR = 0, totalG = 0, totalB = 0;
                    int pixelCount = 0;

                    // First iteration: calculate average
                    for (int dy = 0; dy < blockSize; dy++)
                    {
                        int ny = y + dy;
                        if (ny >= height) break;
                        for (int dx = 0; dx < blockSize; dx++)
                        {
                            int nx = x + dx;
                            if (nx >= width) break;
                            int idx = ny * stride + nx * 3;
                            totalB += rgbValues[idx];
                            totalG += rgbValues[idx + 1];
                            totalR += rgbValues[idx + 2];
                            pixelCount++;
                        }
                    }

                    // average values
                    byte avgB = (byte)(totalB / pixelCount);
                    byte avgG = (byte)(totalG / pixelCount);
                    byte avgR = (byte)(totalR / pixelCount);

                    // second iteratin: use average color
                    for (int dy = 0; dy < blockSize; dy++)
                    {
                        int ny = y + dy;
                        if (ny >= height) break;
                        for (int dx = 0; dx < blockSize; dx++)
                        {
                            int nx = x + dx;
                            if (nx >= width) break;
                            int idx = ny * stride + nx * 3;
                            rgbValues[idx] = avgB;
                            rgbValues[idx + 1] = avgG;
                            rgbValues[idx + 2] = avgR;
                        }
                    }
                }
            }

            Marshal.Copy(rgbValues, 0, bmpData.Scan0, bytes);
            bmp.UnlockBits(bmpData);


        }
        #endregion
        #region Contrast Filter
        public static void Contrast(Bitmap bmp, double contrastLevel)
        {
            contrastLevel = Math.Max(-1.0, Math.Min(1.0, contrastLevel));

            int width = bmp.Width;
            int height = bmp.Height;

            Rectangle rect = new Rectangle(0, 0, width, height);
            BitmapData bmpData = bmp.LockBits(rect, ImageLockMode.ReadWrite, PixelFormat.Format24bppRgb);
            int stride = bmpData.Stride;
            int bytes = Math.Abs(stride) * height;
            byte[] rgbValues = new byte[bytes];
            Marshal.Copy(bmpData.Scan0, rgbValues, 0, bytes);

            // Normalizujemo contrastLevel u literaturni raspon -255 .. +255
            double contrast = contrastLevel * 255;

            // Faktor kontrasta (standardna formula iz literature)
            double factor = (259 * (contrast + 255)) / (255 * (259 - contrast));

            for (int i = 0; i < rgbValues.Length; i++)
            {
                int val = (int)(factor * (rgbValues[i] - 128) + 128);
                rgbValues[i] = (byte)Math.Min(255, Math.Max(0, val));
            }

            Marshal.Copy(rgbValues, 0, bmpData.Scan0, bytes);
            bmp.UnlockBits(bmpData);
        }
        #endregion
        #region Kuwahara Filter
        public static void Kuwahara(Bitmap bmp, int windowSize = 5)
        {
            int width = bmp.Width;
            int height = bmp.Height;

            Bitmap copy = (Bitmap)bmp.Clone();

            Rectangle rect = new Rectangle(0, 0, width, height);
            BitmapData bmpData = bmp.LockBits(rect, ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);
            BitmapData copyData = copy.LockBits(rect, ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);

            int stride = bmpData.Stride;
            int bytes = Math.Abs(stride) * height;

            byte[] src = new byte[bytes];
            byte[] dst = new byte[bytes];

            Marshal.Copy(copyData.Scan0, src, 0, bytes);
            Array.Copy(src, dst, bytes);

            int half = windowSize / 2;

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    int bestR = 0, bestG = 0, bestB = 0;
                    double minVar = double.MaxValue;

                    // 4 kvadranta
                    for (int qy = 0; qy <= 1; qy++)
                    {
                        for (int qx = 0; qx <= 1; qx++)
                        {
                            int sumR = 0, sumG = 0, sumB = 0;
                            int sumSqR = 0, sumSqG = 0, sumSqB = 0;
                            int count = 0;

                            // odredi start poziciju kvadranta
                            int startY = y + (qy == 0 ? -half : 0);
                            int startX = x + (qx == 0 ? -half : 0);

                            for (int dy = 0; dy <= half; dy++)
                            {
                                int ny = startY + dy;
                                if (ny < 0 || ny >= height) continue;

                                for (int dx = 0; dx <= half; dx++)
                                {
                                    int nx = startX + dx;
                                    if (nx < 0 || nx >= width) continue;

                                    int idx = ny * stride + nx * 3;
                                    byte B = src[idx];
                                    byte G = src[idx + 1];
                                    byte R = src[idx + 2];

                                    sumR += R; sumG += G; sumB += B;
                                    sumSqR += R * R;
                                    sumSqG += G * G;
                                    sumSqB += B * B;
                                    count++;
                                }
                            }

                            if (count == 0) continue;

                            double meanR = sumR / (double)count;
                            double meanG = sumG / (double)count;
                            double meanB = sumB / (double)count;

                            // proračun varijanse
                            double varR = sumSqR / (double)count - meanR * meanR;
                            double varG = sumSqG / (double)count - meanG * meanG;
                            double varB = sumSqB / (double)count - meanB * meanB;

                            double varTotal = varR + varG + varB;

                            if (varTotal < minVar)
                            {
                                minVar = varTotal;
                                bestR = (int)meanR;
                                bestG = (int)meanG;
                                bestB = (int)meanB;
                            }
                        }
                    }

                    int pixIdx = y * stride + x * 3;
                    dst[pixIdx] = (byte)bestB;
                    dst[pixIdx + 1] = (byte)bestG;
                    dst[pixIdx + 2] = (byte)bestR;
                }
            }

            Marshal.Copy(dst, 0, bmpData.Scan0, bytes);
            bmp.UnlockBits(bmpData);

        }
        #endregion
        private static void ApplyConvolution(Bitmap bmp, int[,] kernel, int factor = 1, int bias = 0)
        {
            int width = bmp.Width;
            int height = bmp.Height;

            Rectangle rect = new Rectangle(0, 0, width, height);
            BitmapData bmpData = bmp.LockBits(rect, ImageLockMode.ReadWrite, PixelFormat.Format24bppRgb);
            int stride = bmpData.Stride;
            int bytes = Math.Abs(stride) * height;
            byte[] src = new byte[bytes];
            byte[] dst = new byte[bytes];

            Marshal.Copy(bmpData.Scan0, src, 0, bytes);
            Array.Copy(src, dst, bytes);

            int kernelSize = kernel.GetLength(0);
            int offset = kernelSize / 2;

            for (int y = offset; y < height - offset; y++)
            {
                for (int x = offset; x < width - offset; x++)
                {
                    int sumR = 0, sumG = 0, sumB = 0;

                    for (int ky = 0; ky < kernelSize; ky++)
                    {
                        for (int kx = 0; kx < kernelSize; kx++)
                        {
                            int px = x + kx - offset;
                            int py = y + ky - offset;
                            int idx = py * stride + px * 3;
                            int k = kernel[ky, kx];

                            sumB += src[idx] * k;
                            sumG += src[idx + 1] * k;
                            sumR += src[idx + 2] * k;
                        }
                    }

                    int pixIdx = y * stride + x * 3;
                    dst[pixIdx] = (byte)Clamp((sumB / factor) + bias, 0, 255);
                    dst[pixIdx + 1] = (byte)Clamp((sumG / factor) + bias, 0, 255);
                    dst[pixIdx + 2] = (byte)Clamp((sumR / factor) + bias, 0, 255);
                }
            }

            Marshal.Copy(dst, 0, bmpData.Scan0, bytes);
            bmp.UnlockBits(bmpData);
        }
        private static int Clamp(int val, int min, int max) //helper method, because .net 4.7 doesn't support Math.Clamp
        {                                                   // it works just like Math.Clamp, princip je isti
            if (val < min) return min;
            if (val > max) return max;
            return val;
        }
    }
}
