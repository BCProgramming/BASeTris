using BASeTris.GameStates.GameHandlers;
using BASeTris.GameStates.Menu;
using BASeTris.Tetrominoes;
using Microsoft.VisualBasic.Devices;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BASeTris.Theme.Block.Composite
{

    //simple theme, intended for composition purposes.

    public class ConnectedOverlayTheme : ConnectedImageBlockTheme
    {
        protected String _OverlayBase = null;
        protected String _UnderlayKey = null;
        public ConnectedOverlayTheme(String sOverlayBase,String sUnderlayKey)
        {
            _OverlayBase = sOverlayBase;
            _UnderlayKey = sUnderlayKey ;
            base.Underlay = SKImage.FromBitmap(TetrisGame.Imageman.GetSKBitmap(_UnderlayKey));
            //base.Underlay = SKImage.FromBitmap(TetrisGame.Imageman.GetSKBitmap(_UnderlayKey));
        }


        protected override string GetImageKeyBase()
        {
            return _OverlayBase;  //"chisel_overlay";
        }
    }

    [HandlerTheme("Chiseled Marble", typeof(Tetris2Handler), typeof(DrMarioHandler), typeof(StandardTetrisHandler), typeof(NTrisGameHandler))]
    [ThemeDescription("Chiseled Marble Theme")]
    

    public class ConnectedOverlayMarbleTheme : ConnectedOverlayTheme
    {
        public override string Name => "Chiseled Marble";
        public ConnectedOverlayMarbleTheme() : base("chisel_overlay", "tile_mottle")
        {
        }
    }

  
    

    public class ConnectedOverlayMasonryTheme : ConnectedOverlayTheme
    {
        public override string Name => "Chiseled Masonry";
        public ConnectedOverlayMasonryTheme() : base("chisel_overlay", "masonry")
        {
        }
    }
    [HandlerTheme("Chiseled Masonry", typeof(Tetris2Handler), typeof(DrMarioHandler), typeof(StandardTetrisHandler), typeof(NTrisGameHandler))]
    [ThemeDescription("Chiseled Masonry Theme")]
    public class TexturedChiseledOverlayTheme : CompositeBlockTheme
    {


        ConnectedOverlayTheme[] AllThemes = new ConnectedOverlayTheme[]
            {
                new ConnectedOverlayTheme("chisel_overlay","masonry"),
                new ConnectedOverlayTheme("chisel_overlay","oak_rosewood"),
                new ConnectedOverlayTheme("chisel_overlay","red_oak"),
                new ConnectedOverlayTheme("chisel_overlay","red_oak_java"),
                new ConnectedOverlayTheme("chisel_overlay","rosewood"),
                new ConnectedOverlayTheme("chisel_overlay","wood_finish")
            };

        public override string Name => "Textured Chisel Overlay Theme";

        public override NominoTheme[] GetAllThemes()
        {
            return AllThemes;
        }

        public override NominoTheme GetGroupTheme(Nomino Group, IBlockGameCustomizationHandler GameHandler, TetrisField Field)
        {
            return Group switch
            {
                Tetromino_I => AllThemes[0],
                Tetromino_O _ => AllThemes[1],
                Tetromino_J _ => AllThemes[2],
                Tetromino_L _ => AllThemes[3],
                Tetromino_T _ => AllThemes[4],
                Tetromino_Z => AllThemes[5],
                Tetromino_S => AllThemes[2],
                _ => AllThemes[0]
            };
        }
        Bitmap LightImage = null;
        public override PlayFieldBackgroundInfo GetThemePlayFieldBackground(TetrisField Field, IBlockGameCustomizationHandler GameHandler)
        {
            return HandleBGCache(() =>
            {
                if (LightImage == null)
                {
                    LightImage = new Bitmap(250, 500);
                    using (Graphics drawdark = Graphics.FromImage(LightImage))
                    {
                        drawdark.Clear(Color.DarkSlateBlue);
                    }
                }
                return new PlayFieldBackgroundInfo(LightImage, Color.DarkGray);
            });
        }
    }
    

    public class CompositedOverlayTheme : CompositeBlockTheme
    {
        public override string Name => "Composite Overlay Theme";




        public override NominoTheme[] GetAllThemes()
        {
            throw new NotImplementedException();
        }

        public override NominoTheme GetGroupTheme(Nomino Group, IBlockGameCustomizationHandler GameHandler, TetrisField Field)
        {
            throw new NotImplementedException();
        }

        public override PlayFieldBackgroundInfo GetThemePlayFieldBackground(TetrisField Field, IBlockGameCustomizationHandler GameHandler)
        {
            throw new NotImplementedException();
        }
    }



    //Note: the ConnectedImageBlockTheme only supports one underlays, HOWEVER, a theme that uses different underlays based on the Mino type is entirely possible as a composite  theme, if desired.
}
