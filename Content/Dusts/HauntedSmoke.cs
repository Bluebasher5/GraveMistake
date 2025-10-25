using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ModLoader;

namespace GraveMistake.Content.Dusts
{
    public class HauntedSmoke : ModDust
    {
        private const int TotalLife = 90;
        private const int FadeTime = 15;

        private float spin;
        private Texture2D texture;

        public override void OnSpawn(Dust dust)
        {
            // also never used this but I'll leave it here for fun?
            dust.noGravity = true;
            dust.frame = new Rectangle(0, 0, 512, 512);
            dust.scale = 0.6f;
            dust.rotation = Main.rand.NextFloat(MathHelper.TwoPi);
            spin = Main.rand.NextFloat(-0.15f, 0.15f);
            dust.customData = TotalLife;

            int choice = Main.rand.Next(1, 6);
            texture = ModContent.Request<Texture2D>($"GraveMistake/Content/Dusts/Smoke{choice}").Value;
        }

        public override bool Update(Dust dust)
        {
            dust.position += dust.velocity;
            dust.rotation += spin;
            spin *= 0.96f;
            dust.velocity *= 0.96f;

            int life = (int)dust.customData;
            life--;
            dust.customData = life;

            float alpha = 1f;
            if (life < FadeTime)
                alpha = life / (float)FadeTime;

            if (life <= 0)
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
            if (texture == null)
                texture = ModContent.Request<Texture2D>("GraveMistake/Content/Dusts/Smoke1").Value;

            Vector2 origin = new Vector2(dust.frame.Width / 2f, dust.frame.Height / 2f);
            Vector2 drawPos = dust.position - Main.screenPosition;

            float alpha = 1f - dust.alpha / 255f;
            Color color = Color.White * alpha;

            Main.spriteBatch.Draw(texture, drawPos, dust.frame, color, dust.rotation, origin, dust.scale, SpriteEffects.None, 0f);
            return false;
        }
    }
}
