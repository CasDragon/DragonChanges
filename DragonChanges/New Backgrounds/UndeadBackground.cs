using BlueprintCore.Blueprints.CustomConfigurators.Classes;
using BlueprintCore.Blueprints.References;
using DragonChanges.Utils;
using DragonLibrary.Utils;
using Kingmaker.Blueprints.Classes;

namespace DragonChanges.New_Backgrounds;

internal static class UndeadBackground
{
    // edit
    internal const string feature = "UndeadBackground";
    internal const string featureguid = Guids.UndeadBackground;
    internal const string settingName = "undeadbackground";
    internal const string settingDescription = "Enables a new background that makes the character undead. Extremely overpowered";
    internal const string featurename = "Undead";
    internal const string featuredescription = "Once you were alive. Now you are not. Your body moves regardless.";


    // don't edit
    [DragonLocalizedString(featurenamekey, featurename)]
    internal const string featurenamekey = $"{feature}.name";

    [DragonLocalizedString(featuredescriptionkey, featuredescription)]
    internal const string featuredescriptionkey = $"{feature}.description";


    [DragonConfigure]
    [DragonSetting(SettingCategories.NewFeatures, settingName, settingDescription, false)]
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
            .AddToFeatureSelection(FeatureSelectionRefs.BackgroundsWandererSelection.ToString())
            .AddFacts([FeatureRefs.UndeadImmunities.ToString()])
            .Configure();
        return x;
    }
}