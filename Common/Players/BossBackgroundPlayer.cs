using GraveMistake.Common.Backgrounds;
using GraveMistake.Content.NPCs;
using Terraria;
using Terraria.ModLoader;

namespace GraveMistake.Players
{
    public class BossBackgroundPlayer : ModPlayer
    {
        public override void PostUpdate()
        {
            if (NPC.AnyNPCs(ModContent.NPCType<TheFearOfTheDark>()))
            {
                Main.bgStyle = ModContent.GetInstance<FearOfTheDarkBackground>().Slot;
            }
        }
    }
}
