using BlueprintCore.Blueprints.Configurators.Items.Equipment;
using BlueprintCore.Blueprints.References;
using DragonChanges.NewStuff;
using DragonChanges.NewStuff.VendorStuff;
using DragonChanges.Utils;
using DragonLibrary.Utils;
using Kingmaker.Blueprints.Items.Equipment;
using Kingmaker.Enums;

namespace DragonChanges.NewItems.Scrolls;

public class ColdRayScroll
{
    // edit
    private const string item = "ColdRayScroll";
    private const string itemguid = Guids.ColdRayScroll;
    private const string settingName = "elementalray";
    [DragonConfigure(priority: ConfigurePriority.Last)]
    public static void Configure()
    {
        if (SettingsAction.GetSetting<bool>(settingName))
        {
            Main.log.Log($"{item} item enabled, configuring");
            ConfigureEnabled();
        }
        else
        {
            Main.log.Log($"{item} disabled, configuring dummy");
            ConfigureDummy();
        }
    }
    public static void ConfigureDummy()
    {
        ItemEquipmentUsableConfigurator.New(item, itemguid).Configure();
    }
    public static void ConfigureEnabled()
    {
        string spritepath = "Abilities.HellIceRay.png";
        if (SettingsAction.GetSetting<bool>("darthicons"))
            spritepath = "Darth.Hellice_Ray_Scroll.png";
        var scrollconfig = ItemEquipmentUsableConfigurator.New(item, itemguid)
            .SetCost(1650)
            .SetWeight(0.2f)
            .SetDestructible(true)
            .SetShardItem(ItemRefs.PaperShardItem.Reference.Get())
            .SetInventoryPutSound("ScrollPut")
            .SetInventoryTakeSound("ScrollTake")
            .SetTrashLootTypes(TrashLootType.Scrolls | TrashLootType.Scrolls_RE)
            .SetAbility(Guids.ColdRay)
            .SetSpendCharges(true)
            .SetCharges(1)
            .SetCasterLevel(11)
            .SetSpellLevel(6)
            .SetType(UsableItemType.Scroll)
            .AddCopyScroll()
            .SetIcon(MicroAssetUtil.GetAssemblyResourceSprite(spritepath));
        var scroll = scrollconfig.Configure();
        AneviaVendor.AddItem(scroll, AneviaVendor.ItemType.Scroll, 99);
        RandomHelpers.AddScrollToCrafting(scroll);
    }
}