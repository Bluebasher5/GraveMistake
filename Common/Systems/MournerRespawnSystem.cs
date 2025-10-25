using GraveMistake.Content.NPCs;
using System.IO;
using Terraria;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace GraveMistake.Common.Systems
{
    public class MournerRespawnSystem : ModSystem
    {
        public static bool unlockedMournerSpawn = false;

        public override void ClearWorld()
        {
            unlockedMournerSpawn = false;
        }

        public override void SaveWorldData(TagCompound tag)
        {
            tag[nameof(unlockedMournerSpawn)] = unlockedMournerSpawn;
        }

        public override void LoadWorldData(TagCompound tag)
        {
            unlockedMournerSpawn = tag.GetBool(nameof(unlockedMournerSpawn));

            unlockedMournerSpawn |= NPC.AnyNPCs(ModContent.NPCType<Mourner>());
        }

        public override void NetSend(BinaryWriter writer)
        {
            writer.WriteFlags(unlockedMournerSpawn);
        }

        public override void NetReceive(BinaryReader reader)
        {
            reader.ReadFlags(out unlockedMournerSpawn);
        }
    }
}