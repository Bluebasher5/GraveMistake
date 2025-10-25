using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ModLoader;

namespace GraveMistake.Content.Dusts
{
    public class GlowGlint : ModDust
    {
        public override void OnSpawn(Dust dust)
        {
            dust.noGravity = true;
            dust.frame = new Rectangle(0, 0, 512, 512);
            dust.scale = 0.75f;
            dust.rotation = Main.rand.NextFloat(MathHelper.TwoPi);
            dust.customData = 0.1f;
        }

        public override bool Update(Dust dust)
        {
            dust.rotation += (float)dust.customData;
            dust.customData = (float)dust.customData * 0.96f;
            dust.scale *= 0.97f;

            float fade = 1f;
            if (dust.scale < 0.05f)
            {
                dust.active = false;
                fade = 0f;
            }
            else if (dust.scale < 0.05f * 30)
            {
                fade = dust.scale / 0.05f / 30f;
            }

            Lighting.AddLight(dust.position, 0.5f * fade, 0.5f * fade, 0.5f * fade);

            return false;
        }

        public override bool PreDraw(Dust dust)
        {
            Texture2D tex = ModContent.Request<Texture2D>("GraveMistake/Content/Dusts/GlowGlint").Value;
            Vector2 origin = new Vector2(dust.frame.Width / 2f, dust.frame.Height / 2f);
            Vector2 pos = dust.position - Main.screenPosition;
            Main.spriteBatch.Draw(tex, pos, dust.frame, Color.White * dust.scale, dust.rotation, origin, dust.scale, SpriteEffects.None, 0f);
            return false;
        }
    }
}
