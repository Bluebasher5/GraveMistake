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
    public class DamnedWalker : ModNPC
    {
        private enum LumbererState
        {
            Idle,
            Walking,
            Jumping,
            Falling
        }

        private LumbererState state;
        private int jumpCooldown;

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 15;
            NPCID.Sets.TrailingMode[NPC.type] = 3;
            NPCID.Sets.TrailCacheLength[NPC.type] = 8;
        }

        public override void SetDefaults()
        {
            NPC.width = 56;
            NPC.height = 68;
            NPC.damage = 175;
            NPC.defense = 25;
            NPC.lifeMax = 800;
            NPC.HitSound = SoundID.NPCHit41;
            NPC.DeathSound = SoundID.NPCDeath5;
            NPC.knockBackResist = 0.15f;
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

            if (jumpCooldown > 0)
                jumpCooldown--;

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
                state = LumbererState.Idle;
                NPC.velocity.X *= 0.9f;
                return;
            }

            Vector2 toTarget = target.Center - NPC.Center;
            float direction = Math.Sign(toTarget.X);
            if (direction != 0)
                NPC.spriteDirection = (int)direction;

            float speed = 0.8f;
            float jumpPower = 10f;

            NPC.velocity.X = MathHelper.Lerp(NPC.velocity.X, direction * speed, 0.08f);

            float distanceX = toTarget.X;
            float distanceY = toTarget.Y;

            if (distanceY < -40f && Math.Abs(distanceX) < 60f && NPC.collideY && jumpCooldown == 0)
            {
                NPC.velocity.Y = -jumpPower;
                jumpCooldown = 50;
                state = LumbererState.Jumping;
            }

            if (!NPC.collideY)
            {
                state = NPC.velocity.Y < 0 ? LumbererState.Jumping : LumbererState.Falling;
            }
            else
            {
                if (Math.Abs(NPC.velocity.X) > 0.5f)
                    state = LumbererState.Walking;
                else
                    state = LumbererState.Idle;
            }

            NPC.velocity.Y = MathHelper.Clamp(NPC.velocity.Y + 0.2f, -jumpPower, 8f);
            NPC.velocity.X *= 0.985f;
        }

        public override void FindFrame(int frameHeight)
        {
            switch (state)
            {
                case LumbererState.Idle:
                    NPC.frame.Y = 0;
                    break;

                case LumbererState.Walking:
                    NPC.frameCounter += 0.1;
                    if (NPC.frameCounter >= 9) NPC.frameCounter = 0;
                    NPC.frame.Y = ((int)NPC.frameCounter) * frameHeight;
                    break;

                case LumbererState.Jumping:
                    NPC.frame.Y = 10 * frameHeight;
                    break;

                case LumbererState.Falling:
                    NPC.frame.Y = 12 * frameHeight;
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
