using System;
using HarmonyLib;
using UnityEngine;
using Object = UnityEngine.Object;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace BetterLiquidScanner;

internal sealed class ScannerStartup : MonoBehaviour
{
	private void Update()
	{
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Invalid comparison between Unknown and I4
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Invalid comparison between Unknown and I4
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		if (!ModEntry.Enabled)
		{
			return;
		}
		try
		{
			if (!LocalizationSettings.HasSettings)
			{
				return;
			}
			AsyncOperationHandle<LocalizationSettings> initializationOperation = LocalizationSettings.InitializationOperation;
			if (!initializationOperation.IsDone)
			{
				return;
			}
			if ((int)initializationOperation.Status != 1)
			{
				throw new InvalidOperationException("Localization initialization failed; scanner patches withheld.");
			}
			AsyncOperationHandle<Locale> selectedLocaleAsync = LocalizationSettings.SelectedLocaleAsync;
			if (!selectedLocaleAsync.IsDone || (Object)(object)selectedLocaleAsync.Result == (Object)null)
			{
				return;
			}
			AsyncOperationHandle<StringTable> tableAsync = ((LocalizedDatabase<StringTable, StringTableEntry>)(object)LocalizationSettings.StringDatabase).GetTableAsync(((TableReference)("Mechanic")), selectedLocaleAsync.Result);
			if (!tableAsync.IsDone)
			{
				return;
			}
			if ((int)tableAsync.Status != 1 || (Object)(object)tableAsync.Result == (Object)null)
			{
				throw new InvalidOperationException("Mechanic translation table failed; scanner patches withheld.");
			}
			LocaleIdentifier identifier = selectedLocaleAsync.Result.Identifier;
			L10n.SetLabelLocale(identifier.Code);
			LocalizationSettings.SelectedLocaleChanged -= L10n.OnLabelLocaleChanged;
			LocalizationSettings.SelectedLocaleChanged += L10n.OnLabelLocaleChanged;
			ModEntry.PatchesReady = true;
			new Harmony("mod." + L10n.ModId).PatchAll(typeof(ModEntry).Assembly);
			identifier = selectedLocaleAsync.Result.Identifier;
			Debug.Log((object)("[BetterLiquidScanner] Deferred scanner patches installed; locale=" + identifier.Code));
		}
		catch (Exception ex)
		{
			ModEntry.PatchesReady = false;
			new Harmony("mod." + L10n.ModId).UnpatchAll("mod." + L10n.ModId);
			Debug.LogError((object)("[BetterLiquidScanner] Scanner startup stopped: " + ex));
		}
		Object.Destroy((Object)(object)((Component)this).gameObject);
	}
}
