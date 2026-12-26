using BlueprintCore.Blueprints.Configurators;
using BlueprintCore.Blueprints.CustomConfigurators.Classes;
using BlueprintCore.Blueprints.References;
using DragonChanges.Utils;
using DragonLibrary.Utils;
using HarmonyLib;
using Kingmaker.Blueprints;
using Kingmaker.Blueprints.Classes;
using Kingmaker.Blueprints.Root;
using Kingmaker.Designers.Mechanics.Facts;
using Kingmaker.EntitySystem.Stats;
using Kingmaker.Enums;
using Kingmaker.Modding;
using Kingmaker.UnitLogic.Buffs;
using Kingmaker.UnitLogic.FactLogic;
using Kingmaker.UnitLogic.Mechanics;
using Kingmaker.UnitLogic.Mechanics.Properties;
using Kingmaker.Utility;
using Kingmaker.View;
using Kingmaker.Visual.Mounts;
using Owlcat.Runtime.Core.Utils;
using UnityEngine;

namespace DragonChanges.NewStuff.Pets
{
    internal class GriffonMount
    {
        internal const string GriffonUnit = "GriffonMount";
        internal const string GriffonFeature = "GriffonMount-feature";
        internal const string GriffonMountPortrait = "griffonmountportrait";
        internal const string settingName = "griffonmount";
        internal const string settingDescription = "Adds a new griffon mount, and then adds it to mount selections";
        internal const string featurename = "Animal Companion - Griffon";
        internal const string featuredescription = "{g|Encyclopedia:Size}Size{/g}: Large {g|Encyclopedia:Speed}Speed{/g}: 50 ft. {g|Encyclopedia:Armor_Class}AC{/g}: +4 natural armor {g|Encyclopedia:Attack}Attacks{/g}: bite ({g|Encyclopedia:Dice}1d6{/g}) {g|Encyclopedia:Ability_Scores}Ability scores{/g}: {g|Encyclopedia:Strength}Str{/g} 10, {g|Encyclopedia:Dexterity}Dex{/g} 17, {g|Encyclopedia:Constitution}Con{/g} 14, {g|Encyclopedia:Intelligence}Int{/g} 5, {g|Encyclopedia:Wisdom}Wis{/g} 13, {g|Encyclopedia:Charisma}Cha{/g} 8 Special qualities: flying attack, immunity to ground-based effects, such as difficult terrain. At 7th level, a griffon gains Dex +2, Con +2, 2 claw attacks (1d4), and the {g|FeatureHeavyLanding}heavy landing{/g} and {g|FeaturePounce}pounce{/g} abilities.";
        //
        [DragonLocalizedString(GriffonFeatureName, featurename)]
        internal const string GriffonFeatureName = "griffonmountfeature.name";
        [DragonLocalizedString(GriffonFeatureDescription, featuredescription, true)]
        internal const string GriffonFeatureDescription = "griffonmountfeature.description";

        [DragonConfigure]
        [DragonSetting(SettingCategories.NewFeatures, settingName, settingDescription)]
        public static void Configure()
        {
            if (SettingsAction.GetSetting<bool>(settingName))
            {
                Main.log.Log("Configuring griffon mount");
                BlueprintUnit unit = CreateGriffonMount();
                BlueprintFeature feature = CreateGriffonMountFeature(unit);
                PetUtils.AddPetToAll(feature);
            }
            else
            {
                Main.log.Log("Griffon mount feature disabling, configuring dummies");
                FeatureConfigurator.New(GriffonFeature, Guids.GriffonMountFeature)
                    .Configure();
                UnitConfigurator.New(GriffonUnit, Guids.GriffonMountUnit)
                    .Configure();
                GriffonUpgrade.ConfigureDummy();
            }
        }
        public static BlueprintFeature CreateGriffonMountFeature(BlueprintUnit griffonmountunit)
        {
            Main.log.Log("Creating griffon mount feature");
            return FeatureConfigurator.New(GriffonFeature, Guids.GriffonMountFeature)
                .AddPet(pet: griffonmountunit,
                        type: PetType.AnimalCompanion,
                        progressionType: PetProgressionType.AnimalCompanion,
                        levelRank: FeatureRefs.AnimalCompanionRank.ToString(),
                        upgradeFeature: GriffonUpgrade.ConfigureEnabled(),
                        upgradeLevel: 7,
                        useContextValueLevel: false,
                        forceAutoLevelup: false,
                        destroyPetOnDeactivate: false,
                        levelContextValue: new ContextValue()
                        {
                            ValueType = ContextValueType.Simple,
                            Value = 0,
                            ValueRank = AbilityRankType.Default,
                            Property = UnitProperty.None,
                            m_AbilityParameter = AbilityParameterType.Level
                        })
                .AddPrerequisitePet(noCompanion: true)
                .AddBuffExtraEffects(checkedBuff: BuffRefs.MountedBuff.ToString(),
                        extraEffectBuff: BuffRefs.HippogriffFlyingAttackRiderBuff.ToString(),
                        useBaffContext: false)
                .SetDisplayName(GriffonFeatureName)
                .SetDescription(GriffonFeatureDescription)
                .SetReapplyOnLevelUp(true)
                .SetIsClassFeature(true)
                //.SetIcon("assets/icons/griffonmount.png")
                .AddFeatureToPet(FeatureRefs.MagicalBeastType.ToString())
                .Configure();
        }
        public static BlueprintUnit CreateGriffonMount()
        {
            Main.log.Log("Creating griffon mount unit");
            BlueprintUnit oghorse = TTTHelpers.CreateCopy<BlueprintUnit>(UnitRefs.AnimalCompanionUnitHorse.Reference.Get());
            Polymorph phorse = BuffRefs.ShifterWildShapeGriffonBuff.Reference.Get().GetComponent<Polymorph>()!;
            return UnitConfigurator.New(GriffonUnit, Guids.GriffonMountUnit)
                .CopyFrom(oghorse, typeof(AddClassLevels), typeof(CMDBonusAgainstManeuvers))
                .SetPrefab(phorse!.m_Prefab.AssetId)
                .SetType(UnitTypeRefs.EagleGiant.ToString())
                .SetPortrait(phorse.m_Portrait)
                .AddSecondaryAttacks(ItemWeaponRefs.Talon1d4.ToString(), ItemWeaponRefs.Talon1d4.ToString())
                .SetStrength(10)
                .SetDexterity(17)
                .SetConstitution(14)
                .SetIntelligence(5)
                .SetWisdom(13)
                .SetCharisma(8)
                .AddClassSkill(StatType.SkillAthletics)
                .AddClassSkill(StatType.SkillPerception)
                .SetSpeed(new Feet(50))
                .AddAllowDyingCondition()
                .AddResurrectOnRest()
                .AddLockEquipmentSlot(slotType: LockEquipmentSlot.SlotType.MainHand)
                .AddLockEquipmentSlot(slotType: LockEquipmentSlot.SlotType.OffHand)
                .AddFacts(facts: [FeatureRefs.HeadLocatorFeature.ToString()])
                .SetGender(Gender.Male)
                .SetSize(Size.Large)
                .SetIsLeftHanded(false)
                .SetAlignment(Alignment.TrueNeutral)
                .SetFaction(FactionRefs.Neutrals.ToString())
                .SetBrain("cf986dd7ba9d4ec46ad8a3a0406d02ae")
                .SetBaseAttackBonus(0)
                .SetMaxHP(0)
                .SetIsCheater(false)
                .SetIsFake(false)
                .SetSkills(oghorse.Skills)
                .SetAddFacts([UnitFactRefs.NaturalArmor4.ToString(),
                                UnitFactRefs.ReducedReach.ToString(),
                                FeatureRefs.TripDefenseFourLegs.ToString(),
                                FeatureRefs.AnimalCompanionSlotFeature.ToString(),
                                FeatureRefs.AnimalType.ToString(),
                                FeatureRefs.HippogriffFlyingAttackFeature.ToString(),
                                FeatureRefs.HippogriffImmunitytoGroundFeature.ToString()])
                .SetColor(new Color(0.15f, 0.15f, 0.15f, 1.0f))
                .SetVisual(oghorse.Visual)
                .SetBody(oghorse.Body)
                .SetFactionOverrides(new FactionOverrides())
                .SetAlternativeBrains()
                .SetAdditionalTemplates()
                .Configure();
        }

        [HarmonyPatch(typeof(OwlcatModificationsManager))]
        public static class PatchUnicornOnLoad
        {
            private static string griffonprefab = BuffRefs.ShifterWildShapeGriffonBuff.Reference.Get().GetComponent<Polymorph>()!.m_Prefab.AssetId;

            [HarmonyPostfix]
            [HarmonyPatch(nameof(OwlcatModificationsManager.OnResourceLoaded))]
            public static void OnResourceLoaded_UnicornPatch(object resource, string guid)
            {
                if (guid != griffonprefab)
                    return;
                if (resource is UnitEntityView view)
                {
                    Main.log.Log("Start patching griffon prefab for mounting");
                    PatchUnicornAsset(view);
                    Main.log.Log("Finised patching griffon prefab");
                }
            }
            public static Transform CreateMountBone(Transform parent, string type, Vector3 posOffset, Vector3? rotOffset = null)
            {
                var offsetBone = new GameObject($"Saddle_{type}_parent");
                offsetBone.transform.SetParent(parent);
                offsetBone.transform.localPosition = posOffset;
                if (rotOffset.HasValue)
                    offsetBone.transform.localEulerAngles = rotOffset.Value;

                var target = new GameObject($"Saddle_{type}");
                target.transform.SetParent(offsetBone.transform);

                return target.transform;
            }

            public static void PatchUnicornAsset(UnitEntityView view)
            {
                MountOffsets mountOffsets = view.gameObject.AddComponent<MountOffsets>();
                Vector3? rotOffset = new Vector3(0f, 0f, 0f);
                mountOffsets.Root = CreateMountBone(view.gameObject.transform, "Pelvis", new Vector3(0f, 0f, 0f), rotOffset);
                mountOffsets.RootBattle = mountOffsets.Root;
                mountOffsets.PelvisIkTarget = CreateMountBone(view.Pelvis.FindChildRecursive("Chest_M"), "Pelvis", new Vector3(0f, 0f, 0f), rotOffset);
                mountOffsets.LeftFootIkTarget = CreateMountBone(view.Pelvis.FindChildRecursive("Chest_M"), "LeftFoot", new Vector3(0f, 0f, 0f), new Vector3(0f, 0f, 0f));
                mountOffsets.RightFootIkTarget = CreateMountBone(view.Pelvis.FindChildRecursive("Chest_M"), "RightFoot", new Vector3(0f, 0f, 0f), new Vector3(0f, 0f, 0f));
                mountOffsets.LeftKneeIkTarget = CreateMountBone(view.Pelvis.FindChildRecursive("Chest_M"), "LeftKnee", new Vector3(0f, 0f, 0f), rotOffset);
                mountOffsets.RightKneeIkTarget = CreateMountBone(view.Pelvis.FindChildRecursive("Chest_M"), "RightKnee", new Vector3(0f, 0f, 0f), rotOffset);
                mountOffsets.Hands = CreateMountBone(view.Pelvis.FindChildRecursive("Chest_M"), "Hands", new Vector3(0f, 0f, 0f), rotOffset);


                var offsetConfig = ScriptableObject.CreateInstance<RaceMountOffsetsConfig>();
                offsetConfig.name = "Griffon_MountConfig";

                offsetConfig.offsets = [
                        new RaceMountOffsetsConfig.MountOffsetData() {
                    Races = BlueprintRoot.Instance.Progression.m_CharacterRaces.ToList(),
                    RootPosition = new Vector3(0f, 0f, 0.5f),
                    RootBattlePosition = new Vector3(0f, 0f, 0.5f),

                    SaddleRootPosition = Vector3.zero,
                    SaddleRootScale = Vector3.one,
                    SaddleRootRotation = new Vector4(0, 0, 0, 1),

                    PelvisPosition = Vector3.zero,
                    PelvisRotation = new Vector4(0, 0, 0, 1),

                    LeftFootPosition = Vector3.zero,
                    LeftFootRotation = new Vector4(0, 0, 0, 1),

                    RightFootPosition = Vector3.zero,
                    RightFootRotation = new Vector4(0, 0, 0, 1),

                    LeftKneePosition = Vector3.zero,

                    RightKneePosition = Vector3.zero,

                    HandsPosition = new Vector3(0.15f, -0.4f, 1.2f),

                    PelvisPositionWeight = 0.9f,
                    PelvisRotationWeight = 1.0f,
                    FootsPositionWeight = 1.0f,
                    FootsRotationWeight = 1.0f,
                    KneesBendWeight = 1.0f,
                    HandsPositionWeight = 1.0f,
                    HandsMappingWeight = 0.7f,
                }
                    ];
                mountOffsets.OffsetsConfig = offsetConfig;
                var horse = ResourcesLibrary.TryGetResource<UnitEntityView>(UnitRefs.SableMarineAnimalCompanionHippogriff.Reference.Get().Prefab.AssetId);
                var horseobj = UnityEngine.Object.Instantiate(horse!.GetComponent<MountOffsets>());
                //offsets.OffsetsConfig = horseobj.OffsetsConfig;
                mountOffsets.MediumOffsetsConfig = horseobj.MediumOffsetsConfig;
                mountOffsets.LargeOffsetsConfig = horseobj.LargeOffsetsConfig;
                mountOffsets.MediumOffsetsConfig = horseobj.MediumOffsetsConfig;
            }
        }
    }
}
