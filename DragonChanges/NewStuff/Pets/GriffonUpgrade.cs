using BlueprintCore.Blueprints.CustomConfigurators.Classes;
using BlueprintCore.Blueprints.References;
using DragonChanges.Utils;
using DragonLibrary.Utils;
using Kingmaker.Blueprints.Classes;
using Kingmaker.EntitySystem.Stats;
using Kingmaker.Enums;
using Kingmaker.UnitLogic;

namespace DragonChanges.NewStuff.Pets;

internal static class GriffonUpgrade
{
    // edit
    internal const string feature = "griffonupgrade";
    internal const string featureguid = Guids.GriffonUpgrade;
    internal const string featurename = "Griffon Upgrade Feature";
    internal const string featuredescription = "Grants 2 claws, 2 to dex/con, and pounce/heavy landing";

    // don't edit
    [DragonLocalizedString(featurenamekey, featurename)]
    internal const string featurenamekey = $"{feature}.name";

    [DragonLocalizedString(featuredescriptionkey, featuredescription)]
    internal const string featuredescriptionkey = $"{feature}.description";
    
    public static void ConfigureDummy()
    {
        FeatureConfigurator.New(feature, featureguid)
            .SetDisplayName(featurenamekey)
            .SetDescription(LocalizedStringHelper.disabledcontentstring)
            .Configure();
    }

    public static BlueprintFeature ConfigureEnabled()
    {
        var x = FeatureConfigurator.New(feature, featureguid)
            .SetDisplayName(featurenamekey)
            .SetDescription(featuredescriptionkey)
            .AddStatBonus(ModifierDescriptor.None, false, StatType.Dexterity, 2)
            .AddStatBonus(ModifierDescriptor.None, false, StatType.Constitution, 2)
            .AddFacts([FeatureRefs.Pounce.ToString(), FeatureRefs.HippogriffHeavyLandingFeature.ToString()])
            .AddAdditionalLimb(ItemWeaponRefs.Claw1d4.ToString())
            .AddAdditionalLimb(ItemWeaponRefs.Claw1d4.ToString())
            .SetHideInUI(true)
            .SetHideInCharacterSheetAndLevelUp(false)
            .SetHideNotAvailibleInUI(false)
            .Configure();
        return x;
    }
}