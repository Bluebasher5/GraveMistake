using GraveMistake.Common.Systems;
using GraveMistake.Content.NPCs;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace GraveMistake.Common
{
    public class HauntingColorSystem : ModSystem
    {
        private float hauntingFade = 0f;

        public override void ModifySunLightColor(ref Color tileColor, ref Color backgroundColor)
        {
            Player player = Main.LocalPlayer;
            bool hauntingActive = HauntedWorldSystem.Haunted && !Main.dayTime;
            bool fearPresent = NPC.AnyNPCs(ModContent.NPCType<TheFearOfTheDark>());

            float target = (hauntingActive && !fearPresent) ? 1f : 0f;
            hauntingFade = MathHelper.Lerp(hauntingFade, target, 0.01f);

            if (hauntingFade <= 0.01f)
                return;

            float pulse = (float)(0.5f + 0.5f * System.Math.Sin(Main.GlobalTimeWrappedHourly * 0.3f));
            Color purple = new Color(170, 40, 200);
            Color yellow = new Color(255, 150, 50);
            Color hauntingColor = Color.Lerp(purple, yellow, pulse);

            tileColor = Color.Lerp(tileColor, hauntingColor, 0.2f * hauntingFade);
            backgroundColor = Color.Lerp(backgroundColor, hauntingColor, 0.75f * hauntingFade);
        }

        public override void ModifyLightingBrightness(ref float scale)
        {
            bool hauntingActive = HauntedWorldSystem.Haunted && !Main.dayTime;
            bool fearPresent = NPC.AnyNPCs(ModContent.NPCType<TheFearOfTheDark>());

            float target = (hauntingActive && !fearPresent) ? 1f : 0f;
            hauntingFade = MathHelper.Lerp(hauntingFade, target, 0.05f);

            if (hauntingFade <= 0.01f)
                return;

            scale *= MathHelper.Lerp(1f, 0.5f, hauntingFade);
        }
    }
}
