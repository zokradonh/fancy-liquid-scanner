using System;
using UnityEngine;
using Object = UnityEngine.Object;
using UnityEngine.Localization.Settings;

namespace BetterLiquidScanner;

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
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected O, but got Unknown
		bootstrap = new GameObject("BetterLiquidScanner.Startup");
		Object.DontDestroyOnLoad((Object)(object)bootstrap);
		bootstrap.AddComponent<ScannerStartup>();
		Debug.Log((object)"[BetterLiquidScannerDrops] Initialized (based on Better Liquid Scanner 1.2.2)");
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
		if ((Object)(object)bootstrap != (Object)null)
		{
			Object.Destroy((Object)(object)bootstrap);
		}
		Restore();
	}

	internal static void Refresh(ChemScannerUIManager owner)
	{
		if (!Enabled || faulted || (Object)(object)owner == (Object)null || (Object)(object)owner.panel == (Object)null || !owner.panel.activeInHierarchy)
		{
			return;
		}
		try
		{
			if ((Object)(object)chemOwner != (Object)(object)owner || chemPanel == null || !chemPanel.IsAlive)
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
		if (!Enabled || faulted || (Object)(object)owner == (Object)null || (Object)(object)owner.panel == (Object)null || !owner.panel.activeInHierarchy)
		{
			return;
		}
		try
		{
			if ((Object)(object)waterOwner != (Object)(object)owner || waterPanel == null || !waterPanel.IsAlive)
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

	internal static void UpdatePinPersistence(bool enabled)
	{
		chemPanel?.UpdatePinPersistence(enabled);
		waterPanel?.UpdatePinPersistence(enabled);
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
		Debug.LogError((object)("[BetterLiquidScanner] Restored original scanner after UI error: " + exception));
	}
}
