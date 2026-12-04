using BlueprintCore.Blueprints.Configurators.UnitLogic.ActivatableAbilities;
using BlueprintCore.Blueprints.CustomConfigurators.Classes;
using BlueprintCore.Blueprints.CustomConfigurators.UnitLogic.Buffs;
using BlueprintCore.Utils;
using DragonChanges.Utils;
using DragonLibrary.ModRefs;
using DragonLibrary.Utils;
using Kingmaker.Blueprints;
using Kingmaker.Blueprints.Classes;
using Kingmaker.UnitLogic.Abilities;
using Kingmaker.UnitLogic.ActivatableAbilities;
using Kingmaker.UnitLogic.Buffs.Blueprints;
using Kingmaker.UnitLogic.Commands.Base;
using UnityEngine;
using static TabletopTweaks.Core.MechanicsChanges.MetamagicExtention;

namespace DragonChanges.NewStuff.AutoMetamagics
{
    internal class AutoEncourage
    {
        // edit
        internal const string feature = "AutoEncourage";
        internal const string featureguid = Guids.AutoEncourage;
        // don't edit
        internal const string featurename = $"{feature}.name";
        internal const string featuredescription = $"{feature}.description";
        private static readonly Sprite icon = MicroAssetUtil.GetAssemblyResourceSprite("Abilities.AutoEncourage.png");
        [DragonConfigure]
        public static void Configure()
        {
            if (SettingsAction.GetSetting<bool>("autometamagics"))
            {
                if (ModCompat.tttbase)
                {
                    Main.log.Log($"{feature} feature enabled, configuring");
                    ConfigureEnabled();
                }
                else
                {
                    Main.log.Log($"TTT-Base wasn't found, configuring dummy for {feature}");
                    ConfigureDummy();
                }
            }
            else
            {
                Main.log.Log($"{feature} disabled, configuring dummy");
                ConfigureDummy();
            }
        }
        public static void ConfigureDummy()
        {
            FeatureConfigurator.New(feature, featureguid).Configure();
        }
        public static void ConfigureEnabled()
        {
            SimpleBlueprint encourage = BlueprintTool.Get<BlueprintFeature>(TTTBaseRefs.EncouragingSpellFeat);
            BlueprintFeature x = FeatureConfigurator.New(feature, featureguid)
                .SetDisplayName(featurename)
                .SetDescription(featuredescription)
                .AddRecommendationRequiresSpellbook()
                .AddRecommendationHasFeature(encourage)
                .AddPrerequisiteFeature(encourage)
                .AddToGroups(FeatureGroup.MythicAbility)
                .AddFacts([ConfigureAbility()])
                .Configure();
            FeatureConfigurator.For(encourage)
                .AddToIsPrerequisiteFor(x)
                .Configure();
        }
        // edit
        internal static string ability = "AutoEncourage-ability";
        internal static string abilityguid = Guids.AutoEncourageAbility;
        // don't edit
        internal static string abilityname = $"{ability}.name";
        internal static string abilitydescription = $"{ability}.description";

        public static BlueprintActivatableAbility ConfigureAbilityDummy()
        {
            return ActivatableAbilityConfigurator.New(ability, abilityguid)
                .Configure();
        }
        public static BlueprintActivatableAbility ConfigureAbility()
        {
            return ActivatableAbilityConfigurator.New(ability, abilityguid)
                .SetDisplayName(abilityname)
                .SetDescription(abilitydescription)
                .SetDeactivateIfCombatEnded(false)
                .SetDeactivateImmediately(true)
                .SetDeactivateIfOwnerUnconscious(true)
                .SetOnlyInCombat(false)
                .SetActivationType(AbilityActivationType.Immediately)
                .SetActivateWithUnitCommand(UnitCommand.CommandType.Swift)
                .SetBuff(ConfigureBuff())
                .SetIcon(icon)
                .Configure();
        }
        // edit
        internal static string buff = "AutoEncourage-buff";
        internal static string buffguid = Guids.AutoEncourageBuff;
        // don't edit
        internal static string buffname = $"{buff}.name";
        internal static string buffdescription = $"{buff}.description";

        public static BlueprintBuff ConfigureBuffDummy()
        {
            return BuffConfigurator.New(buff, buffguid)
                .Configure();
        }
        public static BlueprintBuff ConfigureBuff()
        {
            return BuffConfigurator.New(buff, buffguid)
                .SetDisplayName(buffname)
                .SetDescription(buffdescription)
                .AddAutoMetamagic(metamagic: (Metamagic)CustomMetamagic.Encouraging)
                .SetIsClassFeature(true)
                .SetStacking(StackingType.Ignore)
                .SetRanks(0)
                .SetIcon(icon)
                .Configure();
        }
    }
}
