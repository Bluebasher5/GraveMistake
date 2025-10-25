using GraveMistake.Content.Dusts;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria;
using Terraria.ModLoader;

namespace GraveMistake.Common.Systems
{
    public class HauntingWaveSpawner : ModSystem
    {
        private int waveTimer = 0;
        private int patternIndex = 0;
        private int waveIndex = 0;
        private int waveRepeat = 0;
        private int timeUntilNextSpawn = 0;
        private List<(int time, List<int> enemies)> currentWaves;

        public override void OnWorldLoad()
        {
            ResetWaves();
        }

        private void ResetWaves()
        {
            waveTimer = 0;
            patternIndex = 0;
            waveIndex = 0;
            waveRepeat = 0;
            timeUntilNextSpawn = 0;
            currentWaves = GetWavesForStage(HauntedWorldSystem.HauntedStage);
        }

        public override void PostUpdateWorld()
        {
            if (Main.dayTime || !HauntedWorldSystem.Haunted)
            {
                ResetWaves();
                return;
            }

            if (currentWaves == null || waveIndex >= currentWaves.Count)
                return;

            if (timeUntilNextSpawn > 0)
            {
                timeUntilNextSpawn--;
                return;
            }

            NPC cotd = null;
            foreach (NPC npc in Main.npc)
            {
                if (npc.active && npc.type == ModContent.NPCType<Content.NPCs.CallOfTheDamned>())
                {
                    cotd = npc;
                    break;
                }
            }

            if (cotd == null)
                return;

            var (time, enemies) = currentWaves[waveIndex];

            if (patternIndex < enemies.Count)
            {
                SpawnEnemyNear(cotd, enemies[patternIndex]);
                patternIndex++;
                timeUntilNextSpawn = time;
            }
            else
            {
                patternIndex = 0;
                waveRepeat++;

                if (waveRepeat >= 10)
                {
                    waveRepeat = 0;
                    waveIndex++;
                }

                timeUntilNextSpawn = 180;
            }
        }

        private void SpawnEnemyNear(NPC cotd, int type)
        {
            Vector2 cotdPos = cotd.Center;
            float spawnDistance = 75 * 16f;
            Vector2 leftSpawn = cotdPos + new Vector2(-spawnDistance, Main.rand.Next(-80, 80));
            Vector2 rightSpawn = cotdPos + new Vector2(spawnDistance, Main.rand.Next(-80, 80));

            NPC.NewNPC(NPC.GetSource_None(), (int)leftSpawn.X, (int)leftSpawn.Y, type);
            NPC.NewNPC(NPC.GetSource_None(), (int)rightSpawn.X, (int)rightSpawn.Y, type);

            for (int i = 0; i < Main.rand.Next(8, 16); i++)
            {
                float xOffset = Main.rand.NextFloat(-spawnDistance, spawnDistance);
                Vector2 dustPos = cotdPos + new Vector2(xOffset, 15 * 16f);
                int dustIndex = Dust.NewDust(dustPos, 0, 0, ModContent.DustType<HauntedWisp>(), 0f, 0f, 0, default, 1f);
                Main.dust[dustIndex].velocity *= 0.2f;
            }
        }

        private List<(int time, List<int> enemies)> GetWavesForStage(int stage)
        {
            if (stage <= 1)
            {
                return new List<(int, List<int>)>
                {
                    (60, new List<int> { ModContent.NPCType<Content.NPCs.Damned>()}),
                    (30, new List<int> { ModContent.NPCType<Content.NPCs.Damned>()}),
                    (15, new List<int> { ModContent.NPCType<Content.NPCs.Damned>()}),
                    (60, new List<int> { ModContent.NPCType<Content.NPCs.DamnedFloater>(), ModContent.NPCType<Content.NPCs.Damned>() }),
                    (45, new List<int> { ModContent.NPCType<Content.NPCs.DamnedFloater>(), ModContent.NPCType<Content.NPCs.Damned>() }),
                    (30, new List<int> { ModContent.NPCType<Content.NPCs.Damned>(), ModContent.NPCType<Content.NPCs.DamnedFloater>(), ModContent.NPCType<Content.NPCs.Damned>() }),
                    (40, new List<int> { ModContent.NPCType<Content.NPCs.Damned>(), ModContent.NPCType<Content.NPCs.DamnedFloater>() }),
                    (20, new List<int> { ModContent.NPCType<Content.NPCs.DamnedFloater>() }),
                    (20, new List<int> { ModContent.NPCType<Content.NPCs.Damned>(), ModContent.NPCType<Content.NPCs.DamnedStalker>() }),
                    (15, new List<int> { ModContent.NPCType<Content.NPCs.DamnedFloater>(), ModContent.NPCType<Content.NPCs.Damned>(), ModContent.NPCType<Content.NPCs.DamnedFloater>(), ModContent.NPCType<Content.NPCs.DamnedStalker>() })
                };
            }
            else if (stage == 2)
            {
                return new List<(int, List<int>)>
                {
                    (50, new List<int> { ModContent.NPCType<Content.NPCs.Damned>(), ModContent.NPCType<Content.NPCs.DamnedFloater>() }),
                    (45, new List<int> { ModContent.NPCType<Content.NPCs.DamnedFloater>(), ModContent.NPCType<Content.NPCs.DamnedStalker>(), ModContent.NPCType<Content.NPCs.Damned>() }),
                    (40, new List<int> { ModContent.NPCType<Content.NPCs.DamnedStalker>() }),
                    (35, new List<int> { ModContent.NPCType<Content.NPCs.Damned>(), ModContent.NPCType<Content.NPCs.Damned>(), ModContent.NPCType<Content.NPCs.DamnedWalker>() }),
                    (15, new List<int> { ModContent.NPCType<Content.NPCs.DamnedFloater>(), ModContent.NPCType<Content.NPCs.DamnedFloater>() }),
                    (30, new List<int> { ModContent.NPCType<Content.NPCs.DamnedStalker>(), ModContent.NPCType<Content.NPCs.DamnedFloater>(), ModContent.NPCType<Content.NPCs.DamnedFloater>() }),
                    (25, new List<int> { ModContent.NPCType<Content.NPCs.DamnedWalker>() }),
                    (20, new List<int> { ModContent.NPCType<Content.NPCs.DamnedWalker>(), ModContent.NPCType<Content.NPCs.Damned>() }),
                    (20, new List<int> { ModContent.NPCType<Content.NPCs.DamnedWalker>(), ModContent.NPCType<Content.NPCs.Damned>(), ModContent.NPCType<Content.NPCs.Damned>(), ModContent.NPCType<Content.NPCs.DamnedFloater>() }),
                    (15, new List<int> { ModContent.NPCType<Content.NPCs.DamnedFloater>(), ModContent.NPCType<Content.NPCs.Damned>(), ModContent.NPCType<Content.NPCs.DamnedWalker>(),ModContent.NPCType<Content.NPCs.DamnedStalker>(), ModContent.NPCType<Content.NPCs.DamnedCharger>() })
                };
            }
            else
            {
                return new List<(int, List<int>)>
                {
                    (15, new List<int> { ModContent.NPCType<Content.NPCs.Damned>(), ModContent.NPCType<Content.NPCs.DamnedCrawler>(), ModContent.NPCType<Content.NPCs.DamnedStalker>() }),
                    (10, new List<int> { ModContent.NPCType<Content.NPCs.DamnedFloater>(), ModContent.NPCType<Content.NPCs.DamnedFloater>(), ModContent.NPCType<Content.NPCs.DamnedFloater>(), ModContent.NPCType<Content.NPCs.DamnedFloater>() }),
                    (35, new List<int> { ModContent.NPCType<Content.NPCs.Damned>(), ModContent.NPCType<Content.NPCs.DamnedCrawler>(), ModContent.NPCType<Content.NPCs.DamnedCharger>() }),
                    (30, new List<int> { ModContent.NPCType<Content.NPCs.DamnedWalker>(), ModContent.NPCType<Content.NPCs.DamnedStalker>() }),
                    (30, new List<int> { ModContent.NPCType<Content.NPCs.DamnedStalker>(), ModContent.NPCType<Content.NPCs.DamnedFloater>(),ModContent.NPCType<Content.NPCs.DamnedCharger>() }),
                    (5, new List<int> { ModContent.NPCType<Content.NPCs.DamnedCrawler>(), ModContent.NPCType<Content.NPCs.Damned>(), ModContent.NPCType<Content.NPCs.DamnedCrawler>() }),
                    (60, new List<int> { ModContent.NPCType<Content.NPCs.DamnedWalker>(), ModContent.NPCType<Content.NPCs.Damned>() }),
                    (20, new List<int> { ModContent.NPCType<Content.NPCs.Damned>(), ModContent.NPCType<Content.NPCs.Damned>(), ModContent.NPCType<Content.NPCs.Damned>(),ModContent.NPCType<Content.NPCs.Damned>(),ModContent.NPCType<Content.NPCs.Damned>(),ModContent.NPCType<Content.NPCs.DamnedStalker>(), }),
                    (20, new List<int> { ModContent.NPCType<Content.NPCs.DamnedCharger>(),ModContent.NPCType<Content.NPCs.DamnedCrawler>(), ModContent.NPCType<Content.NPCs.DamnedStalker>() }),
                    (30, new List<int> { ModContent.NPCType<Content.NPCs.Damned>(), ModContent.NPCType<Content.NPCs.DamnedFloater>(), ModContent.NPCType<Content.NPCs.DamnedStalker>(), ModContent.NPCType<Content.NPCs.DamnedWalker>(), ModContent.NPCType<Content.NPCs.DamnedCharger>(), ModContent.NPCType<Content.NPCs.DamnedCharger>(),})
                };
            }
        }
    }
}
