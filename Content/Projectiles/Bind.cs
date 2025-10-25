using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace GraveMistake.Content.Projectiles
{
    public class Bind : ModProjectile
    {
        bool exploded;

        public override void SetDefaults()
        {
            Projectile.width = 32;
            Projectile.height = 32;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 30 + 60 + 45;
            Projectile.scale = 0.1f;
            Projectile.alpha = 255;
        }

        public override void AI()
        {
            int fadeInDuration = 30;
            int midPhaseDuration = 60;
            int fadeOutDuration = 45;
            int totalLifetime = fadeInDuration + midPhaseDuration + fadeOutDuration;
            float age = totalLifetime - Projectile.timeLeft;

            if (age < fadeInDuration)
            {
                float p = age / fadeInDuration;
                Projectile.alpha = (int)MathHelper.Lerp(255, 191, p);
                Projectile.scale = MathHelper.Lerp(0.95f, 1f, p);
            }
            else if (age < fadeInDuration + midPhaseDuration)
            {
                float p = (age - fadeInDuration) / midPhaseDuration;
                Projectile.alpha = (int)MathHelper.Lerp(191, 64, p);
                Projectile.scale = MathHelper.Lerp(1f, 1.05f, p);
            }
            else if (age < totalLifetime)
            {
                float p = (age - fadeInDuration - midPhaseDuration) / fadeOutDuration;
                Projectile.alpha = (int)MathHelper.Lerp(64, 255, p);
                float easedP = 1f - (float)Math.Pow(1f - p, 3f);
                Projectile.scale = MathHelper.Lerp(1.1f, 1.5f, easedP);

                if (!exploded)
                {
                    exploded = true;
                    if (Main.myPlayer == Projectile.owner)
                        Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<BoundBlast>(), 0, 0, Projectile.owner);
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<BindHitbox>(), 50, 50, Projectile.owner);
                    for (int i = 0; i < 40; i++)
                    {
                        float angle = MathHelper.TwoPi * i / 40f;
                        Vector2 dir = angle.ToRotationVector2();
                        int shine = ModContent.DustType<Content.Dusts.Shine>();
                        int line = ModContent.DustType<Content.Dusts.Line>();
                        Dust.NewDustPerfect(Projectile.Center, shine, dir * Main.rand.NextFloat(4f, 8f));
                        Dust.NewDustPerfect(Projectile.Center, line, dir * Main.rand.NextFloat(6f, 10f));
                        Dust.NewDustPerfect(Projectile.Center, shine, dir * Main.rand.NextFloat(12f, 14f));
                        Dust.NewDustPerfect(Projectile.Center, line, dir * Main.rand.NextFloat(14f, 18f));
                    }
                }
            }
            else Projectile.Kill();

            float lightIntensity = (255 - Projectile.alpha) / 255f * 0.6f;
            Lighting.AddLight(Projectile.Center, 0.8f * lightIntensity, 0.6f * lightIntensity, 1.0f * lightIntensity);

            Projectile.velocity = Vector2.Zero;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value;
            Vector2 drawPos = Projectile.Center - Main.screenPosition;
            Color color = Color.White * ((255 - Projectile.alpha) / 255f);
            Main.EntitySpriteDraw(texture, drawPos, null, color, Projectile.rotation, texture.Size() / 2f, Projectile.scale, SpriteEffects.None);
            return false;
        }
    }
}
