using System.IO;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace GraveMistake.Common.Systems
{
    public class HauntedWorldSystem : ModSystem
    {
        public static bool Haunted;
        public static int HauntedStage;

        public override void SaveWorldData(TagCompound tag)
        {
            tag["Haunted"] = Haunted;
            tag["HauntedStage"] = HauntedStage;
        }

        public override void LoadWorldData(TagCompound tag)
        {
            Haunted = tag.GetBool("Haunted");
            HauntedStage = tag.GetInt("HauntedStage");
        }

        public override void NetSend(BinaryWriter writer)
        {
            writer.Write(Haunted);
            writer.Write(HauntedStage);
        }

        public override void NetReceive(BinaryReader reader)
        {
            Haunted = reader.ReadBoolean();
            HauntedStage = reader.ReadInt32();
        }

        public bool HauntedInstance
        {
            get => Haunted;
            set => Haunted = value;
        }

        public int HauntedStageInstance
        {
            get => HauntedStage;
            set => HauntedStage = value;
        }
    }
}
