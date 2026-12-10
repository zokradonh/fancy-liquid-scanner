using System;
using UnityEngine;
using Object = UnityEngine.Object;
using UnityEngine.Localization.Settings;

namespace FancyLiquidScanner;

public sealed class ModEntry : IMod
{
	internal static bool Enabled;

	private static ScannerPanel chemPanel;

	private static ScannerPanel waterPanel;

	private static ChemScannerUIManager chemOwner;

	private static WaterScannerUIManager waterOwner;

	private static bool faulted;

	internal static bool PatchesReady;

	private GameObject bootstrap;

	public void Init(ModManifest manifest)
	{
		MigrateSettings();
		bootstrap = new GameObject("FancyLiquidScanner.Startup");
		Object.DontDestroyOnLoad(bootstrap);
		bootstrap.AddComponent<ScannerStartup>();
		Debug.Log((object)"[FancyLiquidScanner] Initialized (based on Better Liquid Scanner 1.2.2 by rikuvunua)");
	}

	/// <summary>The mod was "Better Liquid Scanner (Drops)" with ID local.better_liquid_scanner_drops: take its
	/// settings file over once, as long as the new one does not exist. Runs before any setting is defined.</summary>
	private static void MigrateSettings()
	{
		try
		{
			string oldFile = System.IO.Path.Combine(ModConfig.RootFolder, "local.better_liquid_scanner_drops.json");
			string newFile = System.IO.Path.Combine(ModConfig.RootFolder, L10n.ModId + ".json");
			if (System.IO.File.Exists(oldFile) && !System.IO.File.Exists(newFile))
			{
				System.IO.File.Copy(oldFile, newFile);
				Debug.Log("[FancyLiquidScanner] Settings taken over from Better Liquid Scanner (Drops).");
			}
			// Pins were string settings until 1.4; they now live in their own file.
			PinStore.MigrateFrom(newFile);
		}
		catch (Exception exception)
		{
			Debug.LogWarning("[FancyLiquidScanner] Could not take over the old settings: " + exception.Message);
		}
	}

	public void OnEnable()
	{
		Enabled = true;
		faulted = false;
	}

	public void OnDisable()
	{
		Enabled = false;
		LocalizationSettings.SelectedLocaleChanged -= L10n.OnLabelLocaleChanged;
		if (bootstrap != null)
		{
			Object.Destroy(bootstrap);
		}
		Restore();
	}

	internal static void Refresh(ChemScannerUIManager owner)
	{
		if (!Enabled || faulted || owner == null || owner.panel == null || !owner.panel.activeInHierarchy)
		{
			return;
		}
		try
		{
			if (chemOwner != owner || chemPanel == null || !chemPanel.IsAlive)
			{
				chemPanel?.Dispose();
				chemOwner = owner;
				chemPanel = new ScannerPanel(owner);
			}
			chemPanel.Render(CompositionSnapshot.Capture(owner.currentScannedItem));
		}
		catch (Exception exception)
		{
			Fail(exception);
		}
	}

	internal static void Refresh(WaterScannerUIManager owner)
	{
		if (!Enabled || faulted || owner == null || owner.panel == null || !owner.panel.activeInHierarchy)
		{
			return;
		}
		try
		{
			if (waterOwner != owner || waterPanel == null || !waterPanel.IsAlive)
			{
				waterPanel?.Dispose();
				waterOwner = owner;
				waterPanel = new ScannerPanel(owner);
			}
			waterPanel.Render(CompositionSnapshot.Capture(owner.currentWaterContainer));
		}
		catch (Exception exception)
		{
			Fail(exception);
		}
	}

	internal static void Restore()
	{
		chemPanel?.Dispose();
		chemPanel = null;
		chemOwner = null;
		waterPanel?.Dispose();
		waterPanel = null;
		waterOwner = null;
	}

	private static void Fail(Exception exception)
	{
		faulted = true;
		Restore();
		Debug.LogError((object)("[FancyLiquidScanner] Restored original scanner after UI error: " + exception));
	}
}
