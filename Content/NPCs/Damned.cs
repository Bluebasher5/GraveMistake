using GraveMistake.Common.Systems;
using GraveMistake.Content.NPCs;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace GraveMistake.Content.NPCs
{
    public class Damned : ModNPC
    {
        private float pulseTimer = 0f;
        private int jumpCooldown = 0;

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = Main.npcFrameCount[NPCID.DD2SkeletonT3];

            NPCID.Sets.TrailingMode[NPC.type] = 3;
            NPCID.Sets.TrailCacheLength[NPC.type] = 12;
        }

        public override void SetDefaults()
        {
            NPC.width = 42;
            NPC.height = 50;
            NPC.damage = 15;
            NPC.defense = 5;
            NPC.lifeMax = 75;
            NPC.HitSound = SoundID.AbigailAttack;
            NPC.DeathSound = SoundID.NPCDeath6;
            NPC.knockBackResist = 0.5f;
            NPC.aiStyle = -1;
            NPC.friendly = false;
            NPC.alpha = 100;
        }

        public override void AI()
        {

            if (HauntedWorldSystem.Haunted == false)
            {
                NPC.life = 0;
                NPC.checkDead();
            }

            pulseTimer += 0.05f;
            NPC.alpha = (int)(100 + 50 * MathF.Sin(pulseTimer));

            if (jumpCooldown > 0)
                jumpCooldown--;

            NPC target = null;
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC n = Main.npc[i];
                if (n != null && n.active && n.type == ModContent.NPCType<CallOfTheDamned>())
                {
                    target = n;
                    break;
                }
            }

            if (target != null)
            {
                Vector2 toTarget = target.Center - NPC.Center;
                float distanceX = toTarget.X;
                float distanceY = toTarget.Y;

                if (toTarget != Vector2.Zero)
                    toTarget.Normalize();

                float moveForce = 0.1f;
                Vector2 desired = toTarget * 2.5f;

                NPC.velocity += (desired - NPC.velocity) * moveForce;

                if (Math.Abs(NPC.velocity.X) > 0.1f)
                    NPC.spriteDirection = NPC.velocity.X > 0 ? 1 : -1;

                if (distanceY < -40f && Math.Abs(distanceX) < 50f && NPC.collideY && jumpCooldown == 0)
                {
                    NPC.velocity.Y = -12f;
                    jumpCooldown = 40;
                }
            }

            if (NPC.velocity.Y == 0f && !NPC.collideY)
                NPC.velocity.Y = 0.1f;
            else if (!NPC.collideY)
                NPC.velocity.Y = MathHelper.Clamp(NPC.velocity.Y + 0.2f, -12f, 6f);

            NPC.velocity *= 0.985f;
        }

        public override void FindFrame(int frameHeight)
        {
            NPC.frameCounter += 1.0;
            if (NPC.frameCounter >= 10.0)
            {
                NPC.frame.Y += frameHeight;
                NPC.frameCounter = 0.0;

                int totalFrames = Main.npcFrameCount[NPC.type];
                int lastFrameToUse = totalFrames - 1;

                if (NPC.frame.Y / frameHeight >= lastFrameToUse)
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
                Color color = NPC.GetAlpha(drawColor) * (0.5f * fade);
                spriteBatch.Draw(texture, drawPos, NPC.frame, color, NPC.rotation, origin, NPC.scale, effects, 0f);
            }

            spriteBatch.Draw(texture, NPC.Center - screenPos + new Vector2(0f, NPC.gfxOffY), NPC.frame, drawColor, NPC.rotation, origin, NPC.scale, effects, 0f);
            return false;
        }

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
            {
                for (int i = 0; i < 10; i++)
                {
                    Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.WitherLightning);
                }
            }
        }

        public override void OnKill()
        {
            for (int i = 0; i < 15; i++)
                Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.WitherLightning);
            Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.PurpleCrystalShard);
            Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.WitherLightning);
        }
    }
}
