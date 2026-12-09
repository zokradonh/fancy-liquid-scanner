using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using Object = UnityEngine.Object;
using UnityEngine.Events;
using UnityEngine.UI;

namespace BetterLiquidScanner;

internal sealed class ScannerPanel : IDisposable
{
	private sealed class RowView
	{
		internal string Identifier;

		internal ScannerPinGraphic Pin;

		internal ScannerDropGraphic Drop;

		internal CustomUITooltipTrigger DropTooltip;

		internal CustomUITooltipTrigger PinTooltip;

		internal CustomUITooltipTrigger VolumeTooltip;

		internal CustomUITooltipTrigger PercentTooltip;

		internal readonly RectTransform Root;

		internal readonly TextMeshProUGUI Name;

		internal readonly TextMeshProUGUI Volume;

		internal readonly TextMeshProUGUI Percent;

		internal readonly Image Fill;

		internal readonly CustomUITooltipTrigger Tooltip;

		internal RowView(RectTransform root, TextMeshProUGUI name, TextMeshProUGUI volume, TextMeshProUGUI percent, Image fill, CustomUITooltipTrigger tooltip)
		{
			Root = root;
			Name = name;
			Volume = volume;
			Percent = percent;
			Fill = fill;
			Tooltip = tooltip;
		}
	}

	private sealed class RectState
	{
		internal readonly RectTransform Rect;

		private readonly Vector2 min;

		private readonly Vector2 max;

		private readonly Vector2 pivot;

		private readonly Vector2 size;

		private readonly Vector2 position;

		internal RectState(RectTransform rect)
		{
			Rect = rect;
			min = rect.anchorMin;
			max = rect.anchorMax;
			pivot = rect.pivot;
			size = rect.sizeDelta;
			position = rect.anchoredPosition;
		}

		internal void Restore()
		{
			if (!(Rect == null))
			{
				Rect.anchorMin = min;
				Rect.anchorMax = max;
				Rect.pivot = pivot;
				Rect.sizeDelta = size;
				Rect.anchoredPosition = position;
			}
		}
	}

	private sealed class TextState
	{
		private readonly TextMeshProUGUI text;

		private readonly float fontSize;

		private readonly bool autoSizing;

		private readonly TextAlignmentOptions alignment;

		internal TextState(TextMeshProUGUI target)
		{
			text = target;
			fontSize = target.fontSize;
			autoSizing = target.enableAutoSizing;
			alignment = target.alignment;
		}

		internal void Restore()
		{
			if (!(text == null))
			{
				text.fontSize = fontSize;
				text.enableAutoSizing = autoSizing;
				text.alignment = alignment;
			}
		}
	}

	private const float ViewHeight = 180f;

	private const float ContentWidth = 320f;

	private const float ScrollbarSpace = 14f;

	private const float MaxBarLeft = 174f;

	private const float PinWidth = 18f;

	private const float LabelBarGap = 4f;

	private const float BarPercentGap = 4f;

	private const float DeviceWidthScale = 0.94f;

	private const float ChemScreenWidth = 348f;

	private const float WaterScreenWidth = 336f;

	private const float LineWidth = 2f;

	private const float TableOffsetY = 6f;

	private const float TitleFontSize = 18f;

	private const float VolumeFontSize = 11f;

	private static readonly Color ScreenColor;

	private static readonly Color TrackColor;

	internal static readonly Color WaterColor;

	internal static readonly Color IngredientColor;

	internal static readonly Color OtherColor;

	internal static readonly Color PollutantColor;

	private const float DropWidth = 12f;

	private static readonly Color DropColor = new Color32(96, 176, 236, byte.MaxValue);

	private static readonly ComponentKind[] LegendKinds;

	private readonly ChemScannerUIManager chem;

	private readonly WaterScannerUIManager water;

	private readonly RectTransform vanillaPanel;

	private readonly TextMeshProUGUI template;

	private readonly bool originalTextEnabled;

	private readonly List<RectState> originalRects = new List<RectState>();

	private readonly List<TextState> originalTextStyles = new List<TextState>();

	private readonly List<GameObject> ownedRoots = new List<GameObject>();

	private readonly List<RowView> rows = new List<RowView>();

	private readonly List<TextMeshProUGUI> ownedTexts = new List<TextMeshProUGUI>();

	private RectTransform content;

	private RectTransform screen;

	private RectTransform screenExtension;

	private RectTransform screenLining;

	private RectTransform viewport;

	private RectTransform order;

	private RectTransform waterHeaderRoot;

	private RectTransform waterArt;

	private RectTransform chemicalArt;

	private Image originalWaterImage;

	private bool originalWaterImageEnabled;

	private Image originalChemicalImage;

	private bool originalChemicalImageEnabled;

	private Sprite slicedWaterSprite;

	private Sprite slicedChemicalSprite;

	private readonly RectTransform[] legendMarks = (RectTransform[])(object)new RectTransform[4];

	private float viewHeight = 180f;

	private float viewWidth = 320f;

	private float barLeft = 174f;

	private float trackWidth = 88f;

	private string layoutKey;

	private GameObject compositionRoot;

	private ScrollRect scroll;

	private TextMeshProUGUI heading;

	private TextMeshProUGUI orderLabel;

	private TextMeshProUGUI emptyLabel;

	private TextMeshProUGUI waterHeading;

	private TextMeshProUGUI waterVolume;

	private TextMeshProUGUI[] legend;

	private CustomUITooltipTrigger scrollHint;

	private CompositionSnapshot latest;

	private WaterQualityText waterQualityText;

	private GameItem previousItem;

	private readonly List<string> pins = new List<string>();

	private readonly Dictionary<string, ComponentRow> remembered = new Dictionary<string, ComponentRow>();

	private readonly List<string> displayOrder = new List<string>();

	private RectTransform pinnedRoot;

	private RectTransform pinnedViewport;

	private RectTransform pinDivider;

	private ScrollRect pinnedScroll;

	private ScannerHover hover;

	private int pinnedCount;

	private bool forceOrder;

	private static readonly ModConfig settingsConfig;

	private static readonly ConfigEntry<bool> barsSetting;

	private static readonly ConfigEntry<int> fontSetting;

	private static readonly ConfigEntry<bool> persistPinsSetting;

	private static readonly ConfigEntry<string> chemicalPinsSetting;

	private static readonly ConfigEntry<string> waterPinsSetting;

	private Toggle persistPinsToggle;

	private bool pinsLoaded;

	private static readonly ConfigEntry<bool> fixedHeightSetting;

	private static readonly ConfigEntry<int> shellHeightSetting;

	private TextMeshProUGUI heightModeLabel;

	private Toggle heightModeToggle;

	private CanvasGroup heightControlsGroup;

	private TMP_InputField heightInput;

	private Button heightMinus;

	private Button heightPlus;

	private static readonly ConfigEntry<int> spacingSetting;

	private TextMeshProUGUI spacingLabel;

	private TextMeshProUGUI spacingValue;

	private Button spacingMinus;

	private Button spacingPlus;

	private TextMeshProUGUI fontLabel;

	private TextMeshProUGUI fontValue;

	private Button fontMinus;

	private Button fontPlus;

	private static readonly ConfigEntry<bool> legendSetting;

	private static readonly ConfigEntry<bool> spectrumSetting;

	private static readonly ConfigEntry<bool> slimCasingSetting;

	private const float SlimLining = 8f;

	private const float SlimInset = 16f;

	private const float SlimTopBar = 44f;

	private RectTransform slimCasing;

	private RectTransform closeRect;

	private RectTransform gearRect;

	private RectState closeClassic;

	private RectState gearClassic;

	private Vector2 settingsClassicPosition;

	private bool SlimCasing => slimCasingSetting.Value;

	private SpectrumView spectrum;

	private readonly List<TextMeshProUGUI> groupHeaders = new List<TextMeshProUGUI>();

	/// <summary>Height of the spectrum block above the rows (0 when hidden).</summary>
	private float spectrumHeight;

	/// <summary>Total height of the row list including pin gap and group headers.</summary>
	private float listHeight;

	private int groupCount;

	private Toggle legendToggle;

	private TextMeshProUGUI legendLabel;

	private CanvasGroup legendSettingGroup;

	private Toggle barsToggle;

	private TextMeshProUGUI barsLabel;

	private RectTransform settingsPanel;

	private TextMeshProUGUI settingsTitle;

	private bool descending = true;

	private bool disposed;

	private float RowHeight => (ShowSpectrum ? 22f : 30f) * (float)FontSize / 13f * (float)RowSpacing / 100f;

	private float HeaderHeight => Mathf.Round(14f * (float)FontSize / 13f);

	private bool ShowSpectrum => spectrumSetting.Value;

	/// <summary>Height of the "Composition" heading row with the sort button; the spectrum view drops it.</summary>
	private float HeadingHeight => ShowSpectrum ? 0f : 24f;

	/// <summary>Space saved by dropping the heading; the shell shrinks by this, the row area keeps its size.</summary>
	private float HeadingSaved => 24f - HeadingHeight;

	/// <summary>Per-row bars only in the classic view; the spectrum replaces them.</summary>
	private bool RowBars => ShowBars && !ShowSpectrum;

	internal static Color KindColor(ComponentKind kind)
	{
		return kind switch
		{
			ComponentKind.Liquid => WaterColor,
			ComponentKind.Ingredient => IngredientColor,
			ComponentKind.Pollutant => PollutantColor,
			_ => OtherColor,
		};
	}

	private static int KindRank(ComponentKind kind)
	{
		return kind switch
		{
			ComponentKind.Liquid => 0,
			ComponentKind.Pollutant => 1,
			ComponentKind.Ingredient => 2,
			_ => 3,
		};
	}

	private void TogglePin(string id)
	{
		if (string.IsNullOrEmpty(id))
		{
			return;
		}
		if (!pins.Remove(id))
		{
			pins.Add(id);
		}
		SavePins();
		forceOrder = true;
		layoutKey = null;
		if (latest != null)
		{
			Render(latest);
		}
		scroll.verticalNormalizedPosition = 1f;
	}

	private static double? ReadTemperature(GameItem item)
	{
		try
		{
			TagState tag = item?.GetTagReadonly("CONTAINER_TEMP_TAG");
			if (tag != null && tag.IsEnabled())
			{
				return tag.GetDouble();
			}
		}
		catch
		{
		}
		return null;
	}

	private float PercentWidth => 54f * (float)FontSize / 13f;

	private ConfigEntry<string> SavedPins
	{
		get
		{
			if (!(chem != null))
			{
				return waterPinsSetting;
			}
			return chemicalPinsSetting;
		}
	}

	private int FontSize => fontSetting.Value;

	private int ShellHeight => Mathf.Clamp(shellHeightSetting.Value, 620, 1000);

	private int RowSpacing => Mathf.Clamp(spacingSetting.Value, 70, 150);

	private bool ShowLegend
	{
		get
		{
			if (RowBars)
			{
				return legendSetting.Value;
			}
			return false;
		}
	}

	private bool ShowBars => barsSetting.Value;

	internal bool IsAlive
	{
		get
		{
			if (!disposed && vanillaPanel != null)
			{
				return compositionRoot != null;
			}
			return false;
		}
	}

	private Color BodyTextColor
	{
		get
		{
			return template.color;
		}
	}

	private Color AccentTextColor
	{
		get
		{
			if (!(water != null))
			{
				return chem.productNameTMP.color;
			}
			return water.testedTMP.color;
		}
	}

	private Color ThemeColor
	{
		get
		{
			if (!(water != null))
			{
				return OtherColor;
			}
			return water.testedTMP.color;
		}
	}

	private bool HasBottomAction
	{
		get
		{
			if (!(chem != null))
			{
				if (!(water.matchButton != null) || !water.matchButton.gameObject.activeSelf)
				{
					if (water.confrontButton != null)
					{
						return water.confrontButton.gameObject.activeSelf;
					}
					return false;
				}
				return true;
			}
			if (!(chem.matchButton != null) || !chem.matchButton.gameObject.activeSelf)
			{
				if (chem.confrontButton != null)
				{
					return chem.confrontButton.gameObject.activeSelf;
				}
				return false;
			}
			return true;
		}
	}

	private void SavePins()
	{
		if (persistPinsSetting.Value)
		{
			SavedPins.Set(string.Join("|", pins.ConvertAll<string>(Uri.EscapeDataString)));
		}
	}

	internal ScannerPanel(ChemScannerUIManager owner)
	{
		chem = owner;
		vanillaPanel = owner.panel.GetComponent<RectTransform>();
		template = owner.contaminantTMP;
		if (vanillaPanel == null || template == null)
		{
			throw new InvalidOperationException("Missing chemical scanner UI references.");
		}
		originalTextEnabled = template.enabled;
		try
		{
			Build();
		}
		catch
		{
			Dispose();
			throw;
		}
	}

	internal ScannerPanel(WaterScannerUIManager owner)
	{
		water = owner;
		vanillaPanel = owner.panel.GetComponent<RectTransform>();
		template = owner.contaminantTMP;
		if (vanillaPanel == null || template == null)
		{
			throw new InvalidOperationException("Missing water scanner UI references.");
		}
		originalTextEnabled = template.enabled;
		try
		{
			Build();
		}
		catch
		{
			Dispose();
			throw;
		}
	}

	private void Build()
	{
		Remember(vanillaPanel);
		vanillaPanel.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, 490.68f);
		vanillaPanel.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 714f);
		if (water != null)
		{
			BuildWaterArt();
		}
		else
		{
			BuildChemicalArt();
		}
		screen = Own("Screen", vanillaPanel);
		Center(screen, 0f, 1f, 348f, 450f);
		screen.SetSiblingIndex(0);
		if (waterArt != null)
		{
			waterArt.SetSiblingIndex(0);
		}
		if (chemicalArt != null)
		{
			chemicalArt.SetSiblingIndex(0);
		}
		screenLining = Own("ScreenLining", vanillaPanel);
		screenLining.SetSiblingIndex(1);
		PixelPanelGraphic pixelPanelGraphic = screenLining.gameObject.AddComponent<PixelPanelGraphic>();
		pixelPanelGraphic.RoundedRadius = 56f;
		pixelPanelGraphic.color = (pixelPanelGraphic.BorderColor = ((Color32)(new Color32((byte)82, (byte)87, (byte)90, byte.MaxValue))));
		pixelPanelGraphic.raycastTarget = false;
		screenExtension = Own("ScreenBackgroundExtension", vanillaPanel);
		screenExtension.SetSiblingIndex(2);
		PixelPanelGraphic pixelPanelGraphic2 = screenExtension.gameObject.AddComponent<PixelPanelGraphic>();
		pixelPanelGraphic2.color = ScreenColor;
		pixelPanelGraphic2.BorderColor = ScreenColor;
		pixelPanelGraphic2.RoundedRadius = 44f;
		pixelPanelGraphic2.raycastTarget = false;
		screenExtension.gameObject.SetActive(false);
		slimCasing = Own("SlimCasing", vanillaPanel);
		slimCasing.SetSiblingIndex(1);
		if (water != null)
		{
			PixelPanelGraphic waterCasing = slimCasing.gameObject.AddComponent<PixelPanelGraphic>();
			waterCasing.RoundedRadius = 54f;
			waterCasing.color = new Color32(103, 167, 165, byte.MaxValue);
			waterCasing.BorderColor = new Color32(57, 119, 117, byte.MaxValue);
			waterCasing.raycastTarget = true;
		}
		else
		{
			SettingsCasingGraphic chemCasing = slimCasing.gameObject.AddComponent<SettingsCasingGraphic>();
			chemCasing.Source = originalChemicalImage.sprite;
			chemCasing.color = Color.white;
			chemCasing.raycastTarget = true;
		}
		slimCasing.gameObject.SetActive(false);
		PixelPanelGraphic pixelPanelGraphic3 = screen.gameObject.AddComponent<PixelPanelGraphic>();
		pixelPanelGraphic3.RoundedRadius = 32f;
		pixelPanelGraphic3.color = ScreenColor;
		Color color = (pixelPanelGraphic3.BorderColor = ThemeColor);
		pixelPanelGraphic3.raycastTarget = false;
		Line(screen, "TitleDivider", 0f, 156f, 344f, 2f, color);
		Line(screen, "TestDivider", 0f, 84f, 344f, 2f, color);
		if (chem != null)
		{
			Line(screen, "EffectDivider", 0f, -155f, 344f, 2f, color);
		}
		TextMeshProUGUI val = ((chem != null) ? chem.testedTMP : water.testedTMP);
		TextMeshProUGUI val2 = ((chem != null) ? chem.labelTMP : water.labelTMP);
		MoveText(val, -79f, 131f, 154f, 60f, 12f);
		MoveText(val2, 79f, 131f, 154f, 60f, 12f);
		waterQualityText = new WaterQualityText(val, val2);
		if (chem != null)
		{
			MoveText(chem.productNameTMP, 0f, 205f, 312f, 32f, 18f);
			MoveText(chem.totalVolumeTMP, 0f, 180f, 300f, 18f, 11f);
			MoveEffectGroup("chemPropertyGroup", -19.59265f, -197f);
			MoveEffectGroup("ChemPropertyTMP", -3.09265f, -197f);
		}
		else
		{
			waterHeaderRoot = Own("WaterHeading", vanillaPanel);
			Center(waterHeaderRoot, 0f, 187f, 312f, 60f);
			waterHeading = Text(waterHeaderRoot, "ItemName", 18f, AccentTextColor, TextAlignmentOptions.Center);
			Center(waterHeading.rectTransform, 0f, 12f, 312f, 32f);
			waterVolume = Text(waterHeaderRoot, "TotalVolume", 11f, BodyTextColor, TextAlignmentOptions.Center);
			Center(waterVolume.rectTransform, 0f, -13f, 300f, 18f);
		}
		RectTransform val3 = Own("Composition", vanillaPanel);
		compositionRoot = val3.gameObject;
		Center(val3, 0f, -24f, 320f, 222f);
		heading = Text(val3, "Heading", 12f, AccentTextColor, TextAlignmentOptions.MidlineLeft);
		TopLeft(heading.rectTransform, 0f, 0f, 250f, 20f);
		order = Child("Order", val3);
		TopLeft(order, 227f, 0f, 93f, 20f);
		Image targetGraphic = AddImage(order, TrackColor, raycast: true);
		Button obj = order.gameObject.AddComponent<Button>();
		obj.targetGraphic = (Graphic)(object)targetGraphic;
		orderLabel = Text(order, "Label", 10f, AccentTextColor, TextAlignmentOptions.Center);
		Stretch(orderLabel.rectTransform);
		obj.onClick.AddListener((UnityAction)delegate
		{
			descending = !descending;
			forceOrder = true;
			if (latest != null)
			{
				Render(latest);
			}
			if (scroll != null)
			{
				scroll.verticalNormalizedPosition = 1f;
			}
		});
		hover = val3.gameObject.AddComponent<ScannerHover>();
		pinnedViewport = Child("PinnedViewport", val3);
		TopLeft(pinnedViewport, 0f, -24f, 320f, 180f);
		AddImage(pinnedViewport, Color.clear, raycast: true);
		pinnedViewport.gameObject.AddComponent<RectMask2D>();
		pinnedRoot = Child("Pinned", pinnedViewport);
		TopLeft(pinnedRoot, 0f, 0f, 320f, 180f);
		pinnedScroll = pinnedViewport.gameObject.AddComponent<ScrollRect>();
		pinnedScroll.viewport = pinnedViewport;
		pinnedScroll.content = pinnedRoot;
		pinnedScroll.horizontal = false;
		pinnedScroll.vertical = true;
		pinnedScroll.inertia = false;
		pinnedScroll.movementType = ScrollRect.MovementType.Clamped;
		pinDivider = Child("PinDivider", val3);
		AddImage(pinDivider, Color.Lerp(ScreenColor, ThemeColor, 0.3f), raycast: false);
		viewport = Child("Viewport", val3);
		TopLeft(viewport, 0f, -24f, viewWidth, 180f);
		AddImage(viewport, Color.clear, raycast: true);
		viewport.gameObject.AddComponent<RectMask2D>();
		content = Child("Rows", viewport);
		content.anchorMin = new Vector2(0f, 1f);
		content.anchorMax = new Vector2(1f, 1f);
		content.pivot = new Vector2(0.5f, 1f);
		content.anchoredPosition = Vector2.zero;
		content.sizeDelta = new Vector2(0f, 180f);
		scroll = viewport.gameObject.AddComponent<ScrollRect>();
		scroll.viewport = viewport;
		scroll.content = content;
		scroll.horizontal = false;
		scroll.vertical = true;
		scroll.inertia = false;
		scroll.movementType = ScrollRect.MovementType.Clamped;
		scroll.scrollSensitivity = RowHeight;
		if (pinnedScroll != null)
		{
			pinnedScroll.scrollSensitivity = RowHeight;
		}
		scroll.verticalScrollbar = CreateScrollbar(val3);
		scroll.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHide;
		emptyLabel = Text(viewport, "Empty", 13f, BodyTextColor, TextAlignmentOptions.Center);
		Stretch(emptyLabel.rectTransform);
		legend = (TextMeshProUGUI[])(object)new TextMeshProUGUI[4];
		Color[] array = (Color[])(object)new Color[4] { WaterColor, IngredientColor, OtherColor, PollutantColor };
		for (int num = 0; num < legend.Length; num++)
		{
			RectTransform val4 = Child("LegendMark" + num, val3);
			legendMarks[num] = val4;
			AddImage(val4, array[num], raycast: false);
			legend[num] = Text(val3, "Legend" + num, 9f, BodyTextColor, TextAlignmentOptions.MidlineLeft);
		}
		spectrum = new SpectrumView(val3, Text, TogglePin);
		BuildSettings();
		template.enabled = false;
	}

	internal void Render(CompositionSnapshot snapshot)
	{
		if (!IsAlive || snapshot == null)
		{
			return;
		}
		latest = snapshot;
		if (ShowSpectrum)
		{
			// No sort button in the spectrum view: grouped by category, largest first.
			descending = true;
		}
		if (!pinsLoaded)
		{
			pinsLoaded = true;
			if (persistPinsSetting.Value)
			{
				string[] array = SavedPins.Value.Split('|');
				foreach (string text in array)
				{
					if (!string.IsNullOrEmpty(text))
					{
						string item = Uri.UnescapeDataString(text);
						if (!pins.Contains(item))
						{
							pins.Add(item);
						}
					}
				}
			}
		}
		persistPinsToggle.SetIsOnWithoutNotify(persistPinsSetting.Value);
		GameItem val = ((chem != null) ? chem.currentScannedItem : ((water != null) ? water.currentWaterContainer : null));
		if (previousItem != val)
		{
			remembered.Clear();
			displayOrder.Clear();
			forceOrder = true;
		}
		foreach (ComponentRow row in snapshot.Rows)
		{
			remembered[row.Identifier] = row;
		}
		List<ComponentRow> list = new List<ComponentRow>(snapshot.Rows);
		tank = TankForecast.For(val);
		currentRows = snapshot.Rows;
		if (tank != null && tank.FishCount > 0 && !list.Exists((ComponentRow r) => r.Identifier == "water"))
		{
			// Tank mode: always show the water row so the needed amount is visible even when it is empty.
			List<Liquid> all = Liquid.Liquids;
			int waterIndex = (all != null) ? all.FindIndex((Liquid l) => l != null && l.identifier == "water") : -1;
			if (waterIndex >= 0)
			{
				list.Add(new ComponentRow("water", L10n.LiquidName(all[waterIndex]), 0, waterIndex, snapshot.TotalUl));
			}
		}
		foreach (string id in pins)
		{
			if (list.Exists((ComponentRow r) => r.Identifier == id))
			{
				continue;
			}
			if (remembered.TryGetValue(id, out var value))
			{
				list.Add(new ComponentRow(id, value.Name, 0, value.RegistryIndex, snapshot.TotalUl));
			}
			else
			{
				if (!persistPinsSetting.Value)
				{
					continue;
				}
				string name = id;
				int registryIndex = int.MaxValue;
				List<Liquid> liquids = Liquid.Liquids;
				if (liquids != null)
				{
					for (int num = 0; num < liquids.Count; num++)
					{
						if (liquids[num] != null && liquids[num].identifier == id)
						{
							name = L10n.LiquidName(liquids[num]);
							registryIndex = num;
							break;
						}
					}
				}
				list.Add(new ComponentRow(id, name, 0, registryIndex, snapshot.TotalUl));
			}
		}
		list.Sort(delegate(ComponentRow a, ComponentRow b)
		{
			int num8 = pins.IndexOf(a.Identifier);
			int num9 = pins.IndexOf(b.Identifier);
			if (num8 >= 0 || num9 >= 0)
			{
				if (num8 >= 0)
				{
					if (num9 >= 0)
					{
						return num8.CompareTo(num9);
					}
					return -1;
				}
				return 1;
			}
			if (ShowSpectrum)
			{
				int kindOrder = KindRank(a.Kind).CompareTo(KindRank(b.Kind));
				if (kindOrder != 0)
				{
					return kindOrder;
				}
			}
			if (hover.IsHovered && !forceOrder)
			{
				int num10 = displayOrder.IndexOf(a.Identifier);
				int num11 = displayOrder.IndexOf(b.Identifier);
				if (num10 >= 0 || num11 >= 0)
				{
					if (num10 >= 0)
					{
						if (num11 >= 0)
						{
							return num10.CompareTo(num11);
						}
						return -1;
					}
					return 1;
				}
			}
			int num12 = b.AmountUl.CompareTo(a.AmountUl);
			return (!descending || num12 == 0) ? a.RegistryIndex.CompareTo(b.RegistryIndex) : num12;
		});
		pinnedCount = list.FindAll((ComponentRow r) => pins.Contains(r.Identifier)).Count;
		displayOrder.Clear();
		foreach (ComponentRow item2 in list)
		{
			displayOrder.Add(item2.Identifier);
		}
		forceOrder = false;
		template.enabled = false;
		SyncFonts();
		settingsTitle.text = L10n.T("settings_title");
		barsLabel.text = L10n.T("show_bars");
		legendLabel.text = L10n.T("show_legend");
		legendToggle.SetIsOnWithoutNotify(legendSetting.Value);
		legendToggle.interactable = ShowBars;
		legendSettingGroup.alpha = (ShowBars ? 1f : 0.45f);
		heightModeLabel.text = (fixedHeightSetting.Value ? L10n.T("mode_fixed") : L10n.T("mode_auto"));
		heightControlsGroup.alpha = (fixedHeightSetting.Value ? 1f : 0.4f);
		heightControlsGroup.interactable = fixedHeightSetting.Value;
		heightControlsGroup.blocksRaycasts = fixedHeightSetting.Value;
		heightModeToggle.SetIsOnWithoutNotify(fixedHeightSetting.Value);
		if (!heightInput.isFocused)
		{
			heightInput.SetTextWithoutNotify(ShellHeight.ToString());
		}
		heightInput.interactable = fixedHeightSetting.Value;
		heightMinus.interactable = fixedHeightSetting.Value && ShellHeight > 620;
		heightPlus.interactable = fixedHeightSetting.Value && ShellHeight < 1000;
		fontLabel.text = L10n.T("font_size");
		fontValue.text = FontSize.ToString();
		spacingLabel.text = L10n.T("row_spacing");
		spacingValue.text = RowSpacing + "%";
		spacingMinus.interactable = RowSpacing > 70;
		spacingPlus.interactable = RowSpacing < 150;
		fontMinus.interactable = FontSize > 10;
		fontPlus.interactable = FontSize < 18;
		emptyLabel.fontSize = FontSize;
		scroll.scrollSensitivity = RowHeight;
		if (pinnedScroll != null)
		{
			pinnedScroll.scrollSensitivity = RowHeight;
		}
		barsToggle.SetIsOnWithoutNotify(ShowBars);
		heading.text = L10n.T("composition_title");
		heading.gameObject.SetActive(!ShowSpectrum);
		order.gameObject.SetActive(!ShowSpectrum);
		orderLabel.text = L10n.T(descending ? "order_desc" : "order_original");
		emptyLabel.text = L10n.T("empty");
		emptyLabel.gameObject.SetActive(list.Count == 0);
		((TMP_Text)legend[0]).text = L10n.T("legend_water");
		((TMP_Text)legend[1]).text = L10n.T("legend_ingredient");
		((TMP_Text)legend[2]).text = L10n.T("legend_other");
		((TMP_Text)legend[3]).text = L10n.T("legend_pollutant");
		int num2 = 0;
		foreach (ComponentRow item3 in list)
		{
			num2 |= 1 << (int)item3.Kind;
		}
		float num3 = 0f;
		foreach (ComponentRow item4 in list)
		{
			float num4 = Mathf.Ceil(emptyLabel.GetPreferredValues(item4.Name).x) + 1f;
			float num5 = Mathf.Ceil(emptyLabel.GetPreferredValues(L10n.T("inline_volume", item4.VolumeText) + RowSuffix(item4)).x) + 2f;
			num3 = Mathf.Max(num3, num4 + num5);
		}
		barLeft = Mathf.Min(174f + (float)(FontSize - 13) * 5f, num3 + 4f + 18f);
		if (ShowSpectrum)
		{
			spectrum.SetVisible(true);
			spectrum.SetTop(HeadingHeight);
			spectrum.Render(snapshot, ReadTemperature(val), pins);
			spectrumHeight = spectrum.Height;
		}
		else
		{
			spectrum.SetVisible(false);
			spectrumHeight = 0f;
		}
		float[] rowY = new float[list.Count];
		List<(ComponentKind Kind, float Y)> headers = new List<(ComponentKind, float)>();
		float listY = 0f;
		ComponentKind? lastKind = null;
		for (int r = 0; r < list.Count; r++)
		{
			bool pinnedRow = r < pinnedCount;
			if (!pinnedRow && r == pinnedCount && pinnedCount > 0)
			{
				listY += 6f;
			}
			if (ShowSpectrum && !pinnedRow && list[r].Kind != lastKind)
			{
				headers.Add((list[r].Kind, listY));
				listY += HeaderHeight;
				lastKind = list[r].Kind;
			}
			rowY[r] = listY;
			listY += RowHeight;
		}
		listHeight = listY;
		groupCount = headers.Count;
		Layout(list.Count, num2);
		while (groupHeaders.Count < headers.Count)
		{
			groupHeaders.Add(Text(content, "GroupHeader" + groupHeaders.Count, 10f, BodyTextColor, TextAlignmentOptions.MidlineLeft));
		}
		for (int h = 0; h < groupHeaders.Count; h++)
		{
			TextMeshProUGUI header = groupHeaders[h];
			header.gameObject.SetActive(h < headers.Count);
			if (h < headers.Count)
			{
				header.text = SpectrumView.ZoneName(headers[h].Kind);
				header.fontSize = Mathf.Max(9, FontSize - 3);
				header.color = KindColor(headers[h].Kind);
				TopLeft(header.rectTransform, 18f, 0f - headers[h].Y, viewWidth - 18f, HeaderHeight);
			}
		}
		PositionEffects();
		PositionAction((chem != null) ? chem.matchButton : water.matchButton);
		PositionAction((chem != null) ? chem.confrontButton : water.confrontButton);
		scrollHint.tooltipText = ((listHeight > viewHeight) ? L10n.T("scroll_hint") : string.Empty);
		waterQualityText.Refresh(val, chem == null || val == null || !val.IsTag("CHEM_ITEM_TAG"), FontSize);
		if (chem != null)
		{
			chem.totalVolumeTMP.text = L10n.T("total_volume", snapshot.TotalVolumeText);
		}
		if (chem != null && chem.productNameTMP != null)
		{
			chem.productNameTMP.text = L10n.ItemHeading(val);
		}
		if (waterHeading != null)
		{
			waterHeading.text = L10n.ItemHeading(val);
			waterVolume.text = L10n.T("total_volume", snapshot.TotalVolumeText);
		}
		while (rows.Count < list.Count)
		{
			rows.Add(CreateRow(rows.Count));
		}
		long evaporativeUl = 0L;
		foreach (ComponentRow evapRow in snapshot.Rows)
		{
			if (evapRow.Evaporative)
			{
				evaporativeUl += evapRow.AmountUl;
			}
		}
		string evapState = L10n.T((evaporativeUl > 100) ? "evap_blocks" : "evap_ok");
		for (int num6 = 0; num6 < rows.Count; num6++)
		{
			RowView rowView = rows[num6];
			rowView.Root.gameObject.SetActive(num6 < list.Count);
			if (num6 < list.Count)
			{
				ComponentRow componentRow = list[num6];
				bool flag = num6 < pinnedCount;
				rowView.Root.SetParent(content, false);
				TopLeft(rowView.Root, 0f, 0f - rowY[num6], viewWidth, RowHeight);
				rowView.Identifier = componentRow.Identifier;
				rowView.Pin.color = (flag ? ThemeColor : Color.Lerp(ScreenColor, BodyTextColor, 0.55f));
				rowView.Pin.Pinned = flag;
				rowView.Pin.SetVerticesDirty();
				rowView.PinTooltip.tooltipText = L10n.T(flag ? "unpin" : "pin");
				rowView.Fill.transform.parent.gameObject.SetActive(RowBars || ShowSpectrum);
				TextMeshProUGUI name2 = rowView.Name;
				float fontSize = (rowView.Volume.fontSize = FontSize);
				name2.fontSize = fontSize;
				rowView.Percent.fontSize = FontSize + 1;
				TopLeft(rowView.Pin.rectTransform, 0f, 0f, 18f, RowHeight);
				RectTransform track = (RectTransform)rowView.Fill.transform.parent;
				if (ShowSpectrum)
				{
					// Category square instead of a bar: the spectrum already shows the amounts.
					TopLeft(track, viewWidth - PercentWidth - 8f, Mathf.Round((0f - (RowHeight - 6f)) * 0.5f), 6f, 6f);
					((Graphic)track.GetComponent<Image>()).color = KindColor(componentRow.Kind);
				}
				else
				{
					TopLeft(track, barLeft, (0f - (RowHeight - 8f)) * 0.5f, trackWidth, 8f);
					((Graphic)track.GetComponent<Image>()).color = TrackColor;
				}
				TopLeft(rowView.Percent.rectTransform, viewWidth - PercentWidth, 0f, PercentWidth, RowHeight);
				rowView.Name.text = componentRow.Name;
				if (ShowSpectrum)
				{
					// Volume moves to the right (small, dimmed) so the name gets the row; long names shrink before they are cut.
					rowView.Volume.text = componentRow.VolumeText + RowSuffix(componentRow);
					rowView.Volume.fontSize = Mathf.Max(9, FontSize - 2);
					rowView.Volume.color = Color.Lerp(BodyTextColor, ScreenColor, 0.35f);
					rowView.Volume.alignment = TextAlignmentOptions.MidlineRight;
					rowView.Name.enableAutoSizing = true;
					rowView.Name.fontSizeMax = FontSize;
					rowView.Name.fontSizeMin = Mathf.Max(9, FontSize - 4);
				}
				else
				{
					rowView.Volume.text = L10n.T("inline_volume", componentRow.VolumeText) + RowSuffix(componentRow);
					rowView.Volume.color = BodyTextColor;
					rowView.Volume.alignment = TextAlignmentOptions.MidlineLeft;
					rowView.Name.enableAutoSizing = false;
				}
				rowView.Drop.gameObject.SetActive(componentRow.Evaporative);
				if (componentRow.Evaporative)
				{
					rowView.DropTooltip.tooltipText = L10n.T("evap_tooltip", componentRow.Name, L10n.FormatVolume(evaporativeUl), evapState);
				}
				LayoutRowLabel(rowView);
				rowView.Percent.text = componentRow.PercentText;
				rowView.Fill.color = KindColor(componentRow.Kind);
				rowView.Fill.rectTransform.anchorMax = new Vector2(ShowSpectrum ? 1f : Mathf.Clamp01((float)componentRow.Fraction), 1f);
				rowView.Tooltip.tooltipText = L10n.T("component_tooltip", componentRow.Name, componentRow.VolumeText, componentRow.PercentText) + "\n" + L10n.T("amount_exact", componentRow.AmountUl) + (componentRow.Evaporative ? ("\n" + L10n.T("evap_row_hint")) : string.Empty) + TankTooltip(componentRow) + ExtractionTooltip(componentRow);
				rowView.VolumeTooltip.tooltipText = rowView.Tooltip.tooltipText;
				rowView.PercentTooltip.tooltipText = rowView.Tooltip.tooltipText;
			}
		}
		RectTransform obj = content;
		Rect rect = viewport.rect;
		obj.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, Mathf.Max(rect.height, listHeight));
		if (previousItem != val)
		{
			scroll.StopMovement();
			content.anchoredPosition = Vector2.zero;
			scroll.verticalNormalizedPosition = 1f;
			pinnedScroll.StopMovement();
			pinnedRoot.anchoredPosition = Vector2.zero;
			previousItem = val;
		}
	}

	private void BuildSettings()
	{
		Transform obj = vanillaPanel.Find("CloseButton");
		RectTransform val = (obj as RectTransform);
		if (val != null)
		{
			Remember(val);
			val.anchoredPosition += new Vector2(-8f, -6f);
		}
		closeRect = val;
		if (val != null)
		{
			closeClassic = new RectState(val);
		}
		RectTransform val2 = Own("SettingsButton", vanillaPanel);
		gearRect = val2;
		Vector2 val3 = default(Vector2);
		val3 = new Vector2(1f, 1f);
		val2.anchorMax = val3;
		val2.anchorMin = val3;
		val2.pivot = new Vector2(1f, 1f);
		val2.sizeDelta = new Vector2(32f, 32f);
		val2.anchoredPosition = (Vector2)((val != null) ? (val.anchoredPosition + new Vector2(-40f, 0f)) : new Vector2(-78f, -26f));
		Image val4 = AddImage(val2, Color.white, raycast: true);
		val4.sprite = MachineryStyle.ButtonNormal;
		val4.type = Image.Type.Sliced;
		val4.pixelsPerUnitMultiplier = 0.5f;
		Button obj2 = val2.gameObject.AddComponent<Button>();
		obj2.targetGraphic = (Graphic)(object)val4;
		obj2.transition = Selectable.Transition.SpriteSwap;
		SpriteState spriteState = default(SpriteState);
		spriteState.highlightedSprite = MachineryStyle.ButtonHover;
		spriteState.pressedSprite = MachineryStyle.ButtonPressed;
		obj2.spriteState = spriteState;
		RectTransform obj3 = Child("Gear", val2);
		Center(obj3, 0f, 0f, 21f, 21f);
		ScannerGearGraphic scannerGearGraphic = obj3.gameObject.AddComponent<ScannerGearGraphic>();
		scannerGearGraphic.color = ((Color32)(new Color32((byte)100, (byte)52, (byte)59, byte.MaxValue)));
		scannerGearGraphic.raycastTarget = false;
		val2.gameObject.AddComponent<CustomUITooltipTrigger>().tooltipText = L10n.T("settings_title");
		settingsPanel = Own("SettingsPanel", vanillaPanel);
		RectTransform obj4 = settingsPanel;
		RectTransform obj5 = settingsPanel;
		val3 = new Vector2(1f, 1f);
		obj5.anchorMax = val3;
		obj4.anchorMin = val3;
		settingsPanel.pivot = new Vector2(0f, 1f);
		Rect rect;
		float width;
		if (!(chem != null))
		{
			rect = waterArt.rect;
			width = rect.width;
		}
		else
		{
			rect = chemicalArt.rect;
			width = rect.width;
		}
		rect = vanillaPanel.rect;
		float num = (width - rect.width) * 0.5f + 16f;
		settingsPanel.anchoredPosition = new Vector2(num, (chem != null) ? (-110f) : (-220f));
		settingsPanel.sizeDelta = new Vector2(220f, 510f);
		settingsClassicPosition = settingsPanel.anchoredPosition;
		gearClassic = new RectState(val2);
		RectTransform val5 = Child("NativeCasing", settingsPanel);
		Center(val5, 110f, -255f, 252f, 542f);
		val5.anchoredPosition = Vector2.zero;
		if (water != null)
		{
			PixelPanelGraphic pixelPanelGraphic = val5.gameObject.AddComponent<PixelPanelGraphic>();
			pixelPanelGraphic.RoundedRadius = 54f;
			pixelPanelGraphic.color = ((Color32)(new Color32((byte)103, (byte)167, (byte)165, byte.MaxValue)));
			pixelPanelGraphic.BorderColor = ((Color32)(new Color32((byte)57, (byte)119, (byte)117, byte.MaxValue)));
			pixelPanelGraphic.raycastTarget = true;
		}
		else
		{
			SettingsCasingGraphic settingsCasingGraphic = val5.gameObject.AddComponent<SettingsCasingGraphic>();
			settingsCasingGraphic.Source = originalChemicalImage.sprite;
			settingsCasingGraphic.color = Color.white;
			settingsCasingGraphic.raycastTarget = true;
		}
		RectTransform obj6 = Child("SettingsScreen", settingsPanel);
		Stretch(obj6);
		PixelPanelGraphic pixelPanelGraphic2 = obj6.gameObject.AddComponent<PixelPanelGraphic>();
		pixelPanelGraphic2.RoundedRadius = 38f;
		pixelPanelGraphic2.color = ScreenColor;
		pixelPanelGraphic2.BorderColor = ScreenColor;
		pixelPanelGraphic2.raycastTarget = true;
		settingsTitle = Text(settingsPanel, "Title", 16f, ThemeColor, TextAlignmentOptions.MidlineLeft);
		TopLeft(settingsTitle.rectTransform, 18f, -12f, 150f, 30f);
		RectTransform obj7 = Child("Close", settingsPanel);
		TopLeft(obj7, 177f, -12f, 28f, 28f);
		Image val6 = AddImage(obj7, Color.white, raycast: true);
		Image val7 = ((val != null) ? val.GetComponent<Image>() : null);
		Button val8 = ((val != null) ? val.GetComponent<Button>() : null);
		val6.sprite = ((val7 != null) ? val7.sprite : RenderHandler.LoadFromAtlas("Window/elements_outer", "border_top_button_x"));
		val6.preserveAspect = true;
		Button val9 = obj7.gameObject.AddComponent<Button>();
		val9.targetGraphic = (Graphic)(object)val6;
		if (val8 != null)
		{
			val9.transition = val8.transition;
			val9.spriteState = val8.spriteState;
			val9.colors = val8.colors;
		}
		RectTransform rect2 = Child("Divider", settingsPanel);
		TopLeft(rect2, 16f, -50f, 188f, 1f);
		AddImage(rect2, ThemeColor, raycast: false);
		val9.onClick.AddListener((UnityAction)delegate
		{
			settingsPanel.gameObject.SetActive(false);
		});
		obj2.onClick.AddListener((UnityAction)delegate
		{
			settingsPanel.gameObject.SetActive(!settingsPanel.gameObject.activeSelf);
			settingsPanel.SetAsLastSibling();
		});
		RectTransform val10 = Child("ShowBars", settingsPanel);
		TopLeft(val10, 16f, -64f, 188f, 32f);
		AddImage(val10, Color.clear, raycast: true);
		barsToggle = val10.gameObject.AddComponent<Toggle>();
		RectTransform val11 = Child("Box", val10);
		TopLeft(val11, 0f, -6f, 20f, 20f);
		Image val12 = AddImage(val11, Color.white, raycast: false);
		val12.sprite = MachineryStyle.RadioOff;
		val12.type = Image.Type.Simple;
		val12.preserveAspect = true;
		RectTransform rect3 = Child("Check", val11);
		Stretch(rect3);
		Image val13 = AddImage(rect3, Color.white, raycast: false);
		val13.sprite = MachineryStyle.RadioOn;
		val13.preserveAspect = true;
		barsToggle.targetGraphic = (Graphic)(object)val12;
		barsToggle.graphic = (Graphic)(object)val13;
		barsToggle.transition = Selectable.Transition.SpriteSwap;
		Toggle obj8 = barsToggle;
		spriteState = default(SpriteState);
		spriteState.highlightedSprite = MachineryStyle.RadioOffHover;
		spriteState.pressedSprite = MachineryStyle.RadioPressed;
		obj8.spriteState = spriteState;
		barsLabel = Text(val10, "Label", 13f, BodyTextColor, TextAlignmentOptions.MidlineLeft);
		TopLeft(barsLabel.rectTransform, 28f, 0f, 160f, 32f);
		barsToggle.SetIsOnWithoutNotify(ShowBars);
		((UnityEvent<bool>)(object)barsToggle.onValueChanged).AddListener((UnityAction<bool>)delegate(bool value)
		{
			barsSetting.Set(value);
			layoutKey = null;
			if (latest != null)
			{
				Render(latest);
			}
		});
		RectTransform val14 = Child("ShowLegend", settingsPanel);
		TopLeft(val14, 16f, -102f, 188f, 32f);
		AddImage(val14, Color.clear, raycast: true);
		legendToggle = val14.gameObject.AddComponent<Toggle>();
		RectTransform val15 = Child("Box", val14);
		TopLeft(val15, 0f, -6f, 20f, 20f);
		Image val16 = AddImage(val15, Color.white, raycast: false);
		val16.sprite = MachineryStyle.RadioOff;
		val16.type = Image.Type.Simple;
		val16.preserveAspect = true;
		RectTransform rect4 = Child("Check", val15);
		Stretch(rect4);
		Image val17 = AddImage(rect4, Color.white, raycast: false);
		val17.sprite = MachineryStyle.RadioOn;
		val17.preserveAspect = true;
		legendToggle.targetGraphic = (Graphic)(object)val16;
		legendToggle.graphic = (Graphic)(object)val17;
		legendToggle.transition = Selectable.Transition.SpriteSwap;
		Toggle obj9 = legendToggle;
		spriteState = default(SpriteState);
		spriteState.highlightedSprite = MachineryStyle.RadioOffHover;
		spriteState.pressedSprite = MachineryStyle.RadioPressed;
		obj9.spriteState = spriteState;
		legendLabel = Text(val14, "Label", 13f, BodyTextColor, TextAlignmentOptions.MidlineLeft);
		TopLeft(legendLabel.rectTransform, 28f, 0f, 160f, 32f);
		legendToggle.SetIsOnWithoutNotify(legendSetting.Value);
		((UnityEvent<bool>)(object)legendToggle.onValueChanged).AddListener((UnityAction<bool>)delegate(bool value)
		{
			legendSetting.Set(value);
			layoutKey = null;
			if (latest != null)
			{
				Render(latest);
			}
		});
		legendSettingGroup = val14.gameObject.AddComponent<CanvasGroup>();
		fontLabel = Text(settingsPanel, "FontLabel", 13f, BodyTextColor, TextAlignmentOptions.MidlineLeft);
		TopLeft(fontLabel.rectTransform, 16f, -208f, 188f, 28f);
		fontMinus = CreateFontButton("Minus", "−", 16f, -1);
		fontPlus = CreateFontButton("Plus", "+", 108f, 1);
		fontValue = Text(settingsPanel, "FontValue", 16f, ThemeColor, TextAlignmentOptions.Center);
		TopLeft(fontValue.rectTransform, 44f, -244f, 60f, 32f);
		spacingLabel = Text(settingsPanel, "SpacingLabel", 13f, BodyTextColor, TextAlignmentOptions.MidlineLeft);
		TopLeft(spacingLabel.rectTransform, 16f, -286f, 188f, 28f);
		spacingMinus = CreateFontButton("SpacingMinus", "−", 16f, -10, spacing: true);
		spacingPlus = CreateFontButton("SpacingPlus", "+", 108f, 10, spacing: true);
		spacingValue = Text(settingsPanel, "SpacingValue", 16f, ThemeColor, TextAlignmentOptions.Center);
		TopLeft(spacingValue.rectTransform, 44f, -322f, 60f, 32f);
		TextMeshProUGUI obj10 = Text(settingsPanel, "HeightTitle", 13f, BodyTextColor, TextAlignmentOptions.MidlineLeft);
		TopLeft(obj10.rectTransform, 16f, -364f, 188f, 28f);
		obj10.text = L10n.T("shell_height");
		RectTransform val18 = Child("HeightMode", settingsPanel);
		TopLeft(val18, 16f, -398f, 188f, 32f);
		AddImage(val18, Color.clear, raycast: true);
		heightModeToggle = val18.gameObject.AddComponent<Toggle>();
		RectTransform val19 = Child("Box", val18);
		TopLeft(val19, 0f, -6f, 20f, 20f);
		Image val20 = AddImage(val19, Color.white, raycast: false);
		val20.sprite = MachineryStyle.RadioOff;
		val20.preserveAspect = true;
		RectTransform rect5 = Child("Check", val19);
		Stretch(rect5);
		Image val21 = AddImage(rect5, Color.white, raycast: false);
		val21.sprite = MachineryStyle.RadioOn;
		val21.preserveAspect = true;
		heightModeToggle.targetGraphic = (Graphic)(object)val20;
		heightModeToggle.graphic = (Graphic)(object)val21;
		heightModeToggle.transition = Selectable.Transition.SpriteSwap;
		Toggle obj11 = heightModeToggle;
		spriteState = default(SpriteState);
		spriteState.highlightedSprite = MachineryStyle.RadioOffHover;
		spriteState.pressedSprite = MachineryStyle.RadioPressed;
		obj11.spriteState = spriteState;
		heightModeLabel = Text(val18, "Label", 13f, BodyTextColor, TextAlignmentOptions.MidlineLeft);
		TopLeft(heightModeLabel.rectTransform, 28f, 0f, 160f, 32f);
		heightModeToggle.SetIsOnWithoutNotify(fixedHeightSetting.Value);
		((UnityEvent<bool>)(object)heightModeToggle.onValueChanged).AddListener((UnityAction<bool>)delegate(bool value)
		{
			fixedHeightSetting.Set(value);
			RefreshHeight();
		});
		heightMinus = CreateFontButton("HeightMinus", "−", 16f, 0);
		heightPlus = CreateFontButton("HeightPlus", "+", 108f, 0);
		TopLeft((RectTransform)heightMinus.transform, 16f, -448f, 24f, 24f);
		TopLeft((RectTransform)heightPlus.transform, 108f, -448f, 24f, 24f);
		((UnityEventBase)heightMinus.onClick).RemoveAllListeners();
		((UnityEventBase)heightPlus.onClick).RemoveAllListeners();
		heightMinus.onClick.AddListener((UnityAction)delegate
		{
			SetHeight((ShellHeight - 1) / 10 * 10);
		});
		heightPlus.onClick.AddListener((UnityAction)delegate
		{
			SetHeight((ShellHeight / 10 + 1) * 10);
		});
		RectTransform val22 = Child("HeightInput", settingsPanel);
		TopLeft(val22, 44f, -444f, 60f, 32f);
		Image targetGraphic = AddImage(val22, new Color(0f, 0f, 0f, 0.08f), raycast: true);
		TextMeshProUGUI val23 = Text(val22, "Value", 16f, ThemeColor, TextAlignmentOptions.Center);
		Stretch(val23.rectTransform);
		heightInput = val22.gameObject.AddComponent<TMP_InputField>();
		heightInput.targetGraphic = (Graphic)(object)targetGraphic;
		heightInput.textViewport = val22;
		heightInput.textComponent = (TMP_Text)(object)val23;
		heightInput.contentType = TMP_InputField.ContentType.IntegerNumber;
		heightInput.characterLimit = 4;
		((UnityEvent<string>)(object)heightInput.onEndEdit).AddListener((UnityAction<string>)delegate(string value)
		{
			if (int.TryParse(value, out var result))
			{
				SetHeight(result);
			}
			heightInput.SetTextWithoutNotify(ShellHeight.ToString());
		});
		RectTransform val24 = Child("HeightControls", settingsPanel);
		Stretch(val24);
		heightControlsGroup = val24.gameObject.AddComponent<CanvasGroup>();
		heightMinus.transform.SetParent(val24, false);
		heightPlus.transform.SetParent(val24, false);
		val22.SetParent(val24, false);
		RectTransform val25 = Child("PersistPins", settingsPanel);
		TopLeft(val25, 16f, -140f, 188f, 32f);
		AddImage(val25, Color.clear, raycast: true);
		persistPinsToggle = val25.gameObject.AddComponent<Toggle>();
		RectTransform val26 = Child("Box", val25);
		TopLeft(val26, 0f, -6f, 20f, 20f);
		Image val27 = AddImage(val26, Color.white, raycast: false);
		val27.sprite = MachineryStyle.RadioOff;
		val27.preserveAspect = true;
		RectTransform rect6 = Child("Check", val26);
		Stretch(rect6);
		Image val28 = AddImage(rect6, Color.white, raycast: false);
		val28.sprite = MachineryStyle.RadioOn;
		val28.preserveAspect = true;
		persistPinsToggle.targetGraphic = (Graphic)(object)val27;
		persistPinsToggle.graphic = (Graphic)(object)val28;
		persistPinsToggle.transition = Selectable.Transition.SpriteSwap;
		Toggle obj12 = persistPinsToggle;
		spriteState = default(SpriteState);
		spriteState.highlightedSprite = MachineryStyle.RadioOffHover;
		spriteState.pressedSprite = MachineryStyle.RadioPressed;
		obj12.spriteState = spriteState;
		TextMeshProUGUI obj13 = Text(val25, "Label", 13f, BodyTextColor, TextAlignmentOptions.MidlineLeft);
		TopLeft(obj13.rectTransform, 28f, 0f, 160f, 32f);
		obj13.text = L10n.T("persist_pins");
		TextMeshProUGUI obj14 = Text(settingsPanel, "PersistPinsDescription", 11f, BodyTextColor, TextAlignmentOptions.TopLeft);
		TopLeft(obj14.rectTransform, 16f, -178f, 188f, 20f);
		obj14.text = L10n.T("persist_description");
		obj14.enableWordWrapping = false;
		obj14.color = new Color(BodyTextColor.r, BodyTextColor.g, BodyTextColor.b, 0.75f);
		persistPinsToggle.SetIsOnWithoutNotify(persistPinsSetting.Value);
		((UnityEvent<bool>)(object)persistPinsToggle.onValueChanged).AddListener((UnityAction<bool>)delegate(bool value)
		{
			persistPinsSetting.Set(value);
			if (!value)
			{
				chemicalPinsSetting.Set("");
				waterPinsSetting.Set("");
			}
			ModEntry.UpdatePinPersistence(value);
		});
		settingsPanel.SetAsLastSibling();
		settingsPanel.gameObject.SetActive(false);
	}

	internal void UpdatePinPersistence(bool enabled)
	{
		if (enabled)
		{
			SavePins();
		}
		else
		{
			SavedPins.Set("");
		}
		forceOrder = true;
		RefreshHeight();
	}

	private void SetHeight(int value)
	{
		shellHeightSetting.Set(Mathf.Clamp(value, 620, 1000));
		RefreshHeight();
	}

	private void RefreshHeight()
	{
		layoutKey = null;
		if (latest != null)
		{
			Render(latest);
		}
	}

	private Button CreateFontButton(string name, string symbol, float x, int delta, bool spacing = false)
	{
		RectTransform val = Child(name, settingsPanel);
		TopLeft(val, x, spacing ? (-326f) : (-248f), 24f, 24f);
		Image val2 = AddImage(val, Color.white, raycast: true);
		val2.sprite = MachineryStyle.ButtonNormal;
		val2.type = Image.Type.Sliced;
		val2.pixelsPerUnitMultiplier = 0.5f;
		Button obj = val.gameObject.AddComponent<Button>();
		obj.targetGraphic = (Graphic)(object)val2;
		obj.transition = Selectable.Transition.SpriteSwap;
		SpriteState spriteState = default(SpriteState);
		spriteState.highlightedSprite = MachineryStyle.ButtonHover;
		spriteState.pressedSprite = MachineryStyle.ButtonPressed;
		obj.spriteState = spriteState;
		TextMeshProUGUI obj2 = Text(val, "Label", 18f, MachineryStyle.BUTTON_TEXT, TextAlignmentOptions.Center);
		obj2.text = symbol;
		Center(obj2.rectTransform, 0f, 0f, 24f, 40f);
		obj2.overflowMode = TextOverflowModes.Overflow;
		obj2.enableWordWrapping = false;
		obj.onClick.AddListener((UnityAction)delegate
		{
			if (spacing)
			{
				spacingSetting.Set(Mathf.Clamp(RowSpacing + delta, 70, 150));
			}
			else
			{
				fontSetting.Set(Mathf.Clamp(FontSize + delta, 10, 18));
			}
			layoutKey = null;
			if (latest != null)
			{
				Render(latest);
			}
			scroll.verticalNormalizedPosition = 1f;
		});
		return obj;
	}

	private void BuildChemicalArt()
	{
		originalChemicalImage = vanillaPanel.GetComponent<Image>();
		if (originalChemicalImage != null)
		{
			originalChemicalImageEnabled = originalChemicalImage.enabled;
		}
		if (originalChemicalImage == null || originalChemicalImage.sprite == null)
		{
			throw new InvalidOperationException("Missing chemical scanner device sprite.");
		}
		Sprite sprite = originalChemicalImage.sprite;
		Rect rect = sprite.rect;
		float num = rect.width * 2.325733f;
		chemicalArt = Own("ChemicalDevice", vanillaPanel);
		Center(chemicalArt, 0f, 0f, num * 0.94f, 714f);
		Image obj = AddImage(chemicalArt, originalChemicalImage.color, originalChemicalImage.raycastTarget);
		float num2 = 2.325733f;
		Canvas canvas = originalChemicalImage.canvas;
		float num3 = ((canvas != null) ? canvas.referencePixelsPerUnit : 100f);
		slicedChemicalSprite = Sprite.Create(sprite.texture, sprite.rect, new Vector2(0.5f, 0.5f), num3 / num2, 0u, SpriteMeshType.FullRect, new Vector4(0f, 65f, 0f, 165f));
		slicedChemicalSprite.name = "BLS_ChemicalDevice";
		obj.sprite = slicedChemicalSprite;
		obj.type = Image.Type.Sliced;
		obj.preserveAspect = false;
		originalChemicalImage.enabled = false;
		AlignChemicalAction(chem.matchButton);
		AlignChemicalAction(chem.confrontButton);
	}

	private void AlignChemicalAction(Button button)
	{
		if (!(button == null))
		{
			RectTransform component = button.GetComponent<RectTransform>();
			Remember(component);
			Vector2 val = default(Vector2);
			val = new Vector2(0.5f, 0f);
			component.anchorMax = val;
			component.anchorMin = val;
			component.pivot = new Vector2(0.5f, 0f);
			component.anchoredPosition = new Vector2(0f, 46f);
			component.sizeDelta = new Vector2(158f, 44f);
			TextMeshProUGUI componentInChildren = button.GetComponentInChildren<TextMeshProUGUI>(true);
			if (componentInChildren != null)
			{
				Remember(componentInChildren.rectTransform);
				originalTextStyles.Add(new TextState(componentInChildren));
				componentInChildren.enableAutoSizing = false;
				componentInChildren.fontSize = 18f;
				componentInChildren.alignment = TextAlignmentOptions.Center;
				Center(componentInChildren.rectTransform, 0f, 0f, 150f, 44f);
			}
		}
	}

	private void PositionAction(Button button)
	{
		if (!(button == null))
		{
			RectTransform component = button.GetComponent<RectTransform>();
			Vector2 val = default(Vector2);
			val = new Vector2(0.5f, 0f);
			component.anchorMax = val;
			component.anchorMin = val;
			component.pivot = new Vector2(0.5f, 0f);
			component.anchoredPosition = new Vector2(0f, 46f);
			component.sizeDelta = new Vector2(158f, 44f);
		}
	}

	private void BuildWaterArt()
	{
		originalWaterImage = vanillaPanel.GetComponent<Image>();
		if (originalWaterImage != null)
		{
			originalWaterImageEnabled = originalWaterImage.enabled;
		}
		if (originalWaterImage == null || originalWaterImage.sprite == null)
		{
			throw new InvalidOperationException("Missing water scanner device sprite.");
		}
		Sprite sprite = originalWaterImage.sprite;
		Canvas canvas = originalWaterImage.canvas;
		float num = ((canvas != null) ? canvas.referencePixelsPerUnit : 100f);
		slicedWaterSprite = Sprite.Create(sprite.texture, sprite.rect, new Vector2(0.5f, 0.5f), num / 2.325733f, 0u, SpriteMeshType.FullRect, new Vector4(0f, 65f, 0f, 180f));
		slicedWaterSprite.name = "BLS_WaterDevice";
		waterArt = Own("WaterDevice", vanillaPanel);
		Center(waterArt, 0f, 0f, 461.28586f, 714f);
		Image obj = AddImage(waterArt, originalWaterImage.color, originalWaterImage.raycastTarget);
		obj.sprite = slicedWaterSprite;
		obj.type = Image.Type.Sliced;
		originalWaterImage.enabled = false;
		AlignChemicalAction(water.matchButton);
		AlignChemicalAction(water.confrontButton);
	}

	private bool HasChemicalEffects()
	{
		Transform val = vanillaPanel.Find("chemPropertyGroup");
		if (val == null || !val.gameObject.activeSelf)
		{
			return false;
		}
		foreach (Transform item in val)
		{
			if (item.gameObject.activeSelf)
			{
				return true;
			}
		}
		return false;
	}

	private void Layout(int rowCount, int legendMask)
	{
		bool hasBottomAction = HasBottomAction;
		bool flag = chem != null && HasChemicalEffects();
		float num = (hasBottomAction ? 0f : 70f);
		float num2 = ((chem != null && !flag) ? 65f : 0f);
		int num3 = Mathf.Clamp(rowCount, 2, 6);
		string text = fixedHeightSetting.Value + "|" + ShellHeight + "|" + hasBottomAction + "|" + flag + "|" + FontSize + "|" + RowSpacing + "|" + ShowLegend + "|" + ShowBars + "|" + pinnedCount + "|" + rowCount + "|" + legendMask + "|" + barLeft + "|" + orderLabel.text + "|" + string.Join("|", ((TMP_Text)legend[0]).text, ((TMP_Text)legend[1]).text, ((TMP_Text)legend[2]).text, ((TMP_Text)legend[3]).text) + "|" + template.font.GetInstanceID() + "|" + ShowSpectrum + "|" + spectrumHeight + "|" + listHeight + "|" + SlimCasing;
		if (layoutKey == text)
		{
			return;
		}
		layoutKey = text;
		float num4 = ((water != null) ? 620f : 560f);
		float num5 = ((water != null) ? 804f : 744f) + spectrumHeight;
		float num6 = 220f;
		float num7 = (ShowSpectrum ? Mathf.Clamp(listHeight, 2f * RowHeight, 6f * RowHeight + (float)groupCount * HeaderHeight + ((pinnedCount > 0) ? 6f : 0f)) : ((float)num3 * RowHeight + ((pinnedCount > 0) ? 6f : 0f)));
		float num8 = ((chem != null) ? 451f : 549f) + num7 + (ShowLegend ? 36f : 0f) + (flag ? 65f : 0f) - num + spectrumHeight - HeadingSaved;
		float num9 = (fixedHeightSetting.Value ? ((float)ShellHeight) : Mathf.Clamp(num8, num4, num5));
		if (fixedHeightSetting.Value && water != null)
		{
			num9 += 88f + (hasBottomAction ? 10f : 0f);
		}
		float num10 = num9 - 714f;
		vanillaPanel.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, num9);
		if (chemicalArt != null)
		{
			float num11 = (hasBottomAction ? 0f : 5f);
			float num12 = (hasBottomAction ? 0f : 6f);
			chemicalArt.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, num9 - num11 - num12);
			chemicalArt.anchoredPosition = new Vector2(0f, (num11 - num12) * 0.5f);
		}
		viewHeight = ((chem != null) ? (180f + num + num2 + num10) : (num9 - 549f + num)) - spectrumHeight + HeadingSaved;
		screenExtension.gameObject.SetActive(true);
		if (chem != null)
		{
			Center(screen, 0f, 1f - num * 0.5f + 6f, 348f, 450f + num + num10);
			LayoutScreenSurround();
			PositionLine("TitleDivider", 0f, 156f + (num + num10) * 0.5f, 344f, 2f);
			PositionLine("TestDivider", 0f, 84f + (num + num10) * 0.5f, 344f, 2f);
			Center(chem.productNameTMP.rectTransform, 0f, 205f + num10 * 0.5f, 312f, 32f);
			Center(chem.totalVolumeTMP.rectTransform, 0f, 180f + num10 * 0.5f, 300f, 18f);
			Center(chem.testedTMP.rectTransform, -79f, 131f + num10 * 0.5f, 154f, 60f);
			Center(chem.labelTMP.rectTransform, 79f, 131f + num10 * 0.5f, 154f, 60f);
			Center((RectTransform)compositionRoot.transform, 0f, -24f + num10 * 0.5f, 320f, 222f);
			((Component)screen.Find("BLS_EffectDivider")).gameObject.SetActive(flag);
			PositionLine("EffectDivider", 0f, -155f - (num + num10) * 0.5f, 344f, 2f);
		}
		float num13 = Mathf.Ceil(orderLabel.GetPreferredValues(orderLabel.text).x) + 16f;
		num13 = Mathf.Clamp(num13, 32f, 180f);
		TopLeft(order, 320f - num13, 0f, num13, 20f);
		TopLeft(heading.rectTransform, 0f, 0f, 312f - num13, 20f);
		float y = 0f - HeadingHeight - spectrumHeight - viewHeight - 2f;
		int legendLines = 0;
		List<int> lineItems = new List<int>();
		float[] widths = new float[legend.Length];
		float lineWidth = 0f;
		for (int i = 0; i < legend.Length; i++)
		{
			bool flag2 = ShowLegend && (legendMask & (1 << (int)LegendKinds[i])) != 0;
			((Component)legendMarks[i]).gameObject.SetActive(flag2);
			((Component)legend[i]).gameObject.SetActive(flag2);
			if (flag2)
			{
				widths[i] = 10f + Mathf.Ceil(((TMP_Text)legend[i]).GetPreferredValues(((TMP_Text)legend[i]).text).x) + 2f;
				if (lineItems.Count > 0 && lineWidth + 8f + widths[i] > 320f)
				{
					PlaceLegendLine();
				}
				lineWidth += ((lineItems.Count > 0) ? 8f : 0f) + widths[i];
				lineItems.Add(i);
			}
		}
		PlaceLegendLine();
		if (chem != null && legendLines > 1)
		{
			float num14 = Mathf.Ceil((float)(legendLines - 1) * 18f / 30f) * 30f;
			viewHeight -= num14;
			for (int j = 0; j < legend.Length; j++)
			{
				if (((Component)legend[j]).gameObject.activeSelf)
				{
					RectTransform obj = legendMarks[j];
					obj.anchoredPosition += new Vector2(0f, num14);
					RectTransform rectTransform = ((TMP_Text)legend[j]).rectTransform;
					rectTransform.anchoredPosition += new Vector2(0f, num14);
				}
			}
		}
		if (chem != null && !ShowLegend)
		{
			viewHeight += 18f;
		}
		if (water != null && legendLines > 0)
		{
			float num15 = (float)legendLines * 18f;
			viewHeight -= num15;
			for (int k = 0; k < legend.Length; k++)
			{
				RectTransform obj2 = legendMarks[k];
				obj2.anchoredPosition += new Vector2(0f, num15);
				RectTransform rectTransform2 = ((TMP_Text)legend[k]).rectTransform;
				rectTransform2.anchoredPosition += new Vector2(0f, num15);
			}
		}
		if (hasBottomAction && (water != null || !flag))
		{
			float num16 = viewHeight;
			float num17 = num9 * 0.5f - ((water != null) ? 365f : 294f);
			float num18 = (0f - num9) * 0.5f + 114f;
			viewHeight = Mathf.Max(0f, num17 - num18 - 18f - (float)legendLines * 18f - spectrumHeight + HeadingSaved);
			float num19 = viewHeight - num16;
			for (int l = 0; l < legend.Length; l++)
			{
				RectTransform obj3 = legendMarks[l];
				obj3.anchoredPosition -= new Vector2(0f, num19);
				RectTransform rectTransform3 = ((TMP_Text)legend[l]).rectTransform;
				rectTransform3.anchoredPosition -= new Vector2(0f, num19);
			}
		}
		float num20 = ((pinnedCount > 0 && pinnedCount < rowCount) ? 6f : 0f);
		viewHeight = Mathf.Max(viewHeight, Mathf.Min(listHeight, 2f * RowHeight));
		bool flag3 = listHeight > viewHeight + 0.5f;
		viewWidth = 320f - (flag3 ? 14f : 0f);
		trackWidth = viewWidth - barLeft - 4f - PercentWidth;
		pinnedViewport.gameObject.SetActive(false);
		pinDivider.SetParent(content, false);
		pinDivider.gameObject.SetActive(num20 > 0f);
		TopLeft(pinDivider, 18f, (float)(-pinnedCount) * RowHeight - 2f, viewWidth - 18f, 1f);
		TopLeft(viewport, 0f, 0f - HeadingHeight - spectrumHeight, viewWidth, viewHeight);
		TopLeft((RectTransform)scroll.verticalScrollbar.transform, 314f, 0f - HeadingHeight - spectrumHeight, 6f, viewHeight);
		scroll.verticalScrollbar.gameObject.SetActive(flag3);
		foreach (RowView row in rows)
		{
			row.Root.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, viewWidth);
			TopLeft((RectTransform)row.Fill.transform.parent, barLeft, -11f, trackWidth, 8f);
			TopLeft(row.Percent.rectTransform, viewWidth - PercentWidth, -1f, PercentWidth, 28f);
		}
		if (!flag3)
		{
			scroll.StopMovement();
			content.anchoredPosition = Vector2.zero;
		}
		if (water != null)
		{
			float num21 = HeadingHeight + spectrumHeight + viewHeight + 2f + (float)legendLines * 18f;
			float num22 = 127f + num21 + 8f;
			float num23 = num9 * 0.5f - num6;
			vanillaPanel.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, num9);
			float num24 = (hasBottomAction ? 0f : (-21f));
			float num25 = (hasBottomAction ? 0f : 6f);
			waterArt.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, num9 + num24 - num25);
			waterArt.anchoredPosition = new Vector2(0f, (0f - num24 - num25) * 0.5f);
			float num26 = (hasBottomAction ? 10f : 0f);
			Center(screen, 0f, num23 - num22 * 0.5f + 6f + num26 * 0.5f, 336f, num22 + 36f - num26);
			LayoutScreenSurround();
			if (settingsPanel != null)
			{
				settingsPanel.anchoredPosition = new Vector2(settingsPanel.anchoredPosition.x, screenExtension.anchoredPosition.y + screenExtension.sizeDelta.y * 0.5f - num9 * 0.5f + 3f);
			}
			PositionLine("TitleDivider", 0f, num22 * 0.5f - 51f - num26 * 0.5f, 332f, 2f);
			PositionLine("TestDivider", 0f, num22 * 0.5f - 123f - num26 * 0.5f, 332f, 2f);
			Center(waterHeaderRoot, 0f, num23 - 21f + 6f, 312f, 60f);
			Center(waterHeading.rectTransform, 0f, 12f, 312f, 32f);
			Center(waterVolume.rectTransform, 0f, -13f, 300f, 18f);
			Center(water.testedTMP.rectTransform, -79f, num23 - 83f + 6f, 154f, 60f);
			Center(water.labelTMP.rectTransform, 79f, num23 - 83f + 6f, 154f, 60f);
			Center((RectTransform)compositionRoot.transform, 0f, num23 - 127f - num21 * 0.5f + 6f, 320f, num21);
		}
		if (!hasBottomAction)
		{
			return;
		}
		float num27 = (0f - num9) * 0.5f + 114f;
		float num28 = screen.anchoredPosition.y - screen.sizeDelta.y * 0.5f - num27;
		RectTransform obj4 = screen;
		obj4.sizeDelta += new Vector2(0f, num28);
		RectTransform obj5 = screen;
		obj5.anchoredPosition -= new Vector2(0f, num28 * 0.5f);
		foreach (Transform item in (Transform)screen)
		{
			RectTransform val2 = (RectTransform)((item is RectTransform) ? item : null);
			if (val2 != null)
			{
				val2.anchoredPosition += new Vector2(0f, num28 * 0.5f);
			}
		}
		LayoutScreenSurround();
		void PlaceLegendLine()
		{
			if (lineItems.Count != 0)
			{
				float num29 = 320f - lineWidth;
				foreach (int item2 in lineItems)
				{
					TopLeft(legendMarks[item2], num29, y - 7f, 6f, 6f);
					TopLeft(((TMP_Text)legend[item2]).rectTransform, num29 + 10f, y, widths[item2] - 10f, 20f);
					num29 += widths[item2] + 8f;
				}
				legendLines++;
				y -= 18f;
				lineItems.Clear();
				lineWidth = 0f;
			}
		}
	}

	private void LayoutScreenSurround()
	{
		screenLining.gameObject.SetActive(true);
		bool hasBottomAction = HasBottomAction;
		PixelPanelGraphic lining = screenLining.GetComponent<PixelPanelGraphic>();
		float liningRadius = (SlimCasing ? 40f : 56f);
		if (lining.RoundedRadius != liningRadius)
		{
			lining.RoundedRadius = liningRadius;
			lining.SetVerticesDirty();
		}
		float side = (SlimCasing ? (SlimLining * 2f) : ((water != null) ? 48f : 44f));
		float vertical = (SlimCasing ? (SlimLining * 2f) : 52f);
		Center(screenLining, screen.anchoredPosition.x, screen.anchoredPosition.y - (hasBottomAction ? 6f : 0f), screen.sizeDelta.x + side, screen.sizeDelta.y + (hasBottomAction ? 64f : vertical));
		if (hasBottomAction)
		{
			float num = screen.anchoredPosition.y + screen.sizeDelta.y * 0.5f + (SlimCasing ? SlimLining : 26f);
			Rect rect = vanillaPanel.rect;
			float num2 = (0f - rect.height) * 0.5f + 34f;
			Center(screenLining, 0f, (num + num2) * 0.5f, screen.sizeDelta.x + side, num - num2);
		}
		PixelPanelGraphic component = screenExtension.GetComponent<PixelPanelGraphic>();
		component.RoundedRadius = 44f;
		component.SetVerticesDirty();
		Center(screenExtension, screen.anchoredPosition.x, screen.anchoredPosition.y, screen.sizeDelta.x + 24f, screen.sizeDelta.y + 24f);
		screenExtension.gameObject.SetActive(!SlimCasing);
		LayoutCasing();
	}

	/// <summary>
	/// Slim mode: hide the stretched device sprite and wrap the screen in the same thin casing the settings panel
	/// uses (sprite-cut for the chemical scanner, teal pixel panel for the water scanner). Close and settings
	/// buttons move onto the casing's top bar; the settings panel docks next to the casing.
	/// </summary>
	private void LayoutCasing()
	{
		bool slim = SlimCasing;
		RectTransform art = ((waterArt != null) ? waterArt : chemicalArt);
		if (art != null)
		{
			art.gameObject.SetActive(!slim);
		}
		slimCasing.gameObject.SetActive(slim);
		if (!slim)
		{
			closeClassic?.Restore();
			gearClassic?.Restore();
			if (settingsPanel != null)
			{
				settingsPanel.anchoredPosition = new Vector2(settingsClassicPosition.x, (water != null) ? settingsPanel.anchoredPosition.y : settingsClassicPosition.y);
			}
			return;
		}
		Vector2 liningCenter = screenLining.anchoredPosition;
		Vector2 liningSize = screenLining.sizeDelta;
		float left = liningCenter.x - liningSize.x * 0.5f - SlimInset;
		float right = liningCenter.x + liningSize.x * 0.5f + SlimInset;
		float bottom = liningCenter.y - liningSize.y * 0.5f - SlimInset;
		float top = liningCenter.y + liningSize.y * 0.5f + SlimInset + SlimTopBar;
		Center(slimCasing, (left + right) * 0.5f, (top + bottom) * 0.5f, right - left, top - bottom);
		((Graphic)slimCasing.GetComponent<MaskableGraphic>()).SetVerticesDirty();
		float buttonY = top - 10f;
		float x = right - 14f;
		if (closeRect != null)
		{
			PlaceTopRight(closeRect, x, buttonY);
			x -= closeRect.rect.width + 8f;
		}
		if (gearRect != null)
		{
			PlaceTopRight(gearRect, x, buttonY);
		}
		if (settingsPanel != null)
		{
			Rect panelRect = vanillaPanel.rect;
			float sx = right + 12f - panelRect.width * 0.5f;
			float sy = ((water != null) ? settingsPanel.anchoredPosition.y : (top - panelRect.height * 0.5f));
			settingsPanel.anchoredPosition = new Vector2(sx, sy);
		}
	}

	private static void PlaceTopRight(RectTransform rect, float x, float y)
	{
		Vector2 size = rect.rect.size;
		Vector2 center = new Vector2(0.5f, 0.5f);
		rect.anchorMin = center;
		rect.anchorMax = center;
		rect.pivot = new Vector2(1f, 1f);
		rect.sizeDelta = size;
		rect.anchoredPosition = new Vector2(x, y);
	}

	private void PositionLine(string name, float x, float y, float width, float height)
	{
		Center((RectTransform)screen.Find("BLS_" + name), x, y, width, height);
	}

	private void PositionEffects()
	{
		if (chem == null)
		{
			return;
		}
		Transform obj = vanillaPanel.Find("chemPropertyGroup");
		RectTransform val = (obj as RectTransform);
		if (val == null)
		{
			return;
		}
		int num = 0;
		foreach (Transform item in (Transform)val)
		{
			if (item.gameObject.activeSelf)
			{
				num++;
			}
		}
		// The group lays effects out side by side (two per row in game), so two effects are still ONE row.
		// Counting effects instead of rows lifted "Euphoria + Toxicity" 24 px into the divider line.
		int perRow = EffectsPerRow(val);
		int effectRows = (num + perRow - 1) / perRow;
		float num2 = ((effectRows <= 1) ? (-209.35f) : (-185f)) - (HasBottomAction ? 0f : 70f) + 6f;
		Rect rect = vanillaPanel.rect;
		val.anchoredPosition = new Vector2(-19.59265f, num2 - (rect.height - 714f) * 0.5f);
	}

	private static int EffectsPerRow(RectTransform group)
	{
		GridLayoutGroup grid = group.GetComponent<GridLayoutGroup>();
		if (grid != null)
		{
			return (grid.constraint == GridLayoutGroup.Constraint.FixedColumnCount) ? Mathf.Max(1, grid.constraintCount) : 2;
		}
		if (group.GetComponent<VerticalLayoutGroup>() != null)
		{
			return 1;
		}
		if (group.GetComponent<HorizontalLayoutGroup>() != null)
		{
			return int.MaxValue / 2;
		}
		return 2;
	}

	private RowView CreateRow(int index)
	{
		RectTransform val = Child("Row" + index, content);
		TopLeft(val, 0f, (float)(-index) * RowHeight, viewWidth, RowHeight);
		AddImage(val, Color.clear, raycast: true);
		TextMeshProUGUI val2 = Text(val, "Name", 13f, BodyTextColor, TextAlignmentOptions.MidlineLeft);
		val2.raycastTarget = true;
		CustomUITooltipTrigger tooltip = val2.gameObject.AddComponent<CustomUITooltipTrigger>();
		TopLeft(val2.rectTransform, 0f, 0f, barLeft - 4f, RowHeight);
		TextMeshProUGUI val3 = Text(val, "Volume", 13f, BodyTextColor, TextAlignmentOptions.MidlineLeft);
		val3.richText = true; // tank / extraction suffixes are colored
		TopLeft(val3.rectTransform, 0f, 0f, barLeft - 4f, RowHeight);
		RectTransform val4 = Child("Track", val);
		TopLeft(val4, barLeft, -11f, trackWidth, 8f);
		AddImage(val4, TrackColor, raycast: false);
		RectTransform obj = Child("Fill", val4);
		Stretch(obj);
		obj.pivot = new Vector2(0f, 0.5f);
		Image fill = AddImage(obj, OtherColor, raycast: false);
		TextMeshProUGUI val5 = Text(val, "Percent", 14f, BodyTextColor, TextAlignmentOptions.MidlineRight);
		TopLeft(val5.rectTransform, viewWidth - PercentWidth, -1f, PercentWidth, 28f);
		RowView row = new RowView(val, val2, val3, val5, fill, tooltip);
		val3.raycastTarget = true;
		val5.raycastTarget = true;
		row.VolumeTooltip = val3.gameObject.AddComponent<CustomUITooltipTrigger>();
		row.PercentTooltip = val5.gameObject.AddComponent<CustomUITooltipTrigger>();
		RectTransform val6 = Child("Pin", val);
		TopLeft(val6, 0f, 0f, 18f, RowHeight);
		row.Pin = val6.gameObject.AddComponent<ScannerPinGraphic>();
		row.PinTooltip = val6.gameObject.AddComponent<CustomUITooltipTrigger>();
		RectTransform dropRect = Child("Drop", val);
		TopLeft(dropRect, 0f, 0f, DropWidth, RowHeight);
		row.Drop = dropRect.gameObject.AddComponent<ScannerDropGraphic>();
		row.Drop.color = DropColor;
		row.Drop.raycastTarget = true;
		row.DropTooltip = dropRect.gameObject.AddComponent<CustomUITooltipTrigger>();
		dropRect.gameObject.SetActive(false);
		Button obj2 = val6.gameObject.AddComponent<Button>();
		obj2.targetGraphic = (Graphic)(object)row.Pin;
		obj2.onClick.AddListener((UnityAction)delegate
		{
			TogglePin(row.Identifier);
		});
		return row;
	}

	private TankForecast tank;

	private const string TankCleanColor = "6FBF5A";

	private const string TankWarnColor = "D9534F";

	/// <summary>Fish tank mode: "(-2.25 mL)" behind contaminants the fish remove tonight, the needed water behind water.</summary>
	private IReadOnlyList<ComponentRow> currentRows = System.Array.Empty<ComponentRow>();

	/// <summary>Alcohol row: how much mush still fits at full yield. Mush rows: their own limit, red when over.</summary>
	private string ExtractionSuffix(ComponentRow row)
	{
		if (row == null || (tank != null && tank.FishCount > 0))
		{
			return string.Empty;
		}
		long alcohol = ExtractionLimit.Amount(currentRows, "alcohol");
		if (alcohol <= 0)
		{
			return string.Empty;
		}
		if (row.Identifier == "alcohol")
		{
			List<string> parts = new List<string>();
			bool over = false;
			foreach (ComponentRow other in currentRows)
			{
				if (other.AmountUl > 0 && ExtractionLimit.IsMush(other.Identifier))
				{
					long free = ExtractionLimit.MaxMushUl(other.Identifier, alcohol) - other.AmountUl;
					over |= free < 0;
					parts.Add(L10n.T(free >= 0 ? "ex_free" : "ex_over", L10n.FormatVolume(System.Math.Abs(free))));
				}
			}
			if (parts.Count == 0)
			{
				return " <color=#" + TankCleanColor + ">" + L10n.T("ex_alcohol_max", L10n.FormatVolume(ExtractionLimit.MaxMushUl("dream_cap_mush", alcohol)), L10n.FormatVolume(ExtractionLimit.MaxMushUl(ExtractionLimit.CoffeeMush, alcohol))) + "</color>";
			}
			return " <color=#" + (over ? TankWarnColor : TankCleanColor) + ">(" + string.Join(" · ", parts) + ")</color>";
		}
		if (ExtractionLimit.IsMush(row.Identifier) && row.AmountUl > 0)
		{
			long max = ExtractionLimit.MaxMushUl(row.Identifier, alcohol);
			return " <color=#" + ((row.AmountUl > max) ? TankWarnColor : TankCleanColor) + ">" + L10n.T("ex_mush_max", L10n.FormatVolume(max)) + "</color>";
		}
		return string.Empty;
	}

	private string ExtractionTooltip(ComponentRow row)
	{
		if (row == null || (tank != null && tank.FishCount > 0) || ExtractionLimit.Amount(currentRows, "alcohol") <= 0)
		{
			return string.Empty;
		}
		if (row.Identifier == "alcohol" || ExtractionLimit.IsMush(row.Identifier))
		{
			return "\n\n" + L10n.T("ex_tt");
		}
		return string.Empty;
	}

	private string RowSuffix(ComponentRow row)
	{
		return TankSuffix(row) + ExtractionSuffix(row);
	}

	private string TankSuffix(ComponentRow row)
	{
		if (tank == null || tank.FishCount == 0 || row == null)
		{
			return string.Empty;
		}
		if (row.Identifier == "water")
		{
			// Short on purpose (the spectrum row is narrow); the "best up to" value is in the tooltip.
			string text = L10n.T("tank_water_min", L10n.FormatVolume(tank.WasteUl));
			return " <color=#" + (tank.Starved ? TankWarnColor : TankCleanColor) + ">" + text + "</color>";
		}
		if (tank.RemovedUl.TryGetValue(row.Identifier, out long removed) && removed > 0)
		{
			return " <color=#" + TankCleanColor + ">(-" + L10n.FormatVolume(removed) + ")</color>";
		}
		return string.Empty;
	}

	private string TankTooltip(ComponentRow row)
	{
		if (tank == null || tank.FishCount == 0 || row == null)
		{
			return string.Empty;
		}
		if (row.Identifier == "water")
		{
			string text = "\n\n" + L10n.T("tank_tt_fish", tank.FishCount, L10n.FormatVolume(tank.WasteUl), L10n.FormatVolume(tank.CleanUl));
			text += "\n" + L10n.T(tank.Starved ? "tank_tt_starved" : "tank_tt_ok", L10n.FormatVolume(tank.WasteUl));
			if (tank.MaxWaterUl > tank.MinWaterUl)
			{
				text += "\n" + L10n.T("tank_tt_max", L10n.FormatVolume(tank.MaxWaterUl));
			}
			return text + "\n" + L10n.T("tank_tt_floor");
		}
		if (tank.RemovedUl.TryGetValue(row.Identifier, out long removed))
		{
			tank.FloorUl.TryGetValue(row.Identifier, out long floor);
			return "\n\n" + L10n.T("tank_tt_removed", L10n.FormatVolume(removed), L10n.FormatVolume(floor));
		}
		return string.Empty;
	}

	private void LayoutRowLabel(RowView row)
	{
		if (ShowSpectrum)
		{
			LayoutSpectrumRowLabel(row);
			return;
		}
		row.Volume.enableAutoSizing = false;
		float num =(RowBars ? barLeft : (viewWidth - PercentWidth - (ShowSpectrum ? 12f : 4f)));
		float num2 = Mathf.Ceil(row.Volume.GetPreferredValues(row.Volume.text).x) + 2f;
		bool hasDrop = row.Drop != null && row.Drop.gameObject.activeSelf;
		float dropSpace = (hasDrop ? DropWidth : 0f);
		float num3 = Mathf.Min(Mathf.Ceil(row.Name.GetPreferredValues(row.Name.text).x) + 1f, Mathf.Max(0f, num - 4f - num2 - 18f - dropSpace));
		TopLeft(row.Name.rectTransform, 18f, 0f, num3, RowHeight);
		TopLeft(row.Volume.rectTransform, 18f + num3, 0f, num2, RowHeight);
		if (hasDrop)
		{
			TopLeft(row.Drop.rectTransform, 18f + num3 + num2, 0f, DropWidth, RowHeight);
			row.Drop.SetVerticesDirty();
		}
	}

	/// <summary>Spectrum rows: [pin] name ... [drop] volume [square] percent. The name takes all remaining width.</summary>
	private void LayoutSpectrumRowLabel(RowView row)
	{
		float squareX = viewWidth - PercentWidth - 8f;
		float volumeWidth = Mathf.Ceil(row.Volume.GetPreferredValues(row.Volume.text).x) + 2f;
		// Keep room for the name: a long suffix shrinks (auto size) instead of pushing the name out.
		float maxVolumeWidth = Mathf.Max(40f, squareX - 6f - 18f - 6f - 90f);
		row.Volume.enableAutoSizing = volumeWidth > maxVolumeWidth;
		row.Volume.fontSizeMax = row.Volume.fontSize;
		row.Volume.fontSizeMin = 8f;
		volumeWidth = Mathf.Min(volumeWidth, maxVolumeWidth);
		float volumeX = squareX - 6f - volumeWidth;
		TopLeft(row.Volume.rectTransform, volumeX, 0f, volumeWidth, RowHeight);
		float nameRight = volumeX - 6f;
		if (row.Drop != null && row.Drop.gameObject.activeSelf)
		{
			nameRight -= DropWidth + 2f;
			TopLeft(row.Drop.rectTransform, volumeX - 4f - DropWidth, 0f, DropWidth, RowHeight);
			row.Drop.SetVerticesDirty();
		}
		TopLeft(row.Name.rectTransform, 18f, 0f, Mathf.Max(0f, nameRight - 18f), RowHeight);
	}

	private Scrollbar CreateScrollbar(RectTransform parent)
	{
		RectTransform val = Child("Scrollbar", parent);
		TopLeft(val, 314f, -24f, 6f, 180f);
		AddImage(val, Color.Lerp(ScreenColor, ThemeColor, 0.2f), raycast: true);
		RectTransform val2 = Child("SlidingArea", val);
		Stretch(val2);
		RectTransform val3 = Child("Handle", val2);
		Stretch(val3);
		Image targetGraphic = AddImage(val3, ThemeColor, raycast: true);
		Scrollbar obj = val.gameObject.AddComponent<Scrollbar>();
		scrollHint = val.gameObject.AddComponent<CustomUITooltipTrigger>();
		obj.handleRect = val3;
		obj.targetGraphic = (Graphic)(object)targetGraphic;
		obj.direction = Scrollbar.Direction.BottomToTop;
		return obj;
	}

	private void MoveEffectGroup(string name, float x, float y)
	{
		Transform val = vanillaPanel.Find(name);
		if (!(val == null))
		{
			RectTransform val2 = (val as RectTransform);
			if (!(val2 == null))
			{
				Remember(val2);
				val2.anchoredPosition = new Vector2(x, y);
			}
		}
	}

	private void MoveText(TextMeshProUGUI text, float x, float y, float width, float height, float size)
	{
		if (!(text == null))
		{
			Remember(text.rectTransform);
			originalTextStyles.Add(new TextState(text));
			Center(text.rectTransform, x, y, width, height);
			text.enableAutoSizing = false;
			text.fontSize = size;
			text.alignment = TextAlignmentOptions.Center;
		}
	}

	private TextMeshProUGUI Text(RectTransform parent, string name, float size, Color color, TextAlignmentOptions alignment)
	{
		TextMeshProUGUI val = ((Component)Child(name, parent)).gameObject.AddComponent<TextMeshProUGUI>();
		val.font = template.font;
		val.fontSharedMaterial = template.fontSharedMaterial;
		val.fontSize = size;
		val.enableAutoSizing = false;
		val.enableWordWrapping = false;
		val.overflowMode = TextOverflowModes.Ellipsis;
		val.richText = false;
		val.raycastTarget = false;
		val.color = color;
		val.alignment = alignment;
		val.margin = Vector4.zero;
		ownedTexts.Add(val);
		return val;
	}

	private void SyncFonts()
	{
		if (template == null)
		{
			return;
		}
		ChemScannerUIManager instance = ChemScannerUIManager.Instance;
		foreach (TextMeshProUGUI ownedText in ownedTexts)
		{
			if (ownedText == null)
			{
				continue;
			}
			if (instance != null && ownedText == waterHeading && instance.productNameTMP != null)
			{
				SyncHeaderStyle(ownedText, instance.productNameTMP, 18f);
				continue;
			}
			if (instance != null && ownedText == waterVolume && instance.totalVolumeTMP != null)
			{
				SyncHeaderStyle(ownedText, instance.totalVolumeTMP, 11f);
				continue;
			}
			if (ownedText.font != template.font)
			{
				ownedText.font = template.font;
			}
			if (ownedText.fontSharedMaterial != template.fontSharedMaterial)
			{
				ownedText.fontSharedMaterial = template.fontSharedMaterial;
			}
		}
	}

	private static void SyncHeaderStyle(TextMeshProUGUI target, TextMeshProUGUI source, float size)
	{
		TMP_FontAsset font = source.font;
		if (target.font != font)
		{
			target.font = font;
		}
		Material val = ((font == source.font) ? source.fontSharedMaterial : ((font != null) ? font.material : null));
		if (val != null && target.fontSharedMaterial != val)
		{
			target.fontSharedMaterial = val;
		}
		target.fontSize = size;
		target.enableAutoSizing = false;
		target.fontStyle = source.fontStyle;
		target.fontWeight = source.fontWeight;
		target.characterSpacing = source.characterSpacing;
		target.wordSpacing = source.wordSpacing;
		target.lineSpacing = source.lineSpacing;
		target.paragraphSpacing = source.paragraphSpacing;
		target.margin = source.margin;
		target.enableKerning = source.enableKerning;
		target.extraPadding = source.extraPadding;
		target.alignment = TextAlignmentOptions.Center;
	}

	private void Remember(RectTransform rect)
	{
		foreach (RectState originalRect in originalRects)
		{
			if (originalRect.Rect == rect)
			{
				return;
			}
		}
		originalRects.Add(new RectState(rect));
	}

	private RectTransform Own(string name, Transform parent)
	{
		RectTransform val = Child(name, parent);
		ownedRoots.Add(val.gameObject);
		return val;
	}

	internal static RectTransform Child(string name, Transform parent)
	{
		RectTransform val = (RectTransform)new GameObject("BLS_" + name, new Type[1] { typeof(RectTransform) })
		{
			layer = parent.gameObject.layer
		}.transform;
		val.SetParent(parent, false);
		return val;
	}

	private static Image AddImage(RectTransform rect, Color color, bool raycast)
	{
		Image obj = rect.gameObject.AddComponent<Image>();
		obj.color = color;
		obj.raycastTarget = raycast;
		return obj;
	}

	private static void Line(RectTransform parent, string name, float x, float y, float width, float height, Color color)
	{
		RectTransform rect = Child(name, parent);
		Center(rect, x, y, width, height);
		AddImage(rect, color, raycast: false);
	}

	private static void Center(RectTransform rect, float x, float y, float width, float height)
	{
		Vector2 val = default(Vector2);
		val = new Vector2(0.5f, 0.5f);
		rect.pivot = val;
		Vector2 anchorMin = (rect.anchorMax = val);
		rect.anchorMin = anchorMin;
		rect.anchoredPosition = new Vector2(x, y);
		rect.sizeDelta = new Vector2(width, height);
	}

	internal static void TopLeft(RectTransform rect, float x, float y, float width, float height)
	{
		Vector2 val = default(Vector2);
		val = new Vector2(0f, 1f);
		rect.pivot = val;
		Vector2 anchorMin = (rect.anchorMax = val);
		rect.anchorMin = anchorMin;
		rect.anchoredPosition = new Vector2(x, y);
		rect.sizeDelta = new Vector2(width, height);
	}

	private static void Stretch(RectTransform rect)
	{
		rect.anchorMin = Vector2.zero;
		rect.anchorMax = Vector2.one;
		rect.offsetMin = Vector2.zero;
		rect.offsetMax = Vector2.zero;
	}

	public void Dispose()
	{
		if (disposed)
		{
			return;
		}
		disposed = true;
		waterQualityText?.Dispose();
		foreach (GameObject ownedRoot in ownedRoots)
		{
			if (!(ownedRoot == null))
			{
				ownedRoot.SetActive(false);
				Object.Destroy(ownedRoot);
			}
		}
		foreach (RectState originalRect in originalRects)
		{
			originalRect.Restore();
		}
		foreach (TextState originalTextStyle in originalTextStyles)
		{
			originalTextStyle.Restore();
		}
		if (originalWaterImage != null)
		{
			originalWaterImage.enabled = originalWaterImageEnabled;
		}
		if (originalChemicalImage != null)
		{
			originalChemicalImage.enabled = originalChemicalImageEnabled;
		}
		if (slicedWaterSprite != null)
		{
			Object.Destroy(slicedWaterSprite);
		}
		if (slicedChemicalSprite != null)
		{
			Object.Destroy(slicedChemicalSprite);
		}
		if (template != null)
		{
			template.enabled = originalTextEnabled;
		}
		latest = null;
		previousItem = null;
	}

	static ScannerPanel()
	{
		ScreenColor = ((Color32)(new Color32((byte)41, (byte)35, (byte)54, byte.MaxValue)));
		TrackColor = ((Color32)(new Color32((byte)69, (byte)64, (byte)79, byte.MaxValue)));
		WaterColor = ((Color32)(new Color32((byte)117, (byte)182, (byte)179, byte.MaxValue)));
		IngredientColor = ((Color32)(new Color32((byte)173, (byte)147, (byte)193, byte.MaxValue)));
		OtherColor = ((Color32)(new Color32((byte)201, (byte)191, (byte)154, byte.MaxValue)));
		PollutantColor = ((Color32)(new Color32((byte)217, (byte)144, (byte)121, byte.MaxValue)));
		LegendKinds = new ComponentKind[4]
		{
			ComponentKind.Liquid,
			ComponentKind.Ingredient,
			ComponentKind.Other,
			ComponentKind.Pollutant
		};
		settingsConfig = ModConfig.For(L10n.ModId);
		barsSetting = settingsConfig.Define("show_bars", true, "Display", (Func<string>)(() => L10n.T("show_bars")), (Func<string>)null, false);
		fontSetting = settingsConfig.Define("component_font_size", 14, "Display", (Func<string>)(() => L10n.T("font_size")), (int?)10, (int?)18, (Func<string>)null, false);
		persistPinsSetting = settingsConfig.Define("persist_pins", false, "Display", (Func<string>)(() => L10n.T("persist_pins")), (Func<string>)null, false);
		chemicalPinsSetting = settingsConfig.Define("chemical_pins", "", "Display", (Func<string>)(() => L10n.T("chemical_pins")), (string[])null, (Func<string>)null, false);
		waterPinsSetting = settingsConfig.Define("water_pins", "", "Display", (Func<string>)(() => L10n.T("water_pins")), (string[])null, (Func<string>)null, false);
		fixedHeightSetting = settingsConfig.Define("fixed_shell_height", false, "Display", (Func<string>)(() => L10n.T("fixed_height")), (Func<string>)null, false);
		shellHeightSetting = settingsConfig.Define("shell_height", 714, "Display", (Func<string>)(() => L10n.T("shell_height")), (int?)620, (int?)1000, (Func<string>)null, false);
		spacingSetting = settingsConfig.Define("component_row_spacing", 100, "Display", (Func<string>)(() => L10n.T("row_spacing")), (int?)70, (int?)150, (Func<string>)null, false);
		slimCasingSetting = settingsConfig.Define("slim_casing", true, "Display", (Func<string>)(() => L10n.T("slim_casing")), (Func<string>)null, false);
		spectrumSetting = settingsConfig.Define("show_spectrum", true, "Display", (Func<string>)(() => L10n.T("show_spectrum")), (Func<string>)null, false);
		legendSetting = settingsConfig.Define("show_legend", false, "Display", (Func<string>)(() => L10n.T("show_legend")), (Func<string>)null, false);
	}
}
