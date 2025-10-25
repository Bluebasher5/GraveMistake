using GraveMistake.Common.Systems;
using GraveMistake.Content.Dusts;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace GraveMistake.Content.NPCs
{
    public class CallOfTheDamned : ModNPC
    {
        private int lastLife;
        private Vector2 targetPosition;
        private bool reachedTarget = false;
        private int wispTimer = 0;
        bool upgradedYet = false;

        public override void SetDefaults()
        {
            NPC.width = 30;
            NPC.height = 50;
            NPC.damage = 0;
            NPC.defense = 50;
            NPC.lifeMax = 500;
            NPC.friendly = true;
            NPC.noGravity = true;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.dontCountMe = true;
            NPC.HitSound = SoundID.Shatter;
            NPC.DeathSound = SoundID.Shatter;
        }

        // no clue why disabling regen is this hard.
        public override void UpdateLifeRegen(ref int damage)
        {
            NPC.lifeRegen -= NPC.lifeRegen;
            NPC.lifeRegenCount = 0;
        }
        public override void PostAI()
        {
            NPC.lifeRegen = 0;
            NPC.lifeRegenCount = 0;
        }

        public override void AI()
        {
            NPC.lifeRegen -= NPC.lifeRegen;
            NPC.lifeRegenCount = 0;

            // and even after all that it didnt work?
            // its fine i never wanted it to not regenerate anyway ):

            if (NPC.life < lastLife)
            {
                Projectile.NewProjectile(
                    NPC.GetSource_FromThis(),
                    NPC.Center,
                    Vector2.Zero,
                    ModContent.ProjectileType<Projectiles.HauntedHitbox>(),
                    2500,
                    5f,
                    Main.myPlayer
                );

                float radius = 1000f;
                float force = 30f;

                for (int i = 0; i < Main.maxNPCs; i++)
                {
                    NPC other = Main.npc[i];
                    if (other.active && other != NPC)
                    {
                        float dist = Vector2.Distance(NPC.Center, other.Center);
                        if (dist < radius)
                        {
                            Vector2 dir = Vector2.Normalize(other.Center - NPC.Center);
                            float strength = 1f - (dist / radius);
                            other.velocity += dir * force * strength;
                        }
                    }
                }

                for (int i = 0; i < Main.maxProjectiles; i++)
                {
                    Projectile proj = Main.projectile[i];
                    if (proj.active && proj.type != ModContent.ProjectileType<Projectiles.HauntedHitbox>() && proj.type != ModContent.ProjectileType<Projectiles.HauntedBlast>())
                    {
                        float dist = Vector2.Distance(NPC.Center, proj.Center);
                        if (dist < radius)
                        {
                            Vector2 dir = Vector2.Normalize(proj.Center - NPC.Center);
                            float strength = 1f - (dist / radius);
                            proj.velocity += dir * force * strength;
                        }
                    }
                }
            }

            lastLife = NPC.life;

            if (Main.time <= 60 && Main.dayTime && upgradedYet == false)
            {
                upgradedYet = true;
                HauntedWorldSystem.HauntedStage += 1;
                NPC.life = 0;
                NPC.checkDead();
            }

            if (HauntedWorldSystem.Haunted == false)
            {
                NPC.life = 0;
                NPC.checkDead();
            }

            if (!reachedTarget)
            {
                if (targetPosition == Vector2.Zero)
                    targetPosition = NPC.position - new Vector2(0, 64f);

                NPC.position = Vector2.Lerp(NPC.position, targetPosition, 0.05f);

                if (Vector2.Distance(NPC.position, targetPosition) < 1f)
                    reachedTarget = true;
            }

            if (Main.rand.NextBool(2))
            {
                int dustIndex = Dust.NewDust(NPC.Center - new Vector2(4f), 0, 0, ModContent.DustType<HauntedGlow>(), 0f, 0f, 0, default, 1.2f);
                Main.dust[dustIndex].velocity *= 0.1f;
                Main.dust[dustIndex].noGravity = true;
            }

            wispTimer++;
            if (wispTimer >= 180)
            {
                wispTimer = 0;
                int wisps = Main.rand.Next(3, 7);
                for (int i = 0; i < wisps; i++)
                {
                    Vector2 spawnPos = NPC.Center + new Vector2(Main.rand.NextFloat(-12f, 12f), Main.rand.NextFloat(-12f, 0f));
                    int dustIndex = Dust.NewDust(spawnPos, 0, 0, ModContent.DustType<HauntedWisp>(), Main.rand.NextFloat(-1.5f, 1.5f), Main.rand.NextFloat(-1.5f, -3.5f), 0, default, Main.rand.NextFloat(0.8f, 1.2f));
                    Main.dust[dustIndex].noGravity = true;
                }
            }
        }

        public override bool? CanBeHitByItem(Player player, Terraria.Item item) => false;

        public override bool? CanBeHitByProjectile(Projectile projectile)
        {
            if (projectile.friendly && projectile.owner >= 0 && projectile.owner < Main.maxPlayers)
                return false;

            return null;
        }


        public override void OnHitByItem(Player player, Terraria.Item item, NPC.HitInfo hit, int damageDone)
        {
            Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, Vector2.Zero, ModContent.ProjectileType<Projectiles.HauntedHitbox>(), 0, 0, player.whoAmI);
        }

        public override void OnHitByProjectile(Projectile projectile, NPC.HitInfo hit, int damageDone)
        {
            Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, Vector2.Zero, ModContent.ProjectileType<Projectiles.HauntedHitbox>(), 0, 0, projectile.owner);
        }

        public override bool CheckActive() => false;

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D tex = ModContent.Request<Texture2D>("GraveMistake/Content/NPCs/CallOfTheDamned").Value;
            Vector2 origin = tex.Size() / 2f;
            float pulse = (float)(Math.Sin(Main.GlobalTimeWrappedHourly * 4f) * 0.25f + 0.75f);
            Color color = Color.White * 0.6f * pulse;

            spriteBatch.Draw(tex, NPC.Center - screenPos, null, color, NPC.rotation, origin, NPC.scale, SpriteEffects.None, 0f);

            Vector2 jitter = new Vector2(Main.rand.NextFloat(-2f, 2f), Main.rand.NextFloat(-2f, 2f)) * 1.5f;
            Vector2 miragePos = NPC.Center - screenPos + jitter;
            float mirageScale = NPC.scale * 1.05f;
            Color mirageColor = Color.White * 0.25f;
            spriteBatch.Draw(tex, miragePos, null, mirageColor, NPC.rotation, origin, mirageScale, SpriteEffects.None, 0f);

            Vector2 jitter2 = new Vector2(Main.rand.NextFloat(-1f, 1f), Main.rand.NextFloat(-1f, 1f)) * 1.2f;
            Vector2 miragePos2 = NPC.Center - screenPos + jitter2;
            float mirageScale2 = NPC.scale * 0.9f;
            Color mirageColor2 = Color.White * 0.2f;
            spriteBatch.Draw(tex, miragePos2, null, mirageColor2, NPC.rotation, origin, mirageScale2, SpriteEffects.None, 0f);

            return false;
        }
    }
}
