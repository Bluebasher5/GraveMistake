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
    public class DamnedFloater : ModNPC
    {
        private float pulseTimer;

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = Main.npcFrameCount[NPCID.EyeballFlyingFish];
            NPCID.Sets.TrailingMode[NPC.type] = 3;
            NPCID.Sets.TrailCacheLength[NPC.type] = 12;
        }

        public override void SetDefaults()
        {
            NPC.width = 30;
            NPC.height = 30;
            NPC.damage = 6;
            NPC.defense = 2;
            NPC.lifeMax = 40;
            NPC.HitSound = SoundID.AbigailAttack;
            NPC.DeathSound = SoundID.NPCDeath6;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.aiStyle = -1;
        }

        public override void AI()
        {

            if (HauntedWorldSystem.Haunted == false)
            {
                NPC.life = 0;
                NPC.checkDead();
            }

            pulseTimer += 0.05f;
            NPC.alpha = (int)(80 + 60 * MathF.Sin(pulseTimer));

            NPC target = null;
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC n = Main.npc[i];
                if (n.active && n.type == ModContent.NPCType<CallOfTheDamned>())
                {
                    target = n;
                    break;
                }
            }

            if (target == null)
                return;

            Vector2 toTarget = target.Center - NPC.Center;
            float distance = toTarget.Length();
            if (distance > 0f)
                toTarget.Normalize();

            float desiredSpeed = 5f;
            float accel = 0.1f;
            Vector2 desiredVelocity = toTarget * desiredSpeed;

            NPC.velocity += (desiredVelocity - NPC.velocity) * accel;

            NPC.rotation = (target.Center - NPC.Center).ToRotation() + MathHelper.Pi;
            NPC.spriteDirection = NPC.velocity.X > 0 ? 1 : -1;
        }

        public override void FindFrame(int frameHeight)
        {
            NPC.frameCounter++;
            if (NPC.frameCounter >= 6)
            {
                NPC.frameCounter = 0;
                NPC.frame.Y += frameHeight;
                if (NPC.frame.Y >= frameHeight * Main.npcFrameCount[NPC.type])
                    NPC.frame.Y = 0;
            }
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D texture = TextureAssets.Npc[NPC.type].Value;
            Vector2 origin = NPC.frame.Size() / 2f;
            SpriteEffects effects = NPC.spriteDirection == 1 ? SpriteEffects.FlipVertically : SpriteEffects.None;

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
                    Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.PurpleTorch);
                }
            }
        }

        public override void OnKill()
        {
            for (int i = 0; i < 15; i++)
                Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.WitherLightning);
        }
    }
}
