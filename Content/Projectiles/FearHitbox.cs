using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace GraveMistake.Content.Projectiles
{
    public class FearHitbox : ModProjectile
    {

        public override void SetDefaults()
        {
            Projectile.width = 150;
            Projectile.height = 150;
            Projectile.friendly = false;
            Projectile.hostile = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 30;
            Projectile.Opacity = 0f;
            Projectile.damage = 150;
        }

        public override bool? CanDamage() => true;
        public override bool PreDraw(ref Color lightColor) => false;
    }
}