using HarmonyLib;

namespace FancyLiquidScanner;

[HarmonyPatch(typeof(ChemScannerUIManager), "RefreshUI")]
internal static class ChemRefreshPatch
{
	[HarmonyPrepare]
	private static bool Prepare()
	{
		return ModEntry.PatchesReady;
	}

	[HarmonyPostfix]
	private static void Postfix(ChemScannerUIManager __instance)
	{
		ModEntry.Refresh(__instance);
	}
}
