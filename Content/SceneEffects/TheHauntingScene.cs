using GraveMistake.Common;
using GraveMistake.Common.Systems;
using Terraria;
using Terraria.ModLoader;

namespace GraveMistake.Content.SceneEffects
{
    public class HauntingScene : ModSceneEffect
    {
        public override int Music => MusicLoader.GetMusicSlot(Mod, "Assets/Music/TheHauntingFull");
        public override SceneEffectPriority Priority => SceneEffectPriority.Event;

        public override bool IsSceneEffectActive(Player player)
        {
            bool hauntingActive = HauntedWorldSystem.Haunted;

            return hauntingActive && !Main.dayTime;
        }
    }
}
