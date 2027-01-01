using BlueprintCore.Blueprints.Configurators.Items.Equipment;
using BlueprintCore.Blueprints.References;
using DragonChanges.NewSpells;
using DragonChanges.NewStuff;
using DragonChanges.NewStuff.VendorStuff;
using DragonChanges.Utils;
using DragonLibrary.Utils;
using Kingmaker.Blueprints.Items.Equipment;
using Kingmaker.Enums;
using Kingmaker.UnitLogic.Abilities.Blueprints;

namespace DragonChanges.NewItems.Scrolls;

public class WarriorReflexesScroll
{
    // edit
    internal const string item = "warriorreflexsscroll";
    internal const string itemguid = Guids.WarriorReflexesScroll;
    
    public static void ConfigureDummy()
    {
        ItemEquipmentUsableConfigurator.New(item, itemguid).Configure();
    }
    public static void ConfigureEnabled()
    {
        var scrollconfig = ItemEquipmentUsableConfigurator.New(item, itemguid)
            .SetCost(1650)
            .SetWeight(0.2f)
            .SetDestructible(true)
            .SetShardItem(ItemRefs.PaperShardItem.Reference.Get())
            .SetInventoryPutSound("ScrollPut")
            .SetInventoryTakeSound("ScrollTake")
            .SetTrashLootTypes(TrashLootType.Scrolls | TrashLootType.Scrolls_RE)
            .SetAbility(Guids.WarriorReflexesSpell)
            .SetSpendCharges(true)
            .SetCharges(1)
            .SetCasterLevel(11)
            .SetSpellLevel(1)
            .SetType(UsableItemType.Scroll)
            .AddCopyScroll()
            .SetIcon(WarriorReflexes.icon);
        var scroll = scrollconfig.Configure();
        AneviaVendor.AddItem(scroll, AneviaVendor.ItemType.Scroll, 99);
        RandomHelpers.AddScrollToCrafting(scroll);
    }
}