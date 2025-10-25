using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace GraveMistake.Content.Projectiles
{
    public class BindHitbox : ModProjectile
    {

        public override void SetDefaults()
        {
            Projectile.width = 450;
            Projectile.height = 450;
            Projectile.friendly = false;
            Projectile.hostile = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 10;
            Projectile.Opacity = 0f;
            Projectile.damage = 500;
        }

        public override void OnSpawn(IEntitySource source)
        {
            SoundEngine.PlaySound(new SoundStyle("GraveMistake/Assets/Sounds/BindBlast") { Volume = 0.8f, Pitch = 0.1f }, Projectile.Center);
            base.OnSpawn(source);
        }
        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, 0.3f, 0.3f, 0.3f);
        }

        public override bool? CanDamage() => true;
        public override bool PreDraw(ref Color lightColor) => false;
    }
}