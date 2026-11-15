using BlueprintCore.Blueprints.Configurators.UnitLogic.ActivatableAbilities;
using BlueprintCore.Blueprints.CustomConfigurators.Classes;
using BlueprintCore.Blueprints.References;
using BlueprintCore.Utils;
using DragonChanges.Utils;
using DragonLibrary.Utils;
using Kingmaker.Blueprints;
using Kingmaker.Blueprints.Classes;
using Kingmaker.Blueprints.Classes.Prerequisites;
using Kingmaker.UnitLogic.ActivatableAbilities;
using UnityEngine;

namespace DragonChanges.NewStuff.MythicAbilities;

internal static class LimitlessAspects
{
    // edit
    internal const string feature = "LimitlessAspects";
    internal const string featureguid = Guids.LimitlessAspect;
    internal const string settingName = "limitlessaspects";
    internal const string settingDescription = "Add new Mythic Ability, Limitless Aspects";
    internal const string featurename = "Limitless Aspects";
    internal const string featuredescription = "The number of {g|Encyclopedia:Combat_Round}rounds{/g} per day for your Shifter Aspect abilities is no longer limited.";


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
            .AddPrerequisiteFeaturesFromList(group: Prerequisite.GroupType.All, features: [
                FeatureRefs.ShifterAspectManticore.ToString(), FeatureSelectionRefs.DragonAspectSelection.ToString(),
                FeatureRefs.ShifterAspectFiend.ToString(), FeatureRefs.ShifterAspectGriffon.ToString(),
                FeatureRefs.ShifterAspectWereTouchedFeature.ToString(),
                FeatureSelectionRefs.ShifterAspectSelectionFeature.ToString()])
            .Configure();
        AddToAbilities(x);
        return x;
    }
    
    public static void AddToAbilities(BlueprintFeature limitlessfeature)
    {
        Blueprint<BlueprintReference<BlueprintActivatableAbility>>[] abilities =
        [
            ActivatableAbilityRefs.ShifterAspectBearAbility, ActivatableAbilityRefs.ShifterAspectFeyAbility,
            ActivatableAbilityRefs.ShifterAspectBoarAbility, ActivatableAbilityRefs.ShifterAspectManticoreAbility,
            ActivatableAbilityRefs.ShifterAspectGriffonAbility, ActivatableAbilityRefs.ShifterAspectWereTouchedAbility,
            ActivatableAbilityRefs.ShifterChimeraAspectAcitvatableAbility, ActivatableAbilityRefs.ShifterChimeraAspectAcitvatableAbilityFinal,
            ActivatableAbilityRefs.ShifterChimeraAspectAcitvatableAbilityGreater, ActivatableAbilityRefs.ShifterAspectDinosaurAbility,
            ActivatableAbilityRefs.ShifterAspectElephantAbility, ActivatableAbilityRefs.ShifterAspectHorseAbility,
            ActivatableAbilityRefs.ShifterAspectLizardAbility, ActivatableAbilityRefs.ShifterAspectSpiderAbility,
            ActivatableAbilityRefs.ShifterAspectTigerAbility, ActivatableAbilityRefs.ShifterAspectWolverineAbility,
            ActivatableAbilityRefs.FiendflashShifterAspectDaemonAbility, ActivatableAbilityRefs.FiendflashShifterAspectDemonAbility,
            ActivatableAbilityRefs.FiendflashShifterAspectDevilAbility, ActivatableAbilityRefs.FiendflashShifterAspectGreaterDaemonAbility,
            ActivatableAbilityRefs.FiendflashShifterAspectGreaterDemonAbility, ActivatableAbilityRefs.FiendflashShifterAspectGreaterDevilAbility,
            ActivatableAbilityRefs.ShifterChimericFiendAcitvatableAbility, ActivatableAbilityRefs.ShifterAspectFiendAbility,
            ActivatableAbilityRefs.DragonbloodShifterBlackAbility, ActivatableAbilityRefs.DragonbloodShifterBlueAbility,
            ActivatableAbilityRefs.DragonbloodShifterBrassAbility, ActivatableAbilityRefs.DragonbloodShifterBronzeAbility,
            ActivatableAbilityRefs.DragonbloodShifterCopperAbility, ActivatableAbilityRefs.DragonbloodShifterGoldAbility,
            ActivatableAbilityRefs.DragonbloodShifterGreenAbility, ActivatableAbilityRefs.DragonbloodShifterRedAbility,
            ActivatableAbilityRefs.DragonbloodShifterSilverAbility, ActivatableAbilityRefs.DragonbloodShifterWhiteAbility
        ];

        foreach (var ability in abilities)
        {
            try
            {
                ActivatableAbilityConfigurator.For(ability)
                    .EditComponent<ActivatableAbilityResourceLogic>(c => DoThing(c ,limitlessfeature))
                    .Configure();
            }
            catch (Exception e)
            {
                Main.log.Log($"Couldn't add Limitless to {ability}, no component, skipping");
            }
        }
    }

    private static void DoThing(ActivatableAbilityResourceLogic component, BlueprintFeature limitlessfeature)
    {
        component.m_UseListForFreeBlueprints = true;
        if (component.m_FreeBlueprints == null)
        {
            component.m_FreeBlueprints =
                [component?.m_FreeBlueprint, limitlessfeature.ToReference<BlueprintUnitFactReference>()];
        }
        else
        {
            component.m_FreeBlueprints =
                [.. component.m_FreeBlueprints, limitlessfeature.ToReference<BlueprintUnitFactReference>()];
        }
    }
}