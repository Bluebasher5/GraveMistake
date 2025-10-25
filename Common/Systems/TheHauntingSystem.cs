using GraveMistake.Common.Systems;
using System.Collections.Generic;
using Terraria;
using Terraria.ModLoader;

namespace GraveMistake.Common
{
    public class TheHauntingSystem : ModSystem
    {
        private bool hasAnnouncedTonight = false;
        private List<string> rules = new List<string>()
        {
            "NoMelee",
            "NoHealing",
            "NoRanged",
            "NoMagic",
            "NoSummon",
            "NoMana",
            "NoEating",
            "NoCloud",
            "NoDoubleJump",
            "NoWings",
            "NoDash",
            "NoMount",
            "NoGrapple",
            "NoShields",
            "NoHealingOverTime",
            "NoAccessories",
            "NoArmor",
            "NoFlight",
            "NoGloves",
        };

        public static List<string> ActiveRules = new List<string>();

        private const double HauntingTriggerTime = 52200;

        public override void PostUpdateWorld()
        {
            if (HauntedWorldSystem.Haunted)
            {
                if (!hasAnnouncedTonight && Main.time >= HauntingTriggerTime && Main.time < HauntingTriggerTime + 60)
                {
                    StartHaunting();
                    hasAnnouncedTonight = true;
                }

                if (Main.dayTime && ActiveRules.Count > 0 && Main.time < 52100)
                {
                    ActiveRules.Clear();
                    hasAnnouncedTonight = false;
                }
            }
        }

        private void StartHaunting()
        {
            int stage = HauntedWorldSystem.HauntedStage;
            int rulesCount = stage switch
            {
                1 => 1,
                2 => 3,
                3 => 5,
                _ => 5 + (stage - 3)
            };

            ActiveRules.Clear();
            List<string> availableRules = new List<string>(rules);

            for (int i = 0; i < rulesCount && availableRules.Count > 0; i++)
            {
                int index = Main.rand.Next(availableRules.Count);
                ActiveRules.Add(availableRules[index]);
                availableRules.RemoveAt(index);
            }

            Main.NewText("The haunting approaches.", 250, 150, 25);
            Main.NewText("Tonight's rules:", 250, 150, 25);

            foreach (string rule in ActiveRules)
                Main.NewText(FormatRule(rule), 160, 0, 255);

            Main.NewText("You have 30 seconds.", 250, 150, 25);
        }

        private string FormatRule(string rule)
        {
            return rule switch
            {
                "NoMelee" => "No hitting enemies with melee weapons tonight!",
                "NoHealing" => "No healing potions tonight!",
                "NoRanged" => "No hitting enemies with ranged weapons tonight!",
                "NoMagic" => "No hitting enemies with magic weapons tonight!",
                "NoSummon" => "No hitting enemies with summon weapons tonight!",
                "NoMana" => "No drinking mana potions tonight!",
                "NoEating" => "You can't consume any food or drinks tonight!",
                "NoCloud" => "You can't equip a cloud in a bottle tonight!",
                "NoDoubleJump" => "You can't equip a double jump accessory tonight!",
                "NoWings" => "You can't equip wings tonight!",
                "NoDash" => "You can't equip a dash accessory tonight!",
                "NoMount" => "No riding a mount tonight!",
                "NoGrapple" => "No using a grapple hook tonight!",
                "NoShields" => "You can't equip shields tonight!",
                "NoHealingOverTime" => "You can't use regeneration accessories tonight!",
                "NoAccessories" => "You can't equip any accessories tonight!",
                "NoArmor" => "You can't wear armor tonight!",
                "NoFlight" => "You can't fly tonight!",
                "NoGloves" => "You can't equip gloves tonight!",
                _ => rule
            };
        }
    }
}
