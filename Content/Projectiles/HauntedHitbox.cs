using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace GraveMistake.Content.Projectiles
{
    public class HauntedHitbox : ModProjectile
    {

        public override void SetDefaults()
        {
            Projectile.width = 500;
            Projectile.height = 500;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 10;
            Projectile.Opacity = 0f;
            Projectile.damage = 500;
            Projectile.knockBack = 15;
        }

        public override void OnSpawn(IEntitySource source)
        {
            Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<HauntedBlast>(), 0, 0, Projectile.owner);
            SoundEngine.PlaySound(new SoundStyle("GraveMistake/Assets/Sounds/CrystalBlast") { Volume = 0.8f, Pitch = 0.1f }, Projectile.Center);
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