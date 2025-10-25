using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace GraveMistake.Content.Projectiles
{
    public class HauntedBlast : ModProjectile
    {
        private const int FadeInTime = 15;
        private const int GrowTime = 90;
        private const int FadeOutTime = 60;

        private float timer;

        public override void SetDefaults()
        {
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = GrowTime;
            Projectile.scale = 0.1f;
            Projectile.Opacity = 0f;
            ProjectileID.Sets.DrawScreenCheckFluff[Projectile.type] = 4800;
        }

        public override void AI()
        {
            timer++;

            float growProgress = MathHelper.Clamp(timer / GrowTime, 0f, 1f);
            Projectile.scale = MathHelper.Lerp(0.1f, 15f, growProgress);

            if (timer <= FadeInTime)
            {
                float fadeInProgress = timer / FadeInTime;
                Projectile.Opacity = fadeInProgress;
            }
            else if (timer >= GrowTime - FadeOutTime)
            {
                float fadeOutProgress = (timer - (GrowTime - FadeOutTime)) / FadeOutTime;
                Projectile.Opacity = MathHelper.Lerp(1f, 0f, fadeOutProgress);
            }
            else
            {
                Projectile.Opacity = 1f;
            }

            Lighting.AddLight(Projectile.Center, 0.5f * Projectile.Opacity, 0.5f * Projectile.Opacity, 0.5f * Projectile.Opacity);

            if (timer >= GrowTime)
                Projectile.Kill();
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = ModContent.Request<Texture2D>(Texture).Value;
            Vector2 drawPos = Projectile.Center - Main.screenPosition;
            Vector2 origin = new Vector2(tex.Width / 2f, tex.Height / 2f);
            Color color = Color.White * Projectile.Opacity;
            Main.spriteBatch.Draw(tex, drawPos, null, color, 0f, origin, Projectile.scale, SpriteEffects.None, 0f);
            return false;
        }
    }
}
