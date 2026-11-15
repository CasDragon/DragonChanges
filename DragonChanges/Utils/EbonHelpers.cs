extern alias Ebon;
using DragonLibrary.Utils;
using Ebon::EbonsContentMod.Utilities;
using Kingmaker.UnitLogic.Abilities.Blueprints;

namespace DragonChanges.Utils;

public class EbonHelpers
{
    public static void FixRays(BlueprintAbility spell, float secondaryMaxDistance = 30f)
    {
        if (!ModCompat.IsModEnabled("EbonsContentMod"))
            return;
        MultiProjectileUtilities.MultiProjectileFixer(spell, secondaryMaxDistance);
    }
}