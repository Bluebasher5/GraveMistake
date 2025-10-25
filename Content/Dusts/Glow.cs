using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ModLoader;

namespace GraveMistake.Content.Dusts
{
    public class Glow : ModDust
    {
        private const int FadeInTime = 20;
        private const int FadeOutTime = 30;
        private const int TotalLife = 60;

        public override void OnSpawn(Dust dust)
        {
            dust.noGravity = true;
            dust.frame = new Rectangle(0, 0, 128, 128);
            dust.rotation = 0f;
            dust.customData = TotalLife;
            dust.alpha = 255;
        }

        public override bool Update(Dust dust)
        {
            dust.position += dust.velocity;
            dust.velocity *= 0.96f;

            int life = (int)dust.customData;
            life--;
            dust.customData = life;

            float alpha = 1f;

            int age = TotalLife - life;

            if (age < FadeInTime)
                alpha = age / (float)FadeInTime;
            else if (life < FadeOutTime)
                alpha = life / (float)FadeOutTime;

            if (life <= 0)
            {
                dust.active = false;
                alpha = 0f;
            }

            Lighting.AddLight(dust.position, 0.1f * alpha, 0.1f * alpha, 0.1f * alpha);

            dust.alpha = (int)(255 * (1 - alpha));
            return false;
        }

        public override bool PreDraw(Dust dust)
        {
            Texture2D texture = ModContent.Request<Texture2D>("GraveMistake/Content/Dusts/Glow").Value;
            Vector2 origin = new Vector2(dust.frame.Width / 2f, dust.frame.Height / 2f);
            Vector2 drawPos = dust.position - Main.screenPosition;

            float alpha = 1f - dust.alpha / 255f;
            Color color = Color.White * alpha;

            Main.spriteBatch.Draw(texture, drawPos, dust.frame, color, dust.rotation, origin, dust.scale, SpriteEffects.None, 0f);
            return false;
        }
    }
}
