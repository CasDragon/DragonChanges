using BlueprintCore.Blueprints.References;
using DragonLibrary.Utils;
using Kingmaker.Blueprints;
using Kingmaker.Craft;

namespace DragonChanges.Content;

public class PotionExtension
{
    private const string settingName = "extendbrewpotion";
    private const string settingDescription = "Extends the Brew Potions to go all the way up to level 9 potions";
    [DragonConfigure]
    [DragonSetting(SettingCategories.NewItems, settingName, settingDescription)]
    public static void Configure()
    {
        if (SettingsAction.GetSetting<bool>(settingName))
        {
            ExtendBrewPotions();
        }
    }
    
    private static void ExtendBrewPotions()
    {
        Main.log.Log("Extending the brew potions in craftroot");
        var bp = CraftRootRefs.CraftRoot.Reference.Get();
        var brewfeat = FeatureRefs.BrewPotions.Reference.Get().ToReference<BlueprintFeatureReference>();
        var item = IngredientRefs.AlchemistsKit6Item.Reference.Get().ToReference<BlueprintItemReference>();
        bp.m_PotionRequirements = [.. bp.m_PotionRequirements,
            new CraftRequirements() {RequiredFeature = brewfeat, RequiredItems = [item] },
            new CraftRequirements() {RequiredFeature = brewfeat, RequiredItems = [item] },
            new CraftRequirements() {RequiredFeature = brewfeat, RequiredItems = [item] }
        ];
        bp.m_PotionRequirements[3].RequiredFeature = brewfeat;
        bp.m_PotionRequirements[4].RequiredFeature = brewfeat;
        bp.m_PotionRequirements[5].RequiredFeature = brewfeat;
    }
}