using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace GraveMistake.Content.Projectiles
{
    public class Sleek : ModProjectile
    {
        private const int TelegraphTime = 60;
        private const int FadeOutTime = 30;
        private const int FadeInTime = 30;

        private bool solidified = false;
        private float startRotation;
        private float targetRotation;
        private float rotationTimer;
        private bool rotationActive;

        public override void SetDefaults()
        {
            Projectile.width = 12;
            Projectile.height = 12;
            Projectile.friendly = false;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = TelegraphTime + FadeOutTime + FadeInTime + 30;
            ProjectileID.Sets.DrawScreenCheckFluff[Projectile.type] = 48000;
        }

        public override void OnSpawn(Terraria.DataStructures.IEntitySource source)
        {
            targetRotation = MathHelper.ToRadians(Projectile.ai[0]);
            if (Projectile.ai[1] != 0)
            {
                rotationActive = true;
                startRotation = MathHelper.ToRadians(Projectile.ai[1]);
                Projectile.rotation = startRotation;
            }
            else
            {
                rotationActive = false;
                Projectile.rotation = targetRotation;
            }

            rotationTimer = 0f;
            Projectile.Opacity = 0.55f;
        }

        public override void AI()
        {
            rotationTimer++;

            if (rotationActive)
            {
                float totalRotation = MathHelper.ToRadians((float)(Projectile.ai[0] - Projectile.ai[1]));
                float rotationDuration = TelegraphTime + FadeInTime;

                float angularSpeed = totalRotation / rotationDuration;

                Projectile.rotation = startRotation + angularSpeed * rotationTimer;
            }

            if (rotationTimer <= FadeInTime)
            {
                Projectile.Opacity = MathHelper.Lerp(0f, 0.75f, rotationTimer / (float)FadeInTime);
            }
            else if (rotationTimer <= FadeInTime + TelegraphTime)
            {
                Projectile.Opacity = 0.75f;
            }
            else if (!solidified)
            {
                SoundEngine.PlaySound(new SoundStyle("GraveMistake/Assets/Sounds/Sleek") { Volume = 0.8f, Pitch = 0.1f }, Projectile.Center);
                Projectile.Opacity = 0.95f;
                solidified = true;
                SpawnLineGlow();
                SpawnHitboxes();
            }
            else if (rotationTimer > FadeInTime + TelegraphTime + 10)
            {
                float fadeProgress = (rotationTimer - (FadeInTime + TelegraphTime + 10)) / (float)FadeOutTime;
                Projectile.Opacity = MathHelper.Lerp(0.95f, 0f, fadeProgress);

                if (rotationActive)
                {
                    float totalRotation = MathHelper.ToRadians((float)(Projectile.ai[0] - Projectile.ai[1]));
                    float rotationDuration = TelegraphTime + FadeInTime;
                    float angularSpeed = totalRotation / rotationDuration;
                    Projectile.rotation += angularSpeed;
                }

                if (fadeProgress >= 1f)
                    Projectile.Kill();
            }
        }
        private void SpawnLineGlow()
        {
            int segments = 30;
            float length = 1600f;
            Vector2 dir = new Vector2(1, 0).RotatedBy(Projectile.rotation);
            Vector2 start = Projectile.Center - dir * (length / 2f);
            int dustType = ModContent.DustType<Content.Dusts.Line>();

            for (int i = 0; i < segments; i++)
            {
                Vector2 pos = start + dir * (length / segments * i);
                Vector2 velForward = dir * Main.rand.NextFloat(4f, 12f);
                Vector2 velBackward = -dir * Main.rand.NextFloat(4f, 12f);

                int d1 = Dust.NewDust(pos, 0, 0, dustType, velForward.X, velForward.Y);
                Main.dust[d1].scale = Main.rand.NextFloat(0.5f, 0.8f);
                Main.dust[d1].fadeIn = 1f;
                Main.dust[d1].noGravity = true;

                int d2 = Dust.NewDust(pos, 0, 0, dustType, velBackward.X, velBackward.Y);
                Main.dust[d2].scale = Main.rand.NextFloat(0.5f, 0.8f);
                Main.dust[d2].fadeIn = 1f;
                Main.dust[d2].noGravity = true;
            }
        }

        private void SpawnHitboxes()
        {
            int segments = 26;
            float length = 1600f;
            Vector2 start = Projectile.Center - new Vector2(length / 2f, 0f).RotatedBy(Projectile.rotation);
            Vector2 dir = new Vector2(1, 0).RotatedBy(Projectile.rotation);

            for (int i = 0; i < segments; i++)
            {
                Vector2 pos = start + dir * (length / segments * i);
                Projectile.NewProjectile(
                    Projectile.GetSource_FromThis(),
                    pos,
                    Vector2.Zero,
                    ModContent.ProjectileType<SleekHitbox>(),
                    50,
                    0f,
                    Main.myPlayer
                );
            }
        }

        public override bool? CanDamage() => false;

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = ModContent.Request<Texture2D>(Texture).Value;
            Vector2 origin = new Vector2(tex.Width / 2f, tex.Height / 2f);
            Vector2 drawPos = Projectile.Center - Main.screenPosition;
            Color color = Color.White * Projectile.Opacity;
            Main.spriteBatch.Draw(tex, drawPos, null, color, Projectile.rotation, origin, 1f, SpriteEffects.None, 0f);
            return false;
        }
    }
}
