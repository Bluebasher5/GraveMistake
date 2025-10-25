using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ModLoader;

namespace GraveMistake.Content.Dusts
{
    public class Line : ModDust
    {
        private const int TotalLife = 90;
        private const int FadeTime = 15;
        private float spin;

        public override void OnSpawn(Dust dust)
        {
            dust.noGravity = true;
            dust.frame = new Rectangle(0, 0, 128, 128);
            dust.scale = 0.5f;
            dust.rotation = 0f;
            spin = 0f;
            dust.customData = TotalLife;
        }

        public override bool Update(Dust dust)
        {
            dust.position += dust.velocity;
            dust.velocity *= 0.96f;

            if (dust.velocity.LengthSquared() > 0.001f)
                dust.rotation = dust.velocity.ToRotation() + spin;

            dust.scale *= 0.98f;

            int life = (int)dust.customData;
            life--;
            dust.customData = life;

            float alpha = 1f;

            int fadeInTime = 30;
            if (life > TotalLife - fadeInTime)
            {
                alpha = 1f - (life - (TotalLife - fadeInTime)) / (float)fadeInTime;
            }
            else if (life < FadeTime)
            {
                alpha = life / (float)FadeTime;
            }

            if (life <= 0 || dust.scale < 0.01f)
            {
                dust.active = false;
                alpha = 0f;
            }

            Lighting.AddLight(dust.position, 0.3f * dust.scale * alpha, 0.3f * dust.scale * alpha, 0.3f * dust.scale * alpha);
            dust.alpha = (int)(255 * (1 - alpha));

            return false;
        }


        public override bool PreDraw(Dust dust)
        {
            Texture2D texture = ModContent.Request<Texture2D>("GraveMistake/Content/Dusts/Line").Value;
            Vector2 origin = new Vector2(dust.frame.Width / 2f, dust.frame.Height / 2f);
            Vector2 drawPos = dust.position - Main.screenPosition;

            float alpha = 1f - dust.alpha / 255f;
            Color color = Color.White * alpha;

            Main.spriteBatch.Draw(texture, drawPos, dust.frame, color, dust.rotation, origin, dust.scale, SpriteEffects.None, 0f);
            return false;
        }
    }
}
