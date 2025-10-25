using GraveMistake.Content.NPCs;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace GraveMistake.Common.Systems
{
    public class DarknessSystem : ModSystem
    {
        private float transitionProgress = 0f;

        public override void ModifySunLightColor(ref Color tileColor, ref Color backgroundColor)
        {
            bool bossAlive = NPC.AnyNPCs(ModContent.NPCType<TheFearOfTheDark>());

            if (bossAlive)
                transitionProgress = MathHelper.Clamp(transitionProgress + 0.02f, 0f, 1f);
            else
                transitionProgress = MathHelper.Clamp(transitionProgress - 0.02f, 0f, 1f);

            Color defaultTileColor = Main.ColorOfTheSkies;
            Color defaultBackgroundColor = Main.ColorOfTheSkies;

            Color bossTileColor = Color.Black;
            Color bossBackgroundColor = Color.Black;

            tileColor = Color.Lerp(defaultTileColor, bossTileColor, transitionProgress);
            backgroundColor = Color.Lerp(defaultBackgroundColor, bossBackgroundColor, transitionProgress);
        }

        public override void ModifyLightingBrightness(ref float scale)
        {
            bool bossAlive = NPC.AnyNPCs(ModContent.NPCType<TheFearOfTheDark>());
            if (bossAlive)
            {
                scale *= 0.8f;
            }
        }
    }
}
