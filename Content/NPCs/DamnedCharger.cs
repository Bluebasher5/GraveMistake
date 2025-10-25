using GraveMistake.Common.Systems;
using GraveMistake.Content.Dusts;
using GraveMistake.Content.Projectiles;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace GraveMistake.Content.NPCs
{
    public class DamnedCharger : ModNPC
    {
        private int frameCounter;
        private int attackTimer;
        private bool charging;

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 22;
            NPCID.Sets.TrailCacheLength[NPC.type] = 10;
            NPCID.Sets.TrailingMode[NPC.type] = 3;
        }

        public override void SetDefaults()
        {
            NPC.width = 56;
            NPC.height = 56;
            NPC.damage = 0;
            NPC.defense = 8;
            NPC.lifeMax = 120;
            NPC.HitSound = SoundID.NPCHit41;
            NPC.DeathSound = SoundID.NPCDeath6;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = false;
        }

        public override void AI()
        {

            if (HauntedWorldSystem.Haunted == false)
            {
                NPC.life = 0;
                NPC.checkDead();
            }

            NPC.TargetClosest(false);
            NPC.rotation = 0f;

            NPC cotd = null;
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC n = Main.npc[i];
                if (n.active && n.type == ModContent.NPCType<CallOfTheDamned>())
                {
                    cotd = n;
                    break;
                }
            }

            if (cotd == null)
            {
                NPC.velocity *= 0.95f;
                return;
            }

            Vector2 toTarget = cotd.Center - NPC.Center;
            float distance = toTarget.Length();
            Vector2 direction = toTarget.SafeNormalize(Vector2.Zero);

            if (distance > 550f)
            {
                NPC.velocity = Vector2.Lerp(NPC.velocity, direction * 4f, 0.08f);
            }
            else if (distance < 450f)
            {
                NPC.velocity = Vector2.Lerp(NPC.velocity, -direction * 2f, 0.1f);
            }
            else
            {
                NPC.velocity *= 0.9f;
            }

            NPC.spriteDirection = NPC.direction = (NPC.Center.X < cotd.Center.X) ? 1 : -1;

            attackTimer++;
            if (!charging && attackTimer > 120)
            {
                charging = true;
                attackTimer = 0;
            }

            if (charging)
            {

                float chargeProgress = MathHelper.Clamp(attackTimer / 120f, 0f, 1f);
                chargeProgress = chargeProgress * chargeProgress * (3f - 2f * chargeProgress);

                int dustIterations = 3;
                float spawnChance = MathHelper.Lerp(0.1f, 0.5f, chargeProgress);

                for (int i = 0; i < dustIterations; i++)
                {
                    if (Main.rand.NextFloat() < spawnChance)
                    {
                        Vector2 dustPos = NPC.Center + Main.rand.NextVector2Circular(16f, 16f);

                        Dust dust = Dust.NewDustPerfect(dustPos, ModContent.DustType<HauntedGlow>(), Vector2.Zero, 100, default, 1.2f);
                        if (dust != null)
                        {
                            dust.noGravity = true;
                            dust.velocity *= 0.3f;

                            dust.position -= new Vector2(dust.frame.Width, dust.frame.Height) * 0.5f * dust.scale;
                        }
                    }
                }


                if (attackTimer >= 120)
                {
                    charging = false;
                    attackTimer = 0;

                    if (Main.netMode != NetmodeID.MultiplayerClient)
                    {
                        Vector2 target = Main.player[NPC.target].Center;
                        Vector2 boltdirection = target - NPC.Center;

                        float speed = 10f;

                        direction.Normalize();
                        float boltdistance = Vector2.Distance(NPC.Center, target);
                        float gravityAdjust = MathHelper.Clamp(distance / 400f, 0f, 1f) * -0.2f;

                        Vector2 shootDir = new Vector2(direction.X, direction.Y + gravityAdjust) * speed;

                        Projectile.NewProjectile(
                            NPC.GetSource_FromAI(),
                            NPC.Center,
                            shootDir,
                            ModContent.ProjectileType<DamnedBolt>(),
                            100,
                            2f,
                            Main.myPlayer
                        );


                        for (int i = 0; i < 10; i++)
                        {
                            Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.WitherLightning,
                                Main.rand.NextFloat(-2, 2), Main.rand.NextFloat(-2, 2), 100, default, 1.3f);
                        }
                        SoundEngine.PlaySound(SoundID.Item20, NPC.Center);
                    }
                }
            }
        }

        public override void FindFrame(int frameHeight)
        {
            frameCounter++;
            if (frameCounter >= 5)
            {
                frameCounter = 0;
                NPC.frame.Y += frameHeight;
                if (NPC.frame.Y >= frameHeight * 13)
                    NPC.frame.Y = 0;
            }
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D texture = TextureAssets.Npc[NPC.type].Value;
            Vector2 origin = NPC.frame.Size() / 2f;
            SpriteEffects effects = NPC.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;

            for (int i = 0; i < NPC.oldPos.Length; i++)
            {
                if (NPC.oldPos[i] == Vector2.Zero) continue;
                Vector2 drawPos = NPC.oldPos[i] + NPC.Size / 2f - screenPos + new Vector2(0f, NPC.gfxOffY);
                float fade = (NPC.oldPos.Length - i) / (float)NPC.oldPos.Length;
                Color color = NPC.GetAlpha(drawColor) * (0.45f * fade);
                spriteBatch.Draw(texture, drawPos, NPC.frame, color, 0f, origin, NPC.scale, effects, 0f);
            }

            // Main draw
            spriteBatch.Draw(texture, NPC.Center - screenPos + new Vector2(0f, NPC.gfxOffY),
                NPC.frame, drawColor, 0f, origin, NPC.scale, effects, 0f);
            return false;
        }

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
            {
                for (int i = 0; i < 20; i++)
                    Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.WitherLightning);
            }
        }
    }
}
