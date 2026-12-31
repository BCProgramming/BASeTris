using BASeTris.GameStates.GameHandlers;
using BASeTris.Theme.Block;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BASeTris.Theme
{
    //"puyo pop" themes. No Puyo pop theme as I write this, but nothing stopping this theme from working with the existing games.
    //[HandlerTheme("Puyo Pop", typeof(Tetris2Handler), typeof(DrMarioHandler), typeof(StandardTetrisHandler), typeof(NTrisGameHandler))]
    public class PuyoPopTheme_A : ConnectedImageBlockTheme
    {
        public override string Name => "Puyo Pop Base Red";
        protected override string GetImageKeyBase()
        {
            return "puyoA";
        }
        public override PlayFieldBackgroundInfo GetThemePlayFieldBackground(TetrisField Field, IBlockGameCustomizationHandler GameHandler)
        {
            return HandleBGCache(()=> new PlayFieldBackgroundInfo(TetrisGame.Imageman["background_5", 0.5f], Color.Transparent));
            
        }
    }
    public class PuyoPopTheme_B : ConnectedImageBlockTheme
    {
        public override string Name => "Puyo Pop Base Yellow";
        protected override string GetImageKeyBase()
        {
            return "puyoB";
        }
        public override PlayFieldBackgroundInfo GetThemePlayFieldBackground(TetrisField Field, IBlockGameCustomizationHandler GameHandler)
        {
            return HandleBGCache(()=> new PlayFieldBackgroundInfo(TetrisGame.Imageman["background_5", 0.5f], Color.Transparent));
            
        }
    }
    public class PuyoPopTheme_C : ConnectedImageBlockTheme
    {
        public override string Name => "Puyo Pop Base Blue";
        protected override string GetImageKeyBase()
        {
            return "puyoC";
        }
        public override PlayFieldBackgroundInfo GetThemePlayFieldBackground(TetrisField Field, IBlockGameCustomizationHandler GameHandler)
        {
            return HandleBGCache(()=> new PlayFieldBackgroundInfo(TetrisGame.Imageman["background_5", 0.5f], Color.Transparent));
            
        }
    }
    public class PuyoPopTheme_D : ConnectedImageBlockTheme
    {
        public override string Name => "Puyo Pop Base Green";
        protected override string GetImageKeyBase()
        {
            return "puyoD";
        }
        public override PlayFieldBackgroundInfo GetThemePlayFieldBackground(TetrisField Field, IBlockGameCustomizationHandler GameHandler)
        {
            return HandleBGCache(()=> new PlayFieldBackgroundInfo(TetrisGame.Imageman["background_5", 0.5f], Color.Transparent));
            
        }
    }
    public class PuyoPopTheme_E : ConnectedImageBlockTheme
    {
        public override string Name => "Puyo Pop Base Purple";
        protected override string GetImageKeyBase()
        {
            return "puyoE";
        }
        public override PlayFieldBackgroundInfo GetThemePlayFieldBackground(TetrisField Field, IBlockGameCustomizationHandler GameHandler)
        {
            return HandleBGCache(()=> new PlayFieldBackgroundInfo(TetrisGame.Imageman["background_5", 0.5f], Color.Transparent));
            
        }
    }
    [HandlerTheme("Puyo Pop", typeof(Tetris2Handler), typeof(DrMarioHandler), typeof(StandardTetrisHandler), typeof(NTrisGameHandler))]
    public class PuyoPopTheme : CompositeBlockTheme
    {
        public override string Name => "Puyo Pop SNES";

        //note the 'colors' here are the original colors of that variety and the color is not actually applied!)
        private static NominoTheme RedTheme = new PuyoPopTheme_A();
        private static NominoTheme YellowTheme = new PuyoPopTheme_B();
        private static NominoTheme BlueTheme = new PuyoPopTheme_C();
        private static NominoTheme GreenTheme = new PuyoPopTheme_D();
        private static NominoTheme PurpleTheme = new PuyoPopTheme_E();

        NominoTheme[] BaseThemes = new NominoTheme[]
            {
                RedTheme,YellowTheme,BlueTheme,GreenTheme,PurpleTheme
            };

        public override NominoTheme[] GetAllThemes()
        {
            return BaseThemes;
        }

        public override NominoTheme GetGroupTheme(Nomino Group, IBlockGameCustomizationHandler GameHandler, TetrisField Field)
        {
            String sKey = GetNominoKey(Group,GameHandler,Field);

            if (base.AppliedThemeByKeyDictionary.ContainsKey(sKey))
                return AppliedThemeByKeyDictionary[sKey];


            var selectedtheme = RandomHelpers.Static.Select(BaseThemes);
            AppliedThemeByKeyDictionary.Add(sKey, selectedtheme);
            return selectedtheme;



            


        }

        public override PlayFieldBackgroundInfo GetThemePlayFieldBackground(TetrisField Field, IBlockGameCustomizationHandler GameHandler)
        {
            throw new NotImplementedException();
        }
    }
}
