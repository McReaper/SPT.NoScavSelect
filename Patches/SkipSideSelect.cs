using System;
using System.Reflection;
using System.Threading.Tasks;
using EFT;
using EFT.UI;
using HarmonyLib;
using SPTushonka.Reflection.Il2Cpp;
using SPTushonka.Reflection.Patching;

namespace NoScavSelect.Patches
{
    /// <summary>
    /// Pressing Play raises MainMenuShowOperation.ShowScreen(EMenuType.Play), which calls
    /// MatchmakerOperation.ShowMatchmakerSideSelection. That waits for matchmaker init, then
    /// opens the PMC/Scav screen whose Next handler is _ShowMatchmakerSideSelectionInternal_b__35_0.
    /// We intercept Play, force PMC, wait for the same init, and invoke that Next handler so the
    /// side screen is never built. Back on the map screen then returns to the main menu.
    /// ShowMatchmakerSideSelection itself is left alone, so mods that open it directly still get it.
    /// </summary>
    internal class SkipSideSelect : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(
                typeof(MainMenuShowOperation),
                nameof(MainMenuShowOperation.ShowScreen),
                new[] { typeof(EMenuType), typeof(bool) });
        }

        [PatchPrefix]
        private static bool Prefix(MainMenuShowOperation __instance, EMenuType screen)
        {
            if (screen != EMenuType.Play)
            {
                return true;
            }

            MatchmakerOperation matchmaker = __instance.Matchmaker;
            if (matchmaker == null)
            {
                return true;
            }

            SkipAsync(__instance, matchmaker).ContinueWith(t =>
            {
                if (t.Exception != null)
                {
                    Plugin.LogSource.LogError(t.Exception);
                }
            }, TaskContinuationOptions.OnlyOnFaulted);

            return false;
        }

        private static async Task SkipAsync(MainMenuShowOperation menu, MatchmakerOperation matchmaker)
        {
            matchmaker._raidSettings.Side = ESideType.Pmc;
            if (menu._raidSettings != null)
            {
                menu._raidSettings.Side = ESideType.Pmc;
            }

            bool ready = await matchmaker.WaitForMatchmakerInitialization().AsManaged();
            if (!ready)
            {
                Plugin.LogSource.LogWarning("[No Scav Select] matchmaker init failed; side selection was not skipped.");
                return;
            }

            matchmaker._ShowMatchmakerSideSelectionInternal_b__35_0();
        }
    }
}
