using BlueprintCore.Blueprints.CustomConfigurators.Classes;
using BlueprintCore.Blueprints.References;
using DragonChanges.Utils;
using DragonLibrary.Utils;
using Kingmaker.Blueprints.Classes;
using Kingmaker.Blueprints.Classes.Prerequisites;
using Kingmaker.Blueprints.Classes.Spells;

namespace DragonChanges.NewStuff.Feats;

internal static class HexDelight
{
    // edit
    internal const string feature = "HexDelight";
    internal const string featureguid = Guids.HexDelight;
    internal const string settingName = "hexdelight";
    internal const string settingDescription = "New feat line that gives bonus DC to hexes";
    internal const string featurename = "Hexer's Delight";
    internal const string featuredescription = "You just love hexing people. Your Hex DC increase by 5. This feat can be taken 4 times.";

    internal const string iconname = "Abilities.feature.png";

    // don't edit
    [DragonLocalizedString(featurenamekey, featurename)]
    internal const string featurenamekey = $"{feature}.name";

    [DragonLocalizedString(featuredescriptionkey, featuredescription)]
    internal const string featuredescriptionkey = $"{feature}.description";


    [DragonConfigure]
    [DragonSetting(SettingCategories.NewFeatures, settingName, settingDescription)]
    public static void Configure()
    {
        if (SettingsAction.GetSetting<bool>(settingName))
        {
            Main.log.Log($"{feature} feature enabled, configuring");
            ConfigureEnabled();
        }
        else
        {
            Main.log.Log($"{feature} disabled, configuring dummy");
            ConfigureDummy();
        }
    }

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
            .AddIncreaseSpellDescriptorDC(5, SpellDescriptor.Hex, spellsOnly: false)
            .AddPrerequisiteFeaturesFromList(group: Prerequisite.GroupType.Any, amount: 1, features:
                [FeatureSelectionRefs.WitchHexSelection.ToString(), FeatureSelectionRefs.ShamanHexSelection.ToString(),
                FeatureSelectionRefs.PlagueHexSelection.ToString(), FeatureSelectionRefs.HexcrafterMagusHexArcanaSelection.ToString(),
                FeatureSelectionRefs.HexcrafterMagusHexMagusSelection.ToString()])
            .SetRanks(4)
            .Configure();
        return x;
    }
}