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
		bootstrap = new GameObject("FancyLiquidScanner.Startup");
		Object.DontDestroyOnLoad(bootstrap);
		bootstrap.AddComponent<ScannerStartup>();
		Debug.Log((object)"[FancyLiquidScanner] Initialized (based on Better Liquid Scanner 1.2.2 by rikuvunua)");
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
