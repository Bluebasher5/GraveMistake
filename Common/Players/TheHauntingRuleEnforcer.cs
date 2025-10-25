using GraveMistake.Common.Systems;
using GraveMistake.Content.NPCs;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace GraveMistake.Common
{
    public class TheHauntingRuleEnforcer : ModPlayer
    {
        private int cheatMessageCooldown = 0;
        private bool cheatingSequenceActive = false;
        private int cheatSequenceTimer = 0;

        public override void PostUpdateBuffs()
        {
            if (Main.dayTime) return;

            if (cheatMessageCooldown > 0)
                cheatMessageCooldown--;

            foreach (string rule in TheHauntingSystem.ActiveRules)
            {
                switch (rule)
                {
                    case "NoHealing":
                        if (Player.HasBuff(BuffID.PotionSickness))
                            TriggerCheatSequence();
                        break;

                    case "NoMana":
                        if (Player.HasBuff(BuffID.ManaSickness))
                            TriggerCheatSequence();
                        break;

                    case "NoEating":
                        if (Player.HasBuff(BuffID.WellFed) || Player.HasBuff(BuffID.WellFed2) || Player.HasBuff(BuffID.WellFed3))
                            TriggerCheatSequence();
                        break;
                }
            }
        }

        public override void PostUpdateEquips()
        {
            if (Main.dayTime) return;

            if (cheatMessageCooldown > 0)
                cheatMessageCooldown--;

            foreach (string rule in TheHauntingSystem.ActiveRules)
            {
                switch (rule)
                {
                    case "NoWings":
                        if (Player.wingTimeMax > 0)
                            TriggerCheatSequence();
                        break;

                    case "NoDoubleJump":
                        if (HasDoubleJump())
                            TriggerCheatSequence();
                        break;

                    case "NoDash":
                        if (Player.dashType != 0)
                            TriggerCheatSequence();
                        break;

                    case "NoMount":
                        if (Player.mount.Active)
                            TriggerCheatSequence();
                        break;

                    case "NoGrapple":
                        if (Player.grapCount > 0)
                            TriggerCheatSequence();
                        break;

                    case "NoCloud":
                        if (HasAccessory(ItemID.CloudinaBottle))
                            TriggerCheatSequence();
                        break;

                    case "NoShields":
                        if (HasShield())
                            TriggerCheatSequence();
                        break;

                    case "NoHealingOverTime":
                        if (HasHealingAccessory())
                            TriggerCheatSequence();
                        break;

                    case "NoAccessories":
                        if (HasAnyAccessory())
                            TriggerCheatSequence();
                        break;

                    case "NoArmor":
                        if (HasAnyArmor())
                            TriggerCheatSequence();
                        break;

                    case "NoGloves":
                        if (HasGlove())
                            TriggerCheatSequence();
                        break;
                }
            }
        }

        public override void OnHitNPCWithItem(Item item, NPC target, Terraria.NPC.HitInfo hit, int damageDone)
        {
            if (Main.dayTime) return;

            foreach (string rule in TheHauntingSystem.ActiveRules)
            {
                if ((rule == "NoMelee" && item.DamageType == DamageClass.Melee) ||
                    (rule == "NoRanged" && item.DamageType == DamageClass.Ranged) ||
                    (rule == "NoMagic" && item.DamageType == DamageClass.Magic) ||
                    (rule == "NoSummon" && item.DamageType == DamageClass.Summon))
                {
                    TriggerCheatSequence();
                }
            }
        }

        public override void OnHitNPCWithProj(Projectile proj, NPC target, Terraria.NPC.HitInfo hit, int damageDone)
        {
            if (Main.dayTime) return;

            foreach (string rule in TheHauntingSystem.ActiveRules)
            {
                if ((rule == "NoMelee" && proj.DamageType == DamageClass.Melee) ||
                    (rule == "NoRanged" && proj.DamageType == DamageClass.Ranged) ||
                    (rule == "NoMagic" && proj.DamageType == DamageClass.Magic) ||
                    (rule == "NoSummon" && proj.DamageType == DamageClass.Summon))
                {
                    TriggerCheatSequence();
                }
            }
        }

        private void TriggerCheatSequence()
        {
            if (cheatMessageCooldown > 0 || cheatingSequenceActive || HauntedWorldSystem.Haunted == false) return;

            HauntedWorldSystem.Haunted = false;
            cheatingSequenceActive = true;
            cheatSequenceTimer = 0;
            cheatMessageCooldown = 60;

            SoundEngine.PlaySound(new SoundStyle("GraveMistake/Assets/Sounds/YouCheated"), Player.position);
            Main.NewText("You cheated.", 255, 0, 0);
        }

        public override void PostUpdate()
        {
            if (!cheatingSequenceActive) return;

            cheatSequenceTimer++;

            if (cheatSequenceTimer == 180)
            {
                SoundEngine.PlaySound(new SoundStyle("GraveMistake/Assets/Sounds/NoGod"), Player.position);
                Main.NewText("Whisper goodbye to me.", 255, 255, 255);
            }

            if (cheatSequenceTimer == 330)
            {
                Main.NewText("Because God isn't listening.", 255, 255, 255);
            }

            if (cheatSequenceTimer == 480)
            {
                Vector2 spawnPosition = Player.Center - new Vector2(0f, 1000f);
                int npcID = ModContent.NPCType<TheFearOfTheDark>();
                NPC.NewNPC(Player.GetSource_FromThis(), (int)spawnPosition.X, (int)spawnPosition.Y, npcID);

                cheatingSequenceActive = false;
            }
        }

        private bool HasAccessory(int accessoryID)
        {
            for (int i = 3; i < 8; i++)
                if (Player.armor[i].type == accessoryID)
                    return true;

            return false;
        }

        private bool HasDoubleJump()
        {
            int[] doubleJumpIDs = {
                ItemID.CloudinaBottle, ItemID.CloudinaBalloon, ItemID.BundleofBalloons,
                ItemID.BlueHorseshoeBalloon, ItemID.HorseshoeBundle, ItemID.BlizzardinaBottle,
                ItemID.BlizzardinaBalloon, ItemID.WhiteHorseshoeBalloon, ItemID.SandstorminaBottle,
                ItemID.SandstorminaBalloon, ItemID.YellowHorseshoeBalloon, ItemID.FartinaJar,
                ItemID.FartInABalloon, ItemID.BalloonHorseshoeFart, ItemID.TsunamiInABottle,
                ItemID.SharkronBalloon, ItemID.BalloonHorseshoeSharkron
            };

            foreach (int id in doubleJumpIDs)
                if (HasAccessory(id))
                    return true;

            return false;
        }

        private bool HasShield()
        {
            int[] shields = {
                ItemID.CobaltShield, ItemID.ObsidianShield, ItemID.SquireShield, ItemID.AnkhShield,
                ItemID.PaladinsShield, ItemID.HeroShield, ItemID.FrozenShield, ItemID.EoCShield
            };

            foreach (int id in shields)
                if (HasAccessory(id))
                    return true;

            return false;
        }

        private bool HasHealingAccessory()
        {
            return HasAccessory(ItemID.BandofRegeneration) || HasAccessory(ItemID.CharmofMyths);
        }

        private bool HasAnyAccessory()
        {
            for (int i = 3; i < 8; i++)
                if (!Player.armor[i].IsAir)
                    return true;

            return false;
        }

        private bool HasAnyArmor()
        {
            for (int i = 0; i < 3; i++)
                if (!Player.armor[i].IsAir)
                    return true;

            return false;
        }

        private bool HasGlove()
        {
            int[] gloves = {
                ItemID.FeralClaws, ItemID.YoYoGlove, ItemID.BoneGlove, ItemID.TitanGlove,
                ItemID.PowerGlove, ItemID.MechanicalGlove, ItemID.FireGauntlet, ItemID.BerserkerGlove,
                ItemID.CharmofMyths
            };

            foreach (int id in gloves)
                if (HasAccessory(id))
                    return true;

            return false;
        }
    }
}
