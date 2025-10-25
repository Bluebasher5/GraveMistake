using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace GraveMistake.Content.Items
{
    internal class HauntedCrystalItem : ModItem
    {
        public override LocalizedText Tooltip => LocalizedText.Empty;

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<Tiles.HauntedCrystal>());
            Item.width = 28;
            Item.height = 48;
            Item.value = 50000;
            Item.rare = ItemRarityID.Lime;
        }
    }
}