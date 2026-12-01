using System;
using System.Reflection;
using HarmonyLib;
using KitchenMods;
using UnityEngine;

namespace CopyPaste
{
    /// <summary>
    /// Entry point. Copy Paste lets a player in Advanced Build Mode (the night-time crane) copy
    /// the settings of one appliance and paste them onto another appliance of the same type:
    /// hold the game's ready-up button (K / Y by default) to copy, tap it to paste.
    ///
    /// Supported settings (the ones vanilla only lets you change during the day and in practice):
    ///   rotating grabbers        - direction (CConveyPushRotatable.Target)
    ///   smart grabbers           - item filter (CConveyPushItems.SpecificType/Components)
    ///   switchable providers     - selected item (CVariableProvider.Current)
    ///
    /// How it fits together:
    ///   Host:          CopyPasteSystem reads every player's vanilla input (CInputData), which
    ///                  online guests already send to the host, so copy/paste itself needs the
    ///                  mod on the host only. It sends feedback snapshots (FeedbackChannel).
    ///   Every machine: the FeedbackChannel patch receives the snapshots and CopyPasteVisuals
    ///                  draws that machine's own players' popups and previews. Guests without
    ///                  the mod silently drop the snapshots.
    ///
    /// Separately, the "Lock by day" option (DayLock, off by default) stops those same settings
    /// from being changed during the day, except in practice mode.
    /// </summary>
    public class ModMain : IModInitializer
    {
        public const string Id = "zambie.copypaste";
        public const string Name = "Copy Paste";
        public const string Version = "0.3.0";

        private static Harmony _harmony;

        public void PostActivate(KitchenMods.Mod mod)
        {
            CopyPasteSettings.Load();
            Log($"v{Version} loaded ({CopyPasteSettings.Describe()})");

            if (_harmony == null)
            {
                _harmony = new Harmony(Id);
                // One patch class at a time (PatchAll stops at the first failure), so a game
                // update that breaks one patch leaves the others working. Copy/paste itself
                // needs none: FeedbackChannel's patch shows popups and previews, and the
                // DayLock patches enforce "Lock by day".
                foreach (Type type in AccessTools.GetTypesFromAssembly(typeof(ModMain).Assembly))
                {
                    if (type.GetCustomAttributes(typeof(HarmonyPatch), false).Length == 0)
                    {
                        continue;
                    }
                    try
                    {
                        foreach (MethodInfo method in _harmony.CreateClassProcessor(type).Patch() ?? new System.Collections.Generic.List<MethodInfo>())
                        {
                            Log($"Patched {method.DeclaringType?.FullName}.{method.Name} ({type.Name})");
                        }
                    }
                    catch (Exception e)
                    {
                        LogError($"Couldn't apply {type.Name}, so that part won't work: {e}");
                    }
                }
            }
        }

        public void PreInject() { }

        public void PostInject() { }

        // Everything goes to Player.log:
        // %USERPROFILE%\AppData\LocalLow\It's Happening\PlateUp\Player.log
        internal static void Log(string message) => Debug.Log($"[{Name}] {message}");
        internal static void LogWarning(string message) => Debug.LogWarning($"[{Name}] {message}");
        internal static void LogError(string message) => Debug.LogError($"[{Name}] {message}");
    }
}
