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
			if (!selectedLocaleAsync.IsDone || selectedLocaleAsync.Result == null)
			{
				return;
			}
			AsyncOperationHandle<StringTable> tableAsync = ((LocalizedDatabase<StringTable, StringTableEntry>)(object)LocalizationSettings.StringDatabase).GetTableAsync(((TableReference)("Mechanic")), selectedLocaleAsync.Result);
			if (!tableAsync.IsDone)
			{
				return;
			}
			if ((int)tableAsync.Status != 1 || tableAsync.Result == null)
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
		Object.Destroy(this.gameObject);
	}
}
