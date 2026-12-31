using BASeTris.Rendering.Skia;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BASeTris.AssetManager
{
    //helper class. Actually mostly used just for some dev stuff to convert spritesheets over.
    public class PictureAtlasRipper
    {
        //8x3

        //Rows:
        //Normal, N, E, NE, S, NS, SE,NSE
        //W,NW,WE,NWE,SW,NSW,SWE.NWSE
        //(pop, squish horizontal, squish vertical)

        public static int[] YellowPalette = new int[] { 0xe8e080, 0xe0e000, 0xe0a000, 0xe08000, 0xc06040 };
        public static int[] BluePalette = new int[] { 0xa8d0f8, 0x0088f8, 0x0060f8, 0x0030f8, 0x0018a8 };
        public static int[] GreenPalette = new int[] { 0x80c060, 0x40c000, 0x40a000, 0x007800, 0x005000 };
        public static int[] PurplePalette = new int[] { 0x8020f8, 0x6810b0, 0x501088, 0x380050, 0x300030 };

        public static void RipPuyoSheet(String sInputFile, String sOutputDirectory,String sFilePrefix,int[] SourcePalette = null)
        {
            //pallette ignores white and black. goes from lightest to darkest color.
            int[] DesiredPalette = new int[]{
                0xe88080,0xE05060,0xc04040,0x981830,0x500020
            };


            if (!Directory.Exists(sOutputDirectory)) Directory.CreateDirectory(sOutputDirectory);
            ImageAttributes RemapColor = null;
            Image PullImage = Image.FromFile(sInputFile);

            if (SourcePalette != null)
            {
                /*SKImage ski = SkiaSharp.Views.Desktop.Extensions.ToSKImage(new Bitmap(PullImage));
                var RemapDictionary = SourcePalette.Zip(DesiredPalette, (k, v) => new { Key = k, Value = v }).ToDictionary(x => new SKColor((uint)x.Key), x => new SKColor((uint)x.Value));
                SKImage converted = TetrisStandardColouredBlockSkiaRenderingHandler.RemapImageColors(ski, RemapDictionary);


                PullImage = SkiaSharp.Views.Desktop.Extensions.ToBitmap(converted);*/
                
                ColorMap[] RemapTable = new ColorMap[DesiredPalette.Length];
                for (int i = 0; i < DesiredPalette.Length; i++)
                {
                    RemapTable[i] = new ColorMap
                    {
                        OldColor = Color.FromArgb(255, Color.FromArgb(SourcePalette[i])),
                        NewColor = Color.FromArgb(255,Color.FromArgb(DesiredPalette[i]))
                    };
                }

                RemapColor = new ImageAttributes();
                RemapColor.SetRemapTable(RemapTable,ColorAdjustType.Bitmap);
                using (Bitmap Recolored = new Bitmap(PullImage.Width, PullImage.Height))
                {
                    using (Graphics g = Graphics.FromImage(Recolored))
                    {
                        g.Clear(Color.Transparent);
                        g.DrawImage(PullImage, new Rectangle(0, 0, PullImage.Width, PullImage.Height), 0, 0, PullImage.Width, PullImage.Height, GraphicsUnit.Pixel, RemapColor);
                    }
                    Recolored.Save("T:\\YellowImage.png");
                    PullImage = new Bitmap(Recolored);
                }
                
                

            }



            Size SpriteSize = new Size(16, 16);

            String[] PuyoTag = new[]{
                "Normal","N","E","NE","S","NS","SE","NSE","W","NW","EW","NWE","SW","NSW","SWE","NSWE","POP","SQUISHH","SQUISHY"

            };

            for (int SpriteIndex = 0; SpriteIndex < 19; SpriteIndex++)
            {
                int useXOffset = (SpriteIndex % 8) * SpriteSize.Width;
                int useYOffset = (SpriteIndex / 8) * SpriteSize.Height;
                using (Bitmap Target = new Bitmap(16, 16))
                {
                    using (Graphics g = Graphics.FromImage(Target))
                    {
                        g.Clear(Color.Transparent);
                        if (RemapColor == null)

                            g.DrawImage(PullImage, new Rectangle(0, 0, 16, 16), (float)useXOffset, (float)useYOffset, 16f, 16f, GraphicsUnit.Pixel);
                        else
                        {
                               g.DrawImage(PullImage, new Rectangle(0, 0, 16, 16), (float)useXOffset, (float)useYOffset, 16f, 16f, GraphicsUnit.Pixel,RemapColor);
                        }
                    }
                        String sTag = PuyoTag[SpriteIndex];
                        String sBuildFileName = Path.Combine(sOutputDirectory, sFilePrefix + "_block_connected_" + sTag + ".png");
                    if (File.Exists(sBuildFileName)) File.Delete(sBuildFileName);
                        Target.Save(sBuildFileName,ImageFormat.Png);

                    
                }






            }

            






        }





    }
}
