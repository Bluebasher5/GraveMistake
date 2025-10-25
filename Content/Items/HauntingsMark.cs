using GraveMistake.Common.Systems;
using GraveMistake.Content.Tiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace GraveMistake.Content.Items
{
    public class HauntingsMark : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 40;
            Item.height = 48;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.useTime = 40;
            Item.useAnimation = 40;
            Item.rare = ItemRarityID.Yellow;
            Item.consumable = true;
            Item.value = 50000;
        }

        public override bool? UseItem(Player player)
        {
            const int detectionRange = 70;

            Point playerTilePos = player.Center.ToTileCoordinates();

            bool nearCrystal = false;

            for (int x = playerTilePos.X - detectionRange; x <= playerTilePos.X + detectionRange; x++)
            {
                for (int y = playerTilePos.Y - detectionRange; y <= playerTilePos.Y + detectionRange; y++)
                {
                    if (WorldGen.InWorld(x, y, 10))
                    {
                        Tile tile = Framing.GetTileSafely(x, y);
                        if (tile.HasTile && tile.TileType == ModContent.TileType<HauntedCrystal>())
                        {
                            nearCrystal = true;
                            break;
                        }
                    }
                }
                if (nearCrystal)
                    break;
            }

            int messageCooldown = 0;

            if (messageCooldown > 0)
                messageCooldown--;

            if (!nearCrystal)
            {
                if (messageCooldown == 0)
                {
                    Main.NewText("The spirits cannot reach the vessel.", 180, 20, 200);
                    messageCooldown = 60;
                }
                return false;
            }

            if (!HauntedWorldSystem.Haunted)
            {
                if (messageCooldown == 0)
                {
                    HauntedWorldSystem.Haunted = true;
                    HauntedWorldSystem.HauntedStage = 1;
                    Main.NewText("The world shifts and writhes.", 250, 150, 25);
                    messageCooldown = 60;
                }
            }
            else
            {
                if (messageCooldown == 0)
                {
                    Main.NewText("The land groans and quakes.", 250, 150, 25);
                    messageCooldown = 60;
                }
            }

            return true;
        }

        public override void AddRecipes()
        {
            Recipe recipe1 = CreateRecipe();
            recipe1.AddIngredient(ItemID.StoneBlock, 5);
            recipe1.AddIngredient(ItemID.LargeAmethyst);
            recipe1.Register();

            Recipe recipe2 = CreateRecipe();
            recipe2.AddIngredient(ItemID.StoneBlock, 20);
            recipe2.AddIngredient(ItemID.Bone, 20);
            recipe2.Register();
        }
    }
}
