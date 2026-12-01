using HarmonyLib;
using Kitchen;
using Unity.Entities;

namespace CopyPaste
{
    /// <summary>
    /// The "Lock settings by day" option: while it's on, the settings Copy Paste handles can't be
    /// changed during the day. Practice mode is exempt. Vanilla's SaveConveyors,
    /// SaveRotatingConveyors and SaveVariableProviders record these settings during practice and
    /// put them onto the kitchen that loads afterwards, so practice is where they're meant to be
    /// tried out.
    ///
    /// The only three ways vanilla changes them during the day, each blocked where it happens:
    ///   Direction  InteractRotatePush (interact with a rotating grabber)
    ///   Filter     ConfigureGrabbers (a player puts an item on a smart grabber; this includes the
    ///              first filter on an unset one, which until then grabs anything)
    ///   Variable   SwitchVariableProvider (interact with a switchable provider)
    /// Each check runs when that system does, so it's never a frame late at the start of a day.
    ///
    /// Only the host runs these systems, so only the host's setting counts.
    /// </summary>
    internal static class DayLock
    {
        private static World _world;
        private static EntityQuery _day;
        private static EntityQuery _practice;

        public static bool IsLocked(World world)
        {
            if (!CopyPasteSettings.LockDuringDay || world == null)
            {
                return false;
            }
            if (_world != world)
            {
                // One pair of queries per world; the game keeps a single world for the session.
                _world = world;
                _day = world.EntityManager.CreateEntityQuery(ComponentType.ReadOnly<SIsDayTime>());
                _practice = world.EntityManager.CreateEntityQuery(ComponentType.ReadOnly<SPracticeMode>());
            }
            return !_day.IsEmptyIgnoreFilter && _practice.IsEmptyIgnoreFilter;
        }
    }

    [HarmonyPatch(typeof(InteractRotatePush), "IsPossible")]
    internal static class DayLockRotatePatch
    {
        private static void Postfix(InteractRotatePush __instance, ref bool __result)
        {
            if (__result && DayLock.IsLocked(__instance.World))
            {
                __result = false;
            }
        }
    }

    [HarmonyPatch(typeof(SwitchVariableProvider), "IsPossible")]
    internal static class DayLockProviderPatch
    {
        private static void Postfix(SwitchVariableProvider __instance, ref bool __result)
        {
            if (__result && DayLock.IsLocked(__instance.World))
            {
                __result = false;
            }
        }
    }

    /// <summary>
    /// ConfigureGrabbers does nothing but copy a placed item into a smart grabber's filter, so
    /// skipping it skips only that. The item is still placed. PostTransferTidy destroys the
    /// transfer entities it reads, so a skipped one isn't applied later when the day ends.
    /// </summary>
    [HarmonyPatch(typeof(ConfigureGrabbers), "OnUpdate")]
    internal static class DayLockFilterPatch
    {
        private static bool Prefix(ConfigureGrabbers __instance)
        {
            return !DayLock.IsLocked(__instance.World);
        }
    }
}
