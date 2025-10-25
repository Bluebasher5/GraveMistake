using GraveMistake.Content.Dusts;
using GraveMistake.Content.Projectiles;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Drawing;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Color = Microsoft.Xna.Framework.Color;

namespace GraveMistake.Content.NPCs
{
    [AutoloadBossHead]
    public class TheFearOfTheDark : ModNPC
    {
        private enum BossPhase { Phase1, Phase2 }
        private enum BossMode { Idle, Attacking }

        private BossPhase currentPhase = BossPhase.Phase1;
        private BossMode currentMode = BossMode.Idle;

        private int stateTimer = 0;
        private float rotationOffset = 0f;

        private int currentAttack = -1;

        private int attack3Step = 0;
        private Vector2 attack3TargetPos;

        private int attack3RepeatCount = 0;
        private int attack3TargetRepeats = 0;
        private float attack3SliceDirection = 0f;


        private int attack6Step = 0;
        private const int attack6WarningDelay = 60;

        private Vector2 attack6LeftPos;
        private Vector2 attack6RightPos;

        private int attackP1_10Step = 0;

        public static Vector2 FollowOffset = new Vector2(0f, -250f);

        private int boundBlastTimer = 0;
        private int boundBlastCount = 0;
        private const int BoundBlastTotal = 10;
        private const int BoundBlastDuration = 60;

        public override void SetStaticDefaults()
        {
            NPCID.Sets.TrailingMode[NPC.type] = 3;
            NPCID.Sets.TrailCacheLength[NPC.type] = 24;
        }

        public override void SetDefaults()
        {
            NPC.width = 240;
            NPC.height = 200;
            NPC.damage = 80;
            NPC.defense = 20;
            NPC.lifeMax = 20000;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.knockBackResist = 0f;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.boss = true;
            NPC.aiStyle = -1;

            if (!Main.dedServ)
            {
                Music = MusicLoader.GetMusicSlot(Mod, "Assets/Music/TheHunting1");
            }
        }

        public override void OnSpawn(IEntitySource source)
        {
            NPC.ai[3] = 0f;
            NPC.localAI[0] = 0f;
            NPC.localAI[1] = 0f;

            currentPhase = BossPhase.Phase1;
            currentMode = BossMode.Idle;
            currentAttack = -1;
            stateTimer = 0;
            rotationOffset = 0f;

            int gruntIndex = Main.rand.Next(1, 6);
            string soundPath = $"GraveMistake/Assets/Sounds/Grunt{gruntIndex}";
            SoundEngine.PlaySound(new SoundStyle(soundPath), NPC.Center);
        }

        public override void AI()
        {
            if (boundBlastCount < BoundBlastTotal)
            {
                boundBlastTimer++;

                int interval = BoundBlastDuration / BoundBlastTotal;
                if (boundBlastTimer >= interval)
                {
                    Vector2 spawnPos = NPC.Center;
                    Projectile.NewProjectile(
                        NPC.GetSource_FromThis(),
                        spawnPos,
                        Vector2.Zero,
                        ModContent.ProjectileType<BoundBlast>(),
                        0,
                        0f,
                        Main.myPlayer
                    );

                    boundBlastTimer = 0;
                    boundBlastCount++;
                }
            }

            Player player = Main.player[NPC.target];
            if (!player.active || player.dead)
            {
                NPC.TargetClosest(false);
                player = Main.player[NPC.target];
                if (!player.active || player.dead)
                {
                    NPC.velocity = new Vector2(0f, -10f);
                    if (NPC.timeLeft > 10)
                        NPC.timeLeft = 10;
                    return;
                }
            }

            Vector2 target = player.Center + FollowOffset;
            Vector2 toTarget = target - NPC.Center;
            float distance = toTarget.Length();
            float desiredSpeed = MathHelper.Clamp(distance * 0.08f, 2f, 12f);
            Vector2 desiredVel = distance > 2f ? Vector2.Normalize(toTarget) * desiredSpeed : Vector2.Zero;
            float smoothing = 0.08f;
            NPC.velocity = Vector2.Lerp(NPC.velocity, desiredVel, smoothing);

            float maxTilt = MathHelper.ToRadians(15f);

            float baseRotation = MathHelper.Clamp(NPC.velocity.X * 0.04f, -maxTilt, maxTilt);

            NPC.rotation = baseRotation + rotationOffset;

            if (NPC.velocity.LengthSquared() < 0.01f)
            {
                NPC.rotation = MathHelper.Lerp(NPC.rotation, rotationOffset, 0.06f);
            }

            if (NPC.life < NPC.lifeMax / 2 && currentPhase == BossPhase.Phase1)
            {
                currentPhase = BossPhase.Phase2;
                currentMode = BossMode.Idle;
                stateTimer = 0;
                currentAttack = -1;
            }

            stateTimer++;

            switch (currentMode)
            {
                case BossMode.Idle:
                    HandleIdleState();
                    break;

                case BossMode.Attacking:
                    HandleAttackingState(player);
                    break;
            }
        }

        private void HandleIdleState()
        {
            int idleDelay = (currentPhase == BossPhase.Phase1) ? 60 : 45;
            if (stateTimer > idleDelay)
            {
                currentAttack = Main.rand.Next(1, 11);
                stateTimer = 0;
                rotationOffset = 0f;
                currentMode = BossMode.Attacking;
            }
        }

        private void HandleAttackingState(Player player)
        {
            if (currentPhase == BossPhase.Phase1)
                DoPhase1Attack(player);
            else
                DoPhase2Attack(player);
        }

        private void DoPhase1Attack(Player player)
        {
            switch (currentAttack)
            {
                case 1: Attack_P1_1(player); break;
                case 2: Attack_P1_2(player); break;
                case 3: Attack_P1_3(player); break;
                case 4: Attack_P1_4(player); break;
                case 5: Attack_P1_5(player); break;
                case 6: Attack_P1_6(player); break;
                case 7: Attack_P1_7(player); break;
                case 8: Attack_P1_8(player); break;
                case 9: Attack_P1_9(player); break;
                case 10: Attack_P1_10(player); break;
                default: EndAttack(); break;
            }
        }

        private void DoPhase2Attack(Player player)
        {
            switch (currentAttack)
            {
                case 1: Attack_P2_1(player); break;
                case 2: Attack_P2_2(player); break;
                case 3: Attack_P2_3(player); break;
                case 4: Attack_P2_4(player); break;
                case 5: Attack_P2_5(player); break;
                case 6: Attack_P2_6(player); break;
                case 7: Attack_P2_7(player); break;
                case 8: Attack_P2_8(player); break;
                case 9: Attack_P2_9(player); break;
                case 10: Attack_P2_10(player); break;
                default: EndAttack(); break;
            }
        }

        private void EndAttack()
        {
            currentMode = BossMode.Idle;
            stateTimer = 0;
            rotationOffset = 0f;
            currentAttack = -1;
        }

        private void Attack_P1_1(Player player)
        {
            switch (attack3Step)
            {
                case 0: 
                    attack3TargetRepeats = Main.rand.Next(3, 6); 
                    attack3RepeatCount = 0;
                    attack3Step++;
                    stateTimer = 0;
                    break;

                case 1: 
                    if (stateTimer == 1)
                    {
                        bool goLeft = Main.rand.NextBool();
                        attack3TargetPos = NPC.Center + new Vector2(goLeft ? -200f : 200f, 100f);

                        attack3SliceDirection = goLeft ? -1f : 1f;

                        int glintDust = ModContent.DustType<Glint>();
                        int glowDust = ModContent.DustType<Glow>();
                        Dust.NewDustPerfect(attack3TargetPos, glintDust, Vector2.Zero);
                        Dust.NewDustPerfect(attack3TargetPos, glowDust, Vector2.Zero, 0, Color.White, 0.8f);
                    }

                    if (stateTimer > 20)
                    {
                        attack3Step++;
                        stateTimer = 0;
                    }
                    break;

                case 2:
                    if (stateTimer == 1)
                    {
                        int gruntIndex = Main.rand.Next(1, 6);
                        string soundPath = $"GraveMistake/Assets/Sounds/Grunt{gruntIndex}";
                        SoundEngine.PlaySound(new SoundStyle(soundPath), NPC.Center);

                        int fsType = ModContent.ProjectileType<FearStrike>();
                        float ai0 = attack3TargetPos.X > NPC.Center.X ? 0f : 1f;
                        Projectile.NewProjectile(NPC.GetSource_FromAI(), attack3TargetPos, Vector2.Zero, fsType, 0, 0f, Main.myPlayer, ai0);

                        NPC.velocity += new Vector2(attack3SliceDirection * 15f, 0f);
                    }

                    if (stateTimer > 15) 
                    {
                        attack3RepeatCount++;
                        if (attack3RepeatCount < attack3TargetRepeats)
                        {
                            attack3Step = 1;
                            stateTimer = 0;
                        }
                        else
                        {
                            attack3Step = 0;
                            attack3RepeatCount = 0;
                            attack3TargetRepeats = 0;
                            EndAttack();
                        }
                    }
                    break;
            }
        }

        private void Attack_P1_2(Player player)
        {
            if (stateTimer == 1)
            {
                Vector2 spawnCenter = player.Center;
                int sleekType = ModContent.ProjectileType<Sleek>();
                int damage = 50;
                float knockback = 0f;

                for (int i = 0; i < 8; i++)
                {
                    float angle = i * 45f;
                    Projectile.NewProjectile(
                        NPC.GetSource_FromAI(),
                        spawnCenter,
                        Vector2.Zero,
                        sleekType,
                        damage,
                        knockback,
                        Main.myPlayer,
                        angle, 
                        0   
                    );
                }

                int gruntIndex = Main.rand.Next(1, 6);
                string soundPath = $"GraveMistake/Assets/Sounds/Grunt{gruntIndex}";
                SoundEngine.PlaySound(new SoundStyle(soundPath), NPC.Center);
            }
            if (stateTimer > 45)
                EndAttack();
        }

        private void Attack_P1_3(Player player)
        {
            if (stateTimer == 1)
            {
                Vector2 playerCenter = player.Center;
                int sleekType = ModContent.ProjectileType<Sleek>();
                int damage = 50;
                float knockback = 0f;

                float rowSpacing = 150f;
                int repeatCount = 10;

                for (int i = 0; i < repeatCount; i++)
                {
                    Vector2 spawnPosDown = playerCenter + new Vector2(0f, i * rowSpacing);
                    Projectile.NewProjectile(NPC.GetSource_FromAI(),
                        spawnPosDown,
                        Vector2.Zero,
                        sleekType,
                        damage,
                        knockback,
                        Main.myPlayer,
                        0f,
                        0f);

                    Vector2 spawnPosUp = playerCenter - new Vector2(0f, i * rowSpacing);
                    Projectile.NewProjectile(NPC.GetSource_FromAI(),
                        spawnPosUp,
                        Vector2.Zero,
                        sleekType,
                        damage,
                        knockback,
                        Main.myPlayer,
                        0f,
                        0f);
                }

                int gruntIndex = Main.rand.Next(1, 6);
                SoundEngine.PlaySound(new SoundStyle($"GraveMistake/Assets/Sounds/Grunt{gruntIndex}"), NPC.Center);
            }

            if (stateTimer > 40)
                EndAttack();
        }

        private void Attack_P1_4(Player player)
        {
            if (stateTimer == 1)
            {
                Vector2 playerCenter = player.Center;
                int sleekType = ModContent.ProjectileType<Sleek>();
                int damage = 50;
                float knockback = 0f;

                float columnSpacing = 150f;
                int repeatCount = 10;

                for (int i = 0; i < repeatCount; i++)
                {
                    Vector2 spawnPosRight = playerCenter + new Vector2(i * columnSpacing, 0f);
                    Projectile.NewProjectile(NPC.GetSource_FromAI(),
                        spawnPosRight,
                        Vector2.Zero,
                        sleekType,
                        damage,
                        knockback,
                        Main.myPlayer,
                        90f,
                        0f);

                    Vector2 spawnPosLeft = playerCenter - new Vector2(i * columnSpacing, 0f);
                    Projectile.NewProjectile(NPC.GetSource_FromAI(),
                        spawnPosLeft,
                        Vector2.Zero,
                        sleekType,
                        damage,
                        knockback,
                        Main.myPlayer,
                        90f,
                        0f);
                }

                int gruntIndex = Main.rand.Next(1, 6);
                SoundEngine.PlaySound(new SoundStyle($"GraveMistake/Assets/Sounds/Grunt{gruntIndex}"), NPC.Center);
            }

            if (stateTimer > 40)
                EndAttack();
        }
        private void Attack_P1_5(Player player)
        {
            if (stateTimer == 1)
            {
                Vector2 playerCenter = player.Center;
                int sleekType = ModContent.ProjectileType<Sleek>();
                int damage = 50;
                float knockback = 0f;

                float rowSpacing = 200f;
                float columnSpacing = 200f;
                int repeatCount = 10;

                for (int i = 0; i < repeatCount; i++)
                {
                    Vector2 spawnPosDown = playerCenter + new Vector2(0f, i * rowSpacing);
                    Projectile.NewProjectile(NPC.GetSource_FromAI(),
                        spawnPosDown,
                        Vector2.Zero,
                        sleekType,
                        damage,
                        knockback,
                        Main.myPlayer,
                        0f,
                        0f);

                    Vector2 spawnPosUp = playerCenter - new Vector2(0f, i * rowSpacing);
                    Projectile.NewProjectile(NPC.GetSource_FromAI(),
                        spawnPosUp,
                        Vector2.Zero,
                        sleekType,
                        damage,
                        knockback,
                        Main.myPlayer,
                        0f,
                        0f);
                }

                for (int i = 0; i < repeatCount; i++)
                {
                    Vector2 spawnPosRight = playerCenter + new Vector2(i * columnSpacing, 0f);
                    Projectile.NewProjectile(NPC.GetSource_FromAI(),
                        spawnPosRight,
                        Vector2.Zero,
                        sleekType,
                        damage,
                        knockback,
                        Main.myPlayer,
                        90,
                        0f);
                    Vector2 spawnPosLeft = playerCenter - new Vector2(i * columnSpacing, 0f);
                    Projectile.NewProjectile(NPC.GetSource_FromAI(),
                        spawnPosLeft,
                        Vector2.Zero,
                        sleekType,
                        damage,
                        knockback,
                        Main.myPlayer,
                        90,
                        0f);
                }
                int gruntIndex = Main.rand.Next(1, 6);
                SoundEngine.PlaySound(new SoundStyle($"GraveMistake/Assets/Sounds/Grunt{gruntIndex}"), NPC.Center);
            }

            if (stateTimer > 60)
                EndAttack();
        }


        private void Attack_P1_6(Player player)
        {

            switch (attack6Step)
            {
                case 0:
                    attack6LeftPos = NPC.Center + new Vector2(-200f, 100f);
                    attack6RightPos = NPC.Center + new Vector2(200f, 100f);

                    int glintDust = ModContent.DustType<Glint>();
                    int glowDust = ModContent.DustType<Glow>();

                    Dust.NewDustPerfect(attack6LeftPos, glintDust, Vector2.Zero);
                    Dust.NewDustPerfect(attack6LeftPos, glowDust, Vector2.Zero, 0, Color.White, 0.8f);
                    Dust.NewDustPerfect(attack6RightPos, glintDust, Vector2.Zero);
                    Dust.NewDustPerfect(attack6RightPos, glowDust, Vector2.Zero, 0, Color.White, 0.8f);

                    attack6Step++;
                    stateTimer = 0;
                    break;

                case 1:
                    if (stateTimer == attack6WarningDelay)
                    {
                        int gruntIndex = Main.rand.Next(1, 6);
                        string soundPath = $"GraveMistake/Assets/Sounds/Grunt{gruntIndex}";
                        SoundEngine.PlaySound(new SoundStyle(soundPath), NPC.Center);

                        int fsType = ModContent.ProjectileType<FearStrike>();


                        Projectile.NewProjectile(
                            NPC.GetSource_FromAI(),
                            attack6LeftPos,
                            Vector2.Zero,
                            fsType,
                            0,
                            3f,
                            Main.myPlayer,
                            1f 
                        );

                        Projectile.NewProjectile(
                            NPC.GetSource_FromAI(),
                            attack6RightPos,
                            Vector2.Zero,
                            fsType,
                            0,
                            3f,
                            Main.myPlayer,
                            0f
                        );
                        NPC.velocity += new Vector2(0f, -10f);
                    }

                    if (stateTimer > attack6WarningDelay + 20)
                    {
                        attack6Step = 0;
                        EndAttack();
                    }
                    break;
            }
        }

        private void Attack_P1_7(Player player)
        {
            if (stateTimer == 1)
            {
                int gruntIndex = Main.rand.Next(1, 6);
                string soundPath = $"GraveMistake/Assets/Sounds/Grunt{gruntIndex}";
                SoundEngine.PlaySound(new SoundStyle(soundPath), NPC.Center);

                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    Player target = Main.player[NPC.target];
                    if (target.active && !target.dead)
                    {
                        Vector2 spawnPos = target.Center;
                        Projectile.NewProjectile(
                            NPC.GetSource_FromAI(),
                            spawnPos,
                            Vector2.Zero,
                            ModContent.ProjectileType<Content.Projectiles.Bind>(),
                            400,
                            50f,
                            Main.myPlayer
                        );
                    }
                }
            }
            if (stateTimer > 30)
                EndAttack();
        }
        private void Attack_P1_8(Player player)
        {
            if (stateTimer == 1)
            {
                int gruntIndex = Main.rand.Next(1, 6);
                string soundPath = $"GraveMistake/Assets/Sounds/Grunt{gruntIndex}";
                SoundEngine.PlaySound(new SoundStyle(soundPath), NPC.Center);

                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    int type = ModContent.ProjectileType<Content.Projectiles.Sleek>();
                    Vector2 pos = player.Center;

                    Projectile.NewProjectile(NPC.GetSource_FromAI(), pos, Vector2.Zero, type, 0, 0f, Main.myPlayer, 45f);
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), pos, Vector2.Zero, type, 0, 0f, Main.myPlayer, 135f);
                }
            }

            if (stateTimer == 30)
            {
                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    int type = ModContent.ProjectileType<Content.Projectiles.Sleek>();
                    Vector2 pos = player.Center;

                    Projectile.NewProjectile(NPC.GetSource_FromAI(), pos, Vector2.Zero, type, 0, 0f, Main.myPlayer, 0f);
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), pos, Vector2.Zero, type, 0, 0f, Main.myPlayer, 90f);
                }
            }

            if (stateTimer > 45)
                EndAttack();
        }
        private void Attack_P1_9(Player player)
        {
            if (stateTimer == 1)
            {
                int gruntIndex = Main.rand.Next(1, 6);
                string soundPath = $"GraveMistake/Assets/Sounds/Grunt{gruntIndex}";
                SoundEngine.PlaySound(new SoundStyle(soundPath), NPC.Center);
            }

            if (stateTimer % 10 == 0 && stateTimer <= 120)
            {
                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    int type = ModContent.ProjectileType<Content.Projectiles.Sleek>();
                    Vector2 pos = player.Center;

                    float randomAngle = Main.rand.NextFloat(0f, 360f);
                    float randomNonZero = Main.rand.NextFloatDirection() * Main.rand.NextFloat(0f, 360f);

                    Projectile.NewProjectile(NPC.GetSource_FromAI(), pos, Vector2.Zero, type, 0, 0f, Main.myPlayer, randomAngle, randomNonZero);
                }
            }

            if (stateTimer > 120)
                EndAttack();
        }
        private void Attack_P1_10(Player player)
        {
            switch (attackP1_10Step)
            {
                case 0:
                    if (stateTimer == 1)
                    {
                        Vector2 strikePos = NPC.Center + new Vector2(200f, 0f);
                        int fsType = ModContent.ProjectileType<FearStrike>();
                        float ai0 = 0f;
                        Projectile.NewProjectile(NPC.GetSource_FromAI(), strikePos, Vector2.Zero, fsType, 0, 0f, Main.myPlayer, ai0);

                        if (Main.netMode != NetmodeID.MultiplayerClient)
                        {
                            Vector2 bindPos = player.Center + new Vector2(-150f, 0f);
                            Projectile.NewProjectile(
                                NPC.GetSource_FromAI(),
                                bindPos,
                                Vector2.Zero,
                                ModContent.ProjectileType<Content.Projectiles.Bind>(),
                                400,
                                50f,
                                Main.myPlayer
                            );
                        }

                        int gruntIndex = Main.rand.Next(1, 6);
                        string soundPath = $"GraveMistake/Assets/Sounds/Grunt{gruntIndex}";
                        SoundEngine.PlaySound(new SoundStyle(soundPath), NPC.Center);
                    }

                    if (stateTimer > 90)
                    {
                        attackP1_10Step++;
                        stateTimer = 0;
                    }
                    break;

                case 1:
                    if (stateTimer == 1)
                    {
                        Vector2 strikePos = NPC.Center + new Vector2(-200f, 0f);
                        int fsType = ModContent.ProjectileType<FearStrike>();
                        float ai0 = 1f;
                        Projectile.NewProjectile(NPC.GetSource_FromAI(), strikePos, Vector2.Zero, fsType, 0, 0f, Main.myPlayer, ai0);

                        if (Main.netMode != NetmodeID.MultiplayerClient)
                        {
                            Vector2 bindPos = player.Center + new Vector2(150f, 0f);
                            Projectile.NewProjectile(
                                NPC.GetSource_FromAI(),
                                bindPos,
                                Vector2.Zero,
                                ModContent.ProjectileType<Content.Projectiles.Bind>(),
                                400,
                                50f,
                                Main.myPlayer
                            );
                        }

                        int gruntIndex = Main.rand.Next(1, 6);
                        string soundPath = $"GraveMistake/Assets/Sounds/Grunt{gruntIndex}";
                        SoundEngine.PlaySound(new SoundStyle(soundPath), NPC.Center);
                    }

                    if (stateTimer > 90)
                    {
                        attackP1_10Step = 0;
                        EndAttack();
                    }
                    break;
            }
        }

        private void Attack_P2_1(Player player) 
        {
            switch (attack3Step)
            {
                case 0:
                    attack3TargetRepeats = Main.rand.Next(10, 20);
                    attack3RepeatCount = 0;
                    attack3Step++;
                    stateTimer = 0;
                    break;

                case 1:
                    if (stateTimer == 1)
                    {
                        bool goLeft = Main.rand.NextBool();
                        attack3TargetPos = NPC.Center + new Vector2(goLeft ? -200f : 200f, 100f);

                        attack3SliceDirection = goLeft ? -1f : 1f;

                        int glintDust = ModContent.DustType<Glint>();
                        int glowDust = ModContent.DustType<Glow>();
                        Dust.NewDustPerfect(attack3TargetPos, glintDust, Vector2.Zero);
                        Dust.NewDustPerfect(attack3TargetPos, glowDust, Vector2.Zero, 0, Color.White, 0.8f);
                    }

                    if (stateTimer > 12)
                    {
                        attack3Step++;
                        stateTimer = 0;
                    }
                    break;

                case 2:
                    if (stateTimer == 1)
                    {
                        int gruntIndex = Main.rand.Next(1, 6);
                        string soundPath = $"GraveMistake/Assets/Sounds/Grunt{gruntIndex}";
                        SoundEngine.PlaySound(new SoundStyle(soundPath), NPC.Center);

                        int fsType = ModContent.ProjectileType<FearStrike>();
                        float ai0 = attack3TargetPos.X > NPC.Center.X ? 0f : 1f;
                        Projectile.NewProjectile(NPC.GetSource_FromAI(), attack3TargetPos, Vector2.Zero, fsType, 0, 0f, Main.myPlayer, ai0);

                        NPC.velocity += new Vector2(attack3SliceDirection * 15f, 0f);
                    }

                    if (stateTimer > 8)
                    {
                        attack3RepeatCount++;
                        if (attack3RepeatCount < attack3TargetRepeats)
                        {
                            attack3Step = 1;
                            stateTimer = 0;
                        }
                        else
                        {
                            attack3Step = 0;
                            attack3RepeatCount = 0;
                            attack3TargetRepeats = 0;
                            EndAttack();
                        }
                    }
                    break;
            }
        }
        private void Attack_P2_2(Player player) 
        {
            if (stateTimer == 1)
            {
                Vector2 playerCenter = player.Center;
                int sleekType = ModContent.ProjectileType<Sleek>();
                int damage = 50;
                float knockback = 0f;

                float rowSpacing = 120f;
                float columnSpacing = 120f;
                int repeatCount = 20;

                for (int i = 0; i < repeatCount; i++)
                {
                    Vector2 spawnPosDown = playerCenter + new Vector2(0f, i * rowSpacing);
                    Projectile.NewProjectile(NPC.GetSource_FromAI(),
                        spawnPosDown,
                        Vector2.Zero,
                        sleekType,
                        damage,
                        knockback,
                        Main.myPlayer,
                        0f,
                        0f);

                    Vector2 spawnPosUp = playerCenter - new Vector2(0f, i * rowSpacing);
                    Projectile.NewProjectile(NPC.GetSource_FromAI(),
                        spawnPosUp,
                        Vector2.Zero,
                        sleekType,
                        damage,
                        knockback,
                        Main.myPlayer,
                        0f,
                        0f);
                }

                for (int i = 0; i < repeatCount; i++)
                {
                    Vector2 spawnPosRight = playerCenter + new Vector2(i * columnSpacing, 0f);
                    Projectile.NewProjectile(NPC.GetSource_FromAI(),
                        spawnPosRight,
                        Vector2.Zero,
                        sleekType,
                        damage,
                        knockback,
                        Main.myPlayer,
                        90,
                        0f);
                    Vector2 spawnPosLeft = playerCenter - new Vector2(i * columnSpacing, 0f);
                    Projectile.NewProjectile(NPC.GetSource_FromAI(),
                        spawnPosLeft,
                        Vector2.Zero,
                        sleekType,
                        damage,
                        knockback,
                        Main.myPlayer,
                        90,
                        0f);
                }
                int gruntIndex = Main.rand.Next(1, 6);
                SoundEngine.PlaySound(new SoundStyle($"GraveMistake/Assets/Sounds/Grunt{gruntIndex}"), NPC.Center);
            }

            if (stateTimer > 60)
                EndAttack();
        }
        private void Attack_P2_3(Player player) 
        {
            if (stateTimer == 1)
            {
                Vector2 playerCenter = player.Center;
                int sleekType = ModContent.ProjectileType<Sleek>();
                int damage = 50;
                float knockback = 0f;

                float columnSpacing = 125;
                int repeatCount = 10;

                for (int i = 0; i < repeatCount; i++)
                {
                    Vector2 spawnPosRight = playerCenter + new Vector2(i * columnSpacing, 0f);
                    Projectile.NewProjectile(NPC.GetSource_FromAI(),
                        spawnPosRight,
                        Vector2.Zero,
                        sleekType,
                        damage,
                        knockback,
                        Main.myPlayer,
                        45f,
                        0f);

                    Vector2 spawnPosLeft = playerCenter - new Vector2(i * columnSpacing, 0f);
                    Projectile.NewProjectile(NPC.GetSource_FromAI(),
                        spawnPosLeft,
                        Vector2.Zero,
                        sleekType,
                        damage,
                        knockback,
                        Main.myPlayer,
                        45f,
                        0f);
                }

                int gruntIndex = Main.rand.Next(1, 6);
                SoundEngine.PlaySound(new SoundStyle($"GraveMistake/Assets/Sounds/Grunt{gruntIndex}"), NPC.Center);
            }

            if (stateTimer > 40)
                EndAttack();
        }
        private void Attack_P2_4(Player player) 
        {
            if (stateTimer == 1)
            {
                Vector2 playerCenter = player.Center;
                int sleekType = ModContent.ProjectileType<Sleek>();
                int damage = 50;
                float knockback = 0f;

                float columnSpacing = 100f;
                int repeatCount = 10;

                for (int i = 0; i < repeatCount; i++)
                {
                    Vector2 spawnPosRight = playerCenter + new Vector2(i * columnSpacing, 0f);
                    Projectile.NewProjectile(NPC.GetSource_FromAI(),
                        spawnPosRight,
                        Vector2.Zero,
                        sleekType,
                        damage,
                        knockback,
                        Main.myPlayer,
                        90f,
                        0f);

                    Vector2 spawnPosLeft = playerCenter - new Vector2(i * columnSpacing, 0f);
                    Projectile.NewProjectile(NPC.GetSource_FromAI(),
                        spawnPosLeft,
                        Vector2.Zero,
                        sleekType,
                        damage,
                        knockback,
                        Main.myPlayer,
                        90f,
                        0f);
                }

                int gruntIndex = Main.rand.Next(1, 6);
                SoundEngine.PlaySound(new SoundStyle($"GraveMistake/Assets/Sounds/Grunt{gruntIndex}"), NPC.Center);
            }

            if (stateTimer > 40)
                EndAttack();
        }
        private void Attack_P2_5(Player player)
        {
            switch (attack6Step)
            {
                case 0:
                    attack6LeftPos = NPC.Center + new Vector2(-200f, 100f);
                    attack6RightPos = NPC.Center + new Vector2(200f, 100f);

                    int glintDust = ModContent.DustType<Glint>();
                    int glowDust = ModContent.DustType<Glow>();

                    Dust.NewDustPerfect(attack6LeftPos, glintDust, Vector2.Zero);
                    Dust.NewDustPerfect(attack6LeftPos, glowDust, Vector2.Zero, 0, Color.White, 0.8f);
                    Dust.NewDustPerfect(attack6RightPos, glintDust, Vector2.Zero);
                    Dust.NewDustPerfect(attack6RightPos, glowDust, Vector2.Zero, 0, Color.White, 0.8f);

                    attack6Step++;
                    stateTimer = 0;
                    break;

                case 1:
                    if (stateTimer == attack6WarningDelay)
                    {
                        int gruntIndex = Main.rand.Next(1, 6);
                        string soundPath = $"GraveMistake/Assets/Sounds/Grunt{gruntIndex}";
                        SoundEngine.PlaySound(new SoundStyle(soundPath), NPC.Center);

                        int fsType = ModContent.ProjectileType<FearStrike>();


                        Projectile.NewProjectile(
                            NPC.GetSource_FromAI(),
                            attack6LeftPos,
                            Vector2.Zero,
                            fsType,
                            0,
                            3f,
                            Main.myPlayer,
                            1f
                        );

                        Projectile.NewProjectile(
                            NPC.GetSource_FromAI(),
                            attack6RightPos,
                            Vector2.Zero,
                            fsType,
                            0,
                            3f,
                            Main.myPlayer,
                            0f
                        );
                        NPC.velocity += new Vector2(0f, -10f);
                    }

                    if (stateTimer > attack6WarningDelay + 5)
                    {
                        attack6Step = 0;
                        EndAttack();
                    }
                    break;
            }

            if (stateTimer == 1)
            {
                int gruntIndex = Main.rand.Next(1, 6);
                string soundPath = $"GraveMistake/Assets/Sounds/Grunt{gruntIndex}";
                SoundEngine.PlaySound(new SoundStyle(soundPath), NPC.Center);

                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    Player target = Main.player[NPC.target];
                    if (target.active && !target.dead)
                    {
                        Vector2 spawnPos = target.Center;
                        Projectile.NewProjectile(
                            NPC.GetSource_FromAI(),
                            spawnPos,
                            Vector2.Zero,
                            ModContent.ProjectileType<Content.Projectiles.Bind>(),
                            400,
                            50f,
                            Main.myPlayer
                        );
                    }
                }
            }
        }
        private void Attack_P2_6(Player player)
        {
            if (stateTimer == 1)
            {
                Vector2 playerCenter = player.Center;
                int sleekType = ModContent.ProjectileType<Sleek>();
                int damage = 50;
                float knockback = 0f;

                float rowSpacing = 150f;
                float columnSpacing = 200f;
                int repeatCount = 10;

                for (int i = 0; i < repeatCount; i++)
                {
                    Vector2 spawnPosDown = playerCenter + new Vector2(0f, i * rowSpacing);
                    Projectile.NewProjectile(NPC.GetSource_FromAI(),
                        spawnPosDown,
                        Vector2.Zero,
                        sleekType,
                        damage,
                        knockback,
                        Main.myPlayer,
                        65f,
                        0f);

                    Vector2 spawnPosUp = playerCenter - new Vector2(0f, i * rowSpacing);
                    Projectile.NewProjectile(NPC.GetSource_FromAI(),
                        spawnPosUp,
                        Vector2.Zero,
                        sleekType,
                        damage,
                        knockback,
                        Main.myPlayer,
                        65f,
                        0f);
                }

                for (int i = 0; i < repeatCount; i++)
                {
                    Vector2 spawnPosRight = playerCenter + new Vector2(i * columnSpacing, 0f);
                    Projectile.NewProjectile(NPC.GetSource_FromAI(),
                        spawnPosRight,
                        Vector2.Zero,
                        sleekType,
                        damage,
                        knockback,
                        Main.myPlayer,
                        225,
                        0f);
                    Vector2 spawnPosLeft = playerCenter - new Vector2(i * columnSpacing, 0f);
                    Projectile.NewProjectile(NPC.GetSource_FromAI(),
                        spawnPosLeft,
                        Vector2.Zero,
                        sleekType,
                        damage,
                        knockback,
                        Main.myPlayer,
                        225,
                        0f);
                }
                int gruntIndex = Main.rand.Next(1, 6);
                SoundEngine.PlaySound(new SoundStyle($"GraveMistake/Assets/Sounds/Grunt{gruntIndex}"), NPC.Center);
            }

            if (stateTimer > 60)
                EndAttack();
        }
        private void Attack_P2_7(Player player)
        {
            if (stateTimer == 1)
            {
                Vector2 playerCenter = player.Center;
                int sleekType = ModContent.ProjectileType<Sleek>();
                int damage = 50;
                float knockback = 0f;

                float rowSpacing = 200f;
                float columnSpacing = 200f;
                int repeatCount = 10;

                for (int i = 0; i < repeatCount; i++)
                {
                    Vector2 spawnPosDown = playerCenter + new Vector2(0f, i * rowSpacing);
                    Projectile.NewProjectile(NPC.GetSource_FromAI(),
                        spawnPosDown,
                        Vector2.Zero,
                        sleekType,
                        damage,
                        knockback,
                        Main.myPlayer,
                        235f,
                        315f);

                    Vector2 spawnPosUp = playerCenter - new Vector2(0f, i * rowSpacing);
                    Projectile.NewProjectile(NPC.GetSource_FromAI(),
                        spawnPosUp,
                        Vector2.Zero,
                        sleekType,
                        damage,
                        knockback,
                        Main.myPlayer,
                        235f,
                        315f);
                }

                for (int i = 0; i < repeatCount; i++)
                {
                    Vector2 spawnPosRight = playerCenter + new Vector2(i * columnSpacing, 0f);
                    Projectile.NewProjectile(NPC.GetSource_FromAI(),
                        spawnPosRight,
                        Vector2.Zero,
                        sleekType,
                        damage,
                        knockback,
                        Main.myPlayer,
                        125,
                        -25f);
                    Vector2 spawnPosLeft = playerCenter - new Vector2(i * columnSpacing, 0f);
                    Projectile.NewProjectile(NPC.GetSource_FromAI(),
                        spawnPosLeft,
                        Vector2.Zero,
                        sleekType,
                        damage,
                        knockback,
                        Main.myPlayer,
                        125,
                        -25f);
                }
                int gruntIndex = Main.rand.Next(1, 6);
                SoundEngine.PlaySound(new SoundStyle($"GraveMistake/Assets/Sounds/Grunt{gruntIndex}"), NPC.Center);
            }

            if (stateTimer > 60)
                EndAttack();
        }
        private void Attack_P2_8(Player player)
        {
            if (stateTimer == 1)
            {
                Vector2 playerCenter = player.Center;
                int sleekType = ModContent.ProjectileType<Sleek>();
                int damage = 50;
                float knockback = 0f;

                float rowSpacing = 200f;
                float columnSpacing = 200f;
                int repeatCount = 10;

                for (int i = 0; i < repeatCount; i++)
                {
                    Vector2 spawnPosDown = playerCenter + new Vector2(0f, i * rowSpacing);
                    Projectile.NewProjectile(NPC.GetSource_FromAI(),
                        spawnPosDown,
                        Vector2.Zero,
                        sleekType,
                        damage,
                        knockback,
                        Main.myPlayer,
                        0f,
                        45f);

                    Vector2 spawnPosUp = playerCenter - new Vector2(0f, i * rowSpacing);
                    Projectile.NewProjectile(NPC.GetSource_FromAI(),
                        spawnPosUp,
                        Vector2.Zero,
                        sleekType,
                        damage,
                        knockback,
                        Main.myPlayer,
                        0f,
                        -45f);
                }

                for (int i = 0; i < repeatCount; i++)
                {
                    Vector2 spawnPosRight = playerCenter + new Vector2(i * columnSpacing, 0f);
                    Projectile.NewProjectile(NPC.GetSource_FromAI(),
                        spawnPosRight,
                        Vector2.Zero,
                        sleekType,
                        damage,
                        knockback,
                        Main.myPlayer,
                        90,
                        90f);
                    Vector2 spawnPosLeft = playerCenter - new Vector2(i * columnSpacing, 0f);
                    Projectile.NewProjectile(NPC.GetSource_FromAI(),
                        spawnPosLeft,
                        Vector2.Zero,
                        sleekType,
                        damage,
                        knockback,
                        Main.myPlayer,
                        90,
                        -90f);
                }
                int gruntIndex = Main.rand.Next(1, 6);
                SoundEngine.PlaySound(new SoundStyle($"GraveMistake/Assets/Sounds/Grunt{gruntIndex}"), NPC.Center);
            }

            if (stateTimer > 60)
                EndAttack();
        }
        private void Attack_P2_9(Player player)
        {
            if (stateTimer == 1)
            {
                Vector2 playerCenter = player.Center;
                int sleekType = ModContent.ProjectileType<Sleek>();
                int damage = 50;
                float knockback = 0f;

                float rowSpacing = 150f;
                float columnSpacing = 200f;
                int repeatCount = 10;

                for (int i = 0; i < repeatCount; i++)
                {
                    Vector2 spawnPosDown = playerCenter + new Vector2(0f, i * rowSpacing);
                    Projectile.NewProjectile(NPC.GetSource_FromAI(),
                        spawnPosDown,
                        Vector2.Zero,
                        sleekType,
                        damage,
                        knockback,
                        Main.myPlayer,
                        0f,
                        0f);

                    Vector2 spawnPosUp = playerCenter - new Vector2(0f, i * rowSpacing);
                    Projectile.NewProjectile(NPC.GetSource_FromAI(),
                        spawnPosUp,
                        Vector2.Zero,
                        sleekType,
                        damage,
                        knockback,
                        Main.myPlayer,
                        0f,
                        0f);
                }

                for (int i = 0; i < repeatCount; i++)
                {
                    Vector2 spawnPosRight = playerCenter + new Vector2(i * columnSpacing, 0f);
                    Projectile.NewProjectile(NPC.GetSource_FromAI(),
                        spawnPosRight,
                        Vector2.Zero,
                        sleekType,
                        damage,
                        knockback,
                        Main.myPlayer,
                        120,
                        0f);
                    Vector2 spawnPosLeft = playerCenter - new Vector2(i * columnSpacing, 0f);
                    Projectile.NewProjectile(NPC.GetSource_FromAI(),
                        spawnPosLeft,
                        Vector2.Zero,
                        sleekType,
                        damage,
                        knockback,
                        Main.myPlayer,
                        120,
                        0f);
                }
                int gruntIndex = Main.rand.Next(1, 6);
                SoundEngine.PlaySound(new SoundStyle($"GraveMistake/Assets/Sounds/Grunt{gruntIndex}"), NPC.Center);
            }

            if (stateTimer > 60)
                EndAttack();
        }
        private void Attack_P2_10(Player player)
        {
            if (stateTimer == 1)
            {
                int gruntIndex = Main.rand.Next(1, 6);
                string soundPath = $"GraveMistake/Assets/Sounds/Grunt{gruntIndex}";
                SoundEngine.PlaySound(new SoundStyle(soundPath), NPC.Center);

                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    Player target = Main.player[NPC.target];
                    if (target.active && !target.dead)
                    {
                        Vector2 spawnPos = target.Center;
                        Projectile.NewProjectile(
                            NPC.GetSource_FromAI(),
                            spawnPos,
                            Vector2.Zero,
                            ModContent.ProjectileType<Content.Projectiles.Bind>(),
                            400,
                            50f,
                            Main.myPlayer
                        );
                    }
                }
            }
            if (stateTimer == 19)
            {
                int gruntIndex = Main.rand.Next(1, 6);
                string soundPath = $"GraveMistake/Assets/Sounds/Grunt{gruntIndex}";
                SoundEngine.PlaySound(new SoundStyle(soundPath), NPC.Center);

                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    Player target = Main.player[NPC.target];
                    if (target.active && !target.dead)
                    {
                        Vector2 spawnPos = target.Center;
                        Projectile.NewProjectile(
                            NPC.GetSource_FromAI(),
                            spawnPos,
                            Vector2.Zero,
                            ModContent.ProjectileType<Content.Projectiles.Bind>(),
                            400,
                            50f,
                            Main.myPlayer
                        );
                    }
                }
            }
            if (stateTimer == 29)
            {
                int gruntIndex = Main.rand.Next(1, 6);
                string soundPath = $"GraveMistake/Assets/Sounds/Grunt{gruntIndex}";
                SoundEngine.PlaySound(new SoundStyle(soundPath), NPC.Center);

                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    Player target = Main.player[NPC.target];
                    if (target.active && !target.dead)
                    {
                        Vector2 spawnPos = target.Center;
                        Projectile.NewProjectile(
                            NPC.GetSource_FromAI(),
                            spawnPos,
                            Vector2.Zero,
                            ModContent.ProjectileType<Content.Projectiles.Bind>(),
                            400,
                            50f,
                            Main.myPlayer
                        );
                    }
                }
            }
            if (stateTimer > 30)
                EndAttack();
        }

        public override void OnKill()
        {
            Main.NewText("Hello!", 35, 125, 255);
            Main.NewText("Thank you for playing my jam submission all the way through.", 35, 125, 255);
            Main.NewText("I spent alot of time on it, maybe close to 75 hours,", 35, 125, 255);
            Main.NewText("So thank you for taking the time to appreciate it.", 35, 125, 255);
            Main.NewText("I am going to work on this after the jam is over, and hopefully make a great halloween mod.", 35, 125, 255);
            Main.NewText("I understand it was most likely buggy and unbalanced, so thank you for sticking with it!", 35, 125, 255);
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D tex = (Texture2D)ModContent.Request<Texture2D>(Texture).Value;
            Vector2 origin = tex.Bounds.Size() / 2f;

            // afterimage
            for (int i = NPC.oldPos.Length - 1; i >= 0; i--)
            {
                Vector2 drawPos = NPC.oldPos[i] + NPC.Size / 2f - screenPos;
                float progress = (float)i / NPC.oldPos.Length;
                float alpha = 0.25f * (1f - progress);
                float scale = NPC.scale * (1f - progress * 0.15f);
                float oldRot = NPC.oldRot[i];
                Color trailColor = NPC.GetAlpha(Color.White) * alpha;
                spriteBatch.Draw(tex, drawPos, null, trailColor, oldRot, origin, scale, SpriteEffects.None, 0f);
            }

            // mirage thing
            Vector2 mirageOffset = Vector2.Zero;
            Vector2 jitter = new Vector2(Main.rand.NextFloat(-2f, 2f), Main.rand.NextFloat(-2f, 2f)) * 1.5f;
            Vector2 miragePos = NPC.Center - screenPos + mirageOffset + jitter;
            float mirageScale = NPC.scale * 1.05f;
            Color mirageColor = Color.White * 0.25f;
            spriteBatch.Draw(tex, miragePos, null, mirageColor, NPC.rotation, origin, mirageScale, SpriteEffects.None, 0f);

            // Main
            spriteBatch.Draw(tex, NPC.Center - screenPos, null, Color.White, NPC.rotation, origin, NPC.scale, SpriteEffects.None, 0f);

            return false;
        }
    }
}