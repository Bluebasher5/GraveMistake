using GraveMistake.Content.Tiles;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.ModLoader;

namespace GraveMistake.Content.Dusts
{
    public class HauntedWisp : ModDust
    {
        // no clue why these lovable little guys are so detailed for a background effect, but I love them!
        private const int TotalLife = 2400;
        private const float PassiveDrift = 0.07f;
        private const float PanicStrength = 0.45f;
        private const float PlayerDetectRange = 120f;

        private const float VerticalLift = -0.05f;

        private const int CrystalAttractRangeTiles = 15;
        private const float CrystalPullStrength = 0.20f;
        private const float CrystalPullDecay = 1f / 60f;

        private const float SwarmRange = 50f;
        private const int SwarmCountNeeded = 5;

        public override void OnSpawn(Dust dust)
        {
            dust.noGravity = true;
            dust.alpha = 255;
            dust.scale = Main.rand.NextFloat(0.7f, 1.1f);

            dust.customData = new Vector2(0f, 1f);

            dust.velocity = Main.rand.NextVector2Circular(0.4f, 0.4f);

            dust.color = new Color(
                Main.rand.Next(160, 210),
                Main.rand.Next(120, 180),
                Main.rand.Next(220, 255)
            );
        }

        public override bool Update(Dust dust)
        {
            Vector2 data = dust.customData is Vector2 v ? v : Vector2.Zero;
            float life = data.X;
            float pullFactor = data.Y;

            life++;
            if (life >= TotalLife)
            {
                dust.active = false;
                return false;
            }

            float fade = life < 20f ? life / 20f :
                        1f - (life - (TotalLife - 30f)) / 30f;
            fade = Math.Clamp(fade, 0f, 1f);
            dust.alpha = (int)MathHelper.Lerp(255, 0, fade);

            Player player = Main.player[Player.FindClosest(dust.position, 1, 1)];
            float distPlayer = Vector2.Distance(player.Center, dust.position);
            bool panicking = distPlayer < PlayerDetectRange;

            Vector2 drift = Vector2.Zero;

            if (!panicking)
            {
                float speedVariation = 0.7f + Main.rand.NextFloat() * 0.3f;

                drift += new Vector2(
                    MathF.Sin(life * 0.035f * speedVariation + dust.dustIndex) * PassiveDrift,
                    MathF.Cos(life * 0.043f * speedVariation - dust.dustIndex) * PassiveDrift
                );

                drift.Y += VerticalLift;
            }

            bool nearCrystal = false;
            Point tilePos = dust.position.ToTileCoordinates();
            int range = CrystalAttractRangeTiles;

            for (int x = -range; x <= range; x++)
                for (int y = -range; y <= range; y++)
                {
                    var tile = Framing.GetTileSafely(tilePos.X + x, tilePos.Y + y);

                    if (tile.HasTile &&
                        tile.TileType == ModContent.TileType<HauntedCrystal>())
                    {
                        nearCrystal = true;

                        Vector2 crystalPos = new Vector2(tilePos.X + x, tilePos.Y + y) * 16f + new Vector2(8f);
                        Vector2 toCrystal = crystalPos - dust.position;
                        float dist = toCrystal.Length();

                        if (dist < range * 16f)
                        {
                            toCrystal.Normalize();
                            float distScale = 1f - (dist / (range * 16f));
                            drift += toCrystal * CrystalPullStrength * distScale * pullFactor;
                        }
                    }
                }


            if (nearCrystal)
                pullFactor = Math.Max(pullFactor - CrystalPullDecay, 0f);
            else
                pullFactor = Math.Min(pullFactor + CrystalPullDecay * 0.5f, 1f);

            if (panicking)
            {
                Vector2 away = dust.position - player.Center;
                away.Normalize();
                drift += away * PanicStrength;

                if (Main.rand.NextBool(3))
                    drift += Main.rand.NextVector2Circular(0.8f, 0.8f);

                if (Main.rand.NextBool(4))
                    dust.scale *= Main.rand.NextFloat(0.92f, 1.08f);
            }

            dust.customData = new Vector2(life, pullFactor);

            dust.velocity += drift;
            dust.velocity *= 0.94f;
            dust.position += dust.velocity;

            Lighting.AddLight(
                dust.position,
                0.25f * fade,
                0.12f * fade,
                0.45f * fade
            );

            return false;
        }

        public override bool PreDraw(Dust dust)
        {
            Texture2D tex = ModContent.Request<Texture2D>(
                "GraveMistake/Content/Dusts/HauntedWisp").Value;

            Vector2 origin = tex.Size() / 2f;
            float a = 1f - dust.alpha / 255f;

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred,
                BlendState.Additive, SamplerState.LinearClamp,
                DepthStencilState.None, RasterizerState.CullCounterClockwise,
                null, Main.GameViewMatrix.TransformationMatrix);

            bool panicking =
                Vector2.Distance(dust.position,
                Main.player[Main.myPlayer].Center) < PlayerDetectRange;

            float pulseSpeed = panicking ? 10f : 4f;
            float pulse = (float)(Math.Sin(Main.GlobalTimeWrappedHourly * pulseSpeed +
                                           dust.dustIndex) * 0.2f + 0.8f);

            Main.spriteBatch.Draw(
                tex,
                dust.position - Main.screenPosition,
                null,
                dust.color * a * pulse,
                0f,
                origin,
                dust.scale,
                SpriteEffects.None,
                0f
            );

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred,
                BlendState.AlphaBlend, SamplerState.LinearClamp,
                DepthStencilState.None,
                RasterizerState.CullCounterClockwise,
                null, Main.GameViewMatrix.TransformationMatrix);

            return false;
        }
    }
}
