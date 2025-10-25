using GraveMistake.Common.Systems;
using GraveMistake.Content.Dusts;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace GraveMistake.Content.Tiles
{
    public class HauntedCrystal : ModTile
    {
        private bool hasSpawnedCallToday = false;

        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;

            TileObjectData.newTile.CopyFrom(TileObjectData.Style2xX);
            TileObjectData.newTile.Height = 3;
            TileObjectData.newTile.Origin = new Point16(1, 2);
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16, 18 };
            TileObjectData.addTile(Type);

            AddMapEntry(new Color(175, 25, 255));
            Main.tileLighted[Type] = true;
        }

        public override void NearbyEffects(int i, int j, bool closer)
        {
            var worldSystem = ModContent.GetInstance<HauntedWorldSystem>();
            bool hauntingActive = HauntedWorldSystem.Haunted;

            float pulseSpeed = hauntingActive ? 6f : 3f;
            float pulse = (float)(System.Math.Sin(Main.GlobalTimeWrappedHourly * pulseSpeed) * 0.5f + 0.5f);
            float lightIntensity = hauntingActive ? 1.2f : 0.7f;

            Vector2 origin = new Vector2((i + 1) * 16f, (j + 2) * 16f);

            int width = 2;
            int height = 3;

            for (int dx = 0; dx < width; dx++)
            {
                for (int dy = 0; dy < height; dy++)
                {
                    Vector2 tilePos = new Vector2((i + dx) * 16f, (j + dy) * 16f);
                    Vector2 centerOffset = new Vector2((width - 1) * 8f, (height - 1) * 8f);
                    float dist = Vector2.Distance(tilePos, (new Vector2(i, j) * 16f) + centerOffset);
                    float scale = MathHelper.Clamp(1f - dist / 24f, 0.6f, 1f);

                    Lighting.AddLight(tilePos,
                        0.6f * pulse * lightIntensity * scale,
                        0.2f * pulse * lightIntensity * scale,
                        0.8f * pulse * lightIntensity * scale);
                }
            }

            if (Main.rand.NextBool(hauntingActive ? 15 : 45))
            {
                Vector2 pos = origin + new Vector2(
                    Main.rand.NextFloat(-16f, 0f),
                    Main.rand.NextFloat(-32f, 0f)
                );

                int dustIndex = Dust.NewDust(pos, 0, 0, ModContent.DustType<HauntedGlow>(), 0f, -0.3f, 0, default, 1.2f);
                Main.dust[dustIndex].velocity *= 0.25f;
            }

            if (hauntingActive && !hasSpawnedCallToday && !Main.dayTime && Main.time < 60)
            {
                Vector2 spawnPos = origin - new Vector2(0f, 0f);
                NPC.NewNPC(NPC.GetSource_None(), (int)spawnPos.X, (int)spawnPos.Y, ModContent.NPCType<Content.NPCs.CallOfTheDamned>());
                hasSpawnedCallToday = true;
            }

            if (Main.dayTime)
                hasSpawnedCallToday = false;
        }
    }
}
