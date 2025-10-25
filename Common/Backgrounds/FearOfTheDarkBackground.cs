using GraveMistake.Content.NPCs;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace GraveMistake.Common.Backgrounds
{
    public class FearOfTheDarkBackground : ModSurfaceBackgroundStyle
    {
        private float fadeAlpha = 0f;
        private const float fadeSpeed = 0.02f;
        public override void ModifyFarFades(float[] fades, float transitionSpeed)
        {
            for (int i = 0; i < fades.Length; i++)
            {
                if (i == Slot)
                    fades[i] = 1f;
                else
                    fades[i] = 0f;
            }
        }

        public override bool PreDrawCloseBackground(SpriteBatch spriteBatch)
        {
            bool bossAlive = NPC.AnyNPCs(ModContent.NPCType<TheFearOfTheDark>());

            if (bossAlive)
                fadeAlpha += fadeSpeed;
            else
                fadeAlpha -= fadeSpeed;

            fadeAlpha = MathHelper.Clamp(fadeAlpha, 0f, 1f);

            if (fadeAlpha > 0f)
            {
                Texture2D pixel = TextureAssets.MagicPixel.Value;
                Color color = Color.Black * fadeAlpha;
                spriteBatch.Draw(pixel, new Rectangle(0, 0, Main.screenWidth, Main.screenHeight), color);
            }

            return false;
        }
    }
}