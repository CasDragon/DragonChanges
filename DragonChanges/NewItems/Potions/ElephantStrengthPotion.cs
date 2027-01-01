using BlueprintCore.Blueprints.Configurators.Items.Equipment;
using BlueprintCore.Blueprints.References;
using DragonChanges.NewStuff.VendorStuff;
using DragonChanges.Utils;
using Kingmaker.Blueprints.Items.Equipment;
using Kingmaker.Enums;
using Kingmaker.UnitLogic.Abilities.Blueprints;
using UnityEngine;

namespace DragonChanges.NewItems.Potions;

internal static class ElephantStrengthPotion
{
    // edit
    internal const string item = "ElephantStrengthPotion";
    internal const string itemguid = Guids.ElephantStrengthPotion;

    public static void ConfigureDummy()
    {
        ItemEquipmentUsableConfigurator.New(item, itemguid).Configure();
    }

    public static void ConfigureEnabled(BlueprintAbility ability, Sprite icon)
    {
        BlueprintItemEquipmentUsable potion = ItemEquipmentUsableConfigurator.New(item, itemguid)
            .SetCost(2650)
            .SetWeight(0.2f)
            .SetDestructible(true)
            .SetShardItem(ItemRefs.PaperShardItem.Reference.Get())
            .SetInventoryPutSound("BottlePut")
            .SetInventoryTakeSound("BottleTake")
            .SetTrashLootTypes(TrashLootType.Potions | TrashLootType.Scrolls_RE)
            .SetAbility(ability)
            .SetSpendCharges(true)
            .SetCharges(1)
            .SetCasterLevel(11)
            .SetSpellLevel(4)
            .SetType(UsableItemType.Potion)
            .SetIcon(icon)
            .Configure();
        AneviaVendor.AddItem(potion, AneviaVendor.ItemType.Potion, 99);
        RandomHelpers.AddPotionToCrafting(potion);
    }
}