using HarmonyLib;

namespace BetterLiquidScanner;

[HarmonyPatch(typeof(WaterScannerUIManager), "RefreshUI")]
internal static class WaterRefreshPatch
{
	[HarmonyPrepare]
	private static bool Prepare()
	{
		return ModEntry.PatchesReady;
	}

	[HarmonyPostfix]
	private static void Postfix(WaterScannerUIManager __instance)
	{
		ModEntry.Refresh(__instance);
	}
}
