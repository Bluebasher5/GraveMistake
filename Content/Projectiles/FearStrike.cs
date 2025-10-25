using GraveMistake.Content.Dusts;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.Animations;
using Terraria.Graphics.CameraModifiers;
using Terraria.ID;
using Terraria.ModLoader;

namespace GraveMistake.Content.Projectiles
{
    public class FearStrike : ModProjectile
    {
        private const int TotalFrames = 5;
        private const int Lifetime = 25;
        private const int TrailLength = 12;

        private int frameTimer;

        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = TotalFrames;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = TrailLength;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
        }

        public override void SetDefaults()
        {
            Projectile.width = 100;
            Projectile.height = 100;
            Projectile.aiStyle = 0;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = Lifetime;
            Projectile.tileCollide = false;
        }

        public override void AI()
        {
            if (Projectile.localAI[0] == 0f)
            {
                Projectile.localAI[0] = 1f;

                Projectile.velocity = Projectile.ai[0] == 0 ? new Vector2(-6f, 6f) : new Vector2(6f, 6f);

                SoundEngine.PlaySound(new SoundStyle("GraveMistake/Assets/Sounds/Slice") { Volume = 0.8f, Pitch = 0.1f }, Projectile.Center);

                Vector2 punchDir = Projectile.ai[0] == 0 ? new Vector2(-1f, 1f) : new Vector2(1f, 1f);
                punchDir.Normalize();
                punchDir *= 20f;
                PunchCameraModifier modifier = new PunchCameraModifier(
                    Projectile.Center,
                    punchDir,
                    2f, 
                    3f,
                    60, 
                    2000f,
                    FullName
                );
                Main.instance.CameraModifiers.Add(modifier);
            }

            Projectile.velocity *= 0.95f;

            frameTimer++;
            int frameDuration = Lifetime / TotalFrames;
            Projectile.frame = frameTimer / frameDuration;
            if (Projectile.frame >= TotalFrames)
                Projectile.Kill();

            Vector2 lineVel = -Projectile.velocity * 3f;
            int lineDust = Dust.NewDust(
                Projectile.position,
                Projectile.width,
                Projectile.height,
                ModContent.DustType<Line>(),
                lineVel.X,
                lineVel.Y,
                100,
                default,
                1.2f
            );
            Main.dust[lineDust].noGravity = true;

            int shineDust = Dust.NewDust(
                Projectile.position,
                Projectile.width,
                Projectile.height,
                ModContent.DustType<Shine>(),
                0f,
                0f,
                100,
                default,
                1f
            );
            Main.dust[shineDust].noGravity = true;

            Projectile.spriteDirection = Projectile.ai[0] == 0 ? 1 : -1;
        }

        public override void OnSpawn(IEntitySource source)
        {
            Vector2 spawnPos = Projectile.Center;

            float horizontalSpeed = Projectile.ai[0] == 0 ? -6f : 6f;
            Vector2 velocity = new Vector2(horizontalSpeed, 10f);

            Projectile.NewProjectile(
                Projectile.GetSource_FromThis(),
                spawnPos,
                velocity,
                ModContent.ProjectileType<FearHitbox>(),
                100,
                0f,
                Main.myPlayer
            );
        }


        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = ModContent.Request<Texture2D>("GraveMistake/Content/Projectiles/FearStrike").Value;
            SpriteEffects effects = Projectile.ai[0] == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            Vector2 origin = new Vector2(tex.Width / 2f, tex.Height / TotalFrames / 2f);

            float progress = frameTimer / (float)Lifetime;

            float endValue = 2.5f;
            float scaleY = 1f + (endValue - 1f) * progress;
            float scaleX = progress < 0.5f ? 1f - 0.15f * (progress / 0.5f) : 0.85f + 0.15f * ((progress - 0.5f) / 0.5f);
            Vector2 scale = new Vector2(scaleX, scaleY) * 3f;

            float fadeInDuration = 0.35f;
            float fadeOutDuration = 0.4f;
            float alpha = 1f;

            if (progress < fadeInDuration)
                alpha = progress / fadeInDuration;
            else if (progress > 1f - fadeOutDuration)
                alpha = (1f - progress) / fadeOutDuration;

            for (int i = 0; i < Projectile.oldPos.Length; i++)
            {
                float tAlpha = alpha * ((float)(Projectile.oldPos.Length - i) / Projectile.oldPos.Length * 0.5f);
                Vector2 drawPos = Projectile.oldPos[i] + Projectile.Size / 2f - Main.screenPosition;
                Main.spriteBatch.Draw(tex, drawPos, new Rectangle(0, Projectile.frame * 100, 100, 100), Color.White * tAlpha, Projectile.rotation, origin, scale, effects, 0f);
            }

            Vector2 mainPos = Projectile.Center - Main.screenPosition;
            Main.spriteBatch.Draw(tex, mainPos, new Rectangle(0, Projectile.frame * 100, 100, 100), Color.White * alpha, Projectile.rotation, origin, scale, effects, 0f);

            return false;
        }
    }
}
