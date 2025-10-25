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
    public class DamnedStalker : ModNPC
    {
        private enum StalkerState
        {
            Idle,
            Walking,
            Jumping,
            Falling
        }

        private StalkerState state;
        private int jumpCooldown;

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 17;

            NPCID.Sets.TrailingMode[NPC.type] = 3;
            NPCID.Sets.TrailCacheLength[NPC.type] = 8;
        }

        public override void SetDefaults()
        {
            NPC.width = 34;
            NPC.height = 70;
            NPC.damage = 40;
            NPC.defense = 5;
            NPC.lifeMax = 150;
            NPC.HitSound = SoundID.NPCHit5;
            NPC.DeathSound = SoundID.NPCDeath6;
            NPC.knockBackResist = 0.2f;
            NPC.aiStyle = -1;
            NPC.noGravity = false;
            NPC.noTileCollide = false;
        }

        public override void AI()
        {

            if (HauntedWorldSystem.Haunted == false)
            {
                NPC.life = 0;
                NPC.checkDead();
            }

            if (jumpCooldown > 0) jumpCooldown--;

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
            {
                state = StalkerState.Idle;
                NPC.velocity.X *= 0.9f;
                return;
            }

            Vector2 toTarget = target.Center - NPC.Center;
            float direction = Math.Sign(toTarget.X);
            if (direction != 0)
                NPC.spriteDirection = (int)direction;

            float speed = 3.6f;
            float jumpPower = 7.5f;

            NPC.velocity.X = MathHelper.Lerp(NPC.velocity.X, direction * speed, 0.15f);

            float distanceX = toTarget.X;
            float distanceY = toTarget.Y;

            if (distanceY < -40f && Math.Abs(distanceX) < 150f && NPC.collideY && jumpCooldown == 0)
            {
                NPC.velocity.Y = -jumpPower;
                jumpCooldown = 40;
                state = StalkerState.Jumping;
            }

            if (!NPC.collideY)
            {
                state = NPC.velocity.Y < 0 ? StalkerState.Jumping : StalkerState.Falling;
            }
            else
            {
                if (Math.Abs(NPC.velocity.X) > 0.5f)
                    state = StalkerState.Walking;
                else
                    state = StalkerState.Idle;
            }

        }

        public override void FindFrame(int frameHeight)
        {
            switch (state)
            {
                case StalkerState.Idle:
                    NPC.frame.Y = 0 * frameHeight;
                    break;

                case StalkerState.Jumping:
                    NPC.frame.Y = 2 * frameHeight;
                    break;

                case StalkerState.Falling:
                    NPC.frame.Y = 3 * frameHeight;
                    break;

                case StalkerState.Walking:
                    NPC.frameCounter += 0.25;
                    if (NPC.frameCounter >= 7) NPC.frameCounter = 0;
                    int frame = 10 + (int)NPC.frameCounter;
                    if (frame > 16) frame = 10;
                    NPC.frame.Y = frame * frameHeight;
                    break;
            }
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D texture = TextureAssets.Npc[NPC.type].Value;
            Vector2 origin = NPC.frame.Size() / 2f;
            SpriteEffects effects = NPC.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;

            for (int i = 0; i < NPC.oldPos.Length; i++)
            {
                if (NPC.oldPos[i] == Vector2.Zero)
                    continue;

                Vector2 drawPos = NPC.oldPos[i] + NPC.Size / 2f - screenPos + new Vector2(0f, NPC.gfxOffY);

                float fade = (NPC.oldPos.Length - i) / (float)NPC.oldPos.Length;
                Color color = NPC.GetAlpha(drawColor) * (0.45f * fade);

                spriteBatch.Draw(texture, drawPos, NPC.frame, color, 0f, origin, NPC.scale, effects, 0f);
            }

            spriteBatch.Draw(texture, NPC.Center - screenPos + new Vector2(0f, NPC.gfxOffY),
                NPC.frame, drawColor, 0f, origin, NPC.scale, effects, 0f);

            return false;
        }


        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
            {
                for (int i = 0; i < 12; i++)
                {
                    Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.WitherLightning);
                    Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.PurpleTorch);
                }
            }
        }

        public override void OnKill()
        {
            for (int i = 0; i < 20; i++)
                Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.WitherLightning);
        }
    }
}
