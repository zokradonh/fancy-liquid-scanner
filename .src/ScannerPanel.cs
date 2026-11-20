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
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			Rect = rect;
			min = rect.anchorMin;
			max = rect.anchorMax;
			pivot = rect.pivot;
			size = rect.sizeDelta;
			position = rect.anchoredPosition;
		}

		internal void Restore()
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			if (!((Object)(object)Rect == (Object)null))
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
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			text = target;
			fontSize = ((TMP_Text)target).fontSize;
			autoSizing = ((TMP_Text)target).enableAutoSizing;
			alignment = ((TMP_Text)target).alignment;
		}

		internal void Restore()
		{
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			if (!((Object)(object)text == (Object)null))
			{
				((TMP_Text)text).fontSize = fontSize;
				((TMP_Text)text).enableAutoSizing = autoSizing;
				((TMP_Text)text).alignment = alignment;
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
			if (!((Object)(object)chem != (Object)null))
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
			if (!disposed && (Object)(object)vanillaPanel != (Object)null)
			{
				return (Object)(object)compositionRoot != (Object)null;
			}
			return false;
		}
	}

	private Color BodyTextColor
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return ((Graphic)template).color;
		}
	}

	private Color AccentTextColor
	{
		get
		{
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			if (!((Object)(object)water != (Object)null))
			{
				return ((Graphic)chem.productNameTMP).color;
			}
			return ((Graphic)water.testedTMP).color;
		}
	}

	private Color ThemeColor
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			if (!((Object)(object)water != (Object)null))
			{
				return OtherColor;
			}
			return ((Graphic)water.testedTMP).color;
		}
	}

	private bool HasBottomAction
	{
		get
		{
			if (!((Object)(object)chem != (Object)null))
			{
				if (!((Object)(object)water.matchButton != (Object)null) || !((Component)water.matchButton).gameObject.activeSelf)
				{
					if ((Object)(object)water.confrontButton != (Object)null)
					{
						return ((Component)water.confrontButton).gameObject.activeSelf;
					}
					return false;
				}
				return true;
			}
			if (!((Object)(object)chem.matchButton != (Object)null) || !((Component)chem.matchButton).gameObject.activeSelf)
			{
				if ((Object)(object)chem.confrontButton != (Object)null)
				{
					return ((Component)chem.confrontButton).gameObject.activeSelf;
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
		if ((Object)(object)vanillaPanel == (Object)null || (Object)(object)template == (Object)null)
		{
			throw new InvalidOperationException("Missing chemical scanner UI references.");
		}
		originalTextEnabled = ((Behaviour)template).enabled;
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
		if ((Object)(object)vanillaPanel == (Object)null || (Object)(object)template == (Object)null)
		{
			throw new InvalidOperationException("Missing water scanner UI references.");
		}
		originalTextEnabled = ((Behaviour)template).enabled;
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
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_040f: Unknown result type (might be due to invalid IL or missing references)
		//IL_048d: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0533: Unknown result type (might be due to invalid IL or missing references)
		//IL_0563: Unknown result type (might be due to invalid IL or missing references)
		//IL_056d: Expected O, but got Unknown
		//IL_05b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0685: Unknown result type (might be due to invalid IL or missing references)
		//IL_068b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0695: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_071b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0735: Unknown result type (might be due to invalid IL or missing references)
		//IL_074f: Unknown result type (might be due to invalid IL or missing references)
		//IL_075f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0779: Unknown result type (might be due to invalid IL or missing references)
		//IL_084c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0884: Unknown result type (might be due to invalid IL or missing references)
		//IL_0889: Unknown result type (might be due to invalid IL or missing references)
		//IL_0890: Unknown result type (might be due to invalid IL or missing references)
		//IL_0895: Unknown result type (might be due to invalid IL or missing references)
		//IL_089c: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0910: Unknown result type (might be due to invalid IL or missing references)
		Remember(vanillaPanel);
		vanillaPanel.SetSizeWithCurrentAnchors((RectTransform.Axis)0, 490.68f);
		vanillaPanel.SetSizeWithCurrentAnchors((RectTransform.Axis)1, 714f);
		if ((Object)(object)water != (Object)null)
		{
			BuildWaterArt();
		}
		else
		{
			BuildChemicalArt();
		}
		screen = Own("Screen", (Transform)(object)vanillaPanel);
		Center(screen, 0f, 1f, 348f, 450f);
		((Transform)screen).SetSiblingIndex(0);
		if ((Object)(object)waterArt != (Object)null)
		{
			((Transform)waterArt).SetSiblingIndex(0);
		}
		if ((Object)(object)chemicalArt != (Object)null)
		{
			((Transform)chemicalArt).SetSiblingIndex(0);
		}
		screenLining = Own("ScreenLining", (Transform)(object)vanillaPanel);
		((Transform)screenLining).SetSiblingIndex(1);
		PixelPanelGraphic pixelPanelGraphic = ((Component)screenLining).gameObject.AddComponent<PixelPanelGraphic>();
		pixelPanelGraphic.RoundedRadius = 56f;
		((Graphic)pixelPanelGraphic).color = (pixelPanelGraphic.BorderColor = ((Color32)(new Color32((byte)82, (byte)87, (byte)90, byte.MaxValue))));
		((Graphic)pixelPanelGraphic).raycastTarget = false;
		screenExtension = Own("ScreenBackgroundExtension", (Transform)(object)vanillaPanel);
		((Transform)screenExtension).SetSiblingIndex(2);
		PixelPanelGraphic pixelPanelGraphic2 = ((Component)screenExtension).gameObject.AddComponent<PixelPanelGraphic>();
		((Graphic)pixelPanelGraphic2).color = ScreenColor;
		pixelPanelGraphic2.BorderColor = ScreenColor;
		pixelPanelGraphic2.RoundedRadius = 44f;
		((Graphic)pixelPanelGraphic2).raycastTarget = false;
		((Component)screenExtension).gameObject.SetActive(false);
		slimCasing = Own("SlimCasing", (Transform)(object)vanillaPanel);
		((Transform)slimCasing).SetSiblingIndex(1);
		if ((Object)(object)water != (Object)null)
		{
			PixelPanelGraphic waterCasing = ((Component)slimCasing).gameObject.AddComponent<PixelPanelGraphic>();
			waterCasing.RoundedRadius = 54f;
			((Graphic)waterCasing).color = new Color32(103, 167, 165, byte.MaxValue);
			waterCasing.BorderColor = new Color32(57, 119, 117, byte.MaxValue);
			((Graphic)waterCasing).raycastTarget = true;
		}
		else
		{
			SettingsCasingGraphic chemCasing = ((Component)slimCasing).gameObject.AddComponent<SettingsCasingGraphic>();
			chemCasing.Source = originalChemicalImage.sprite;
			((Graphic)chemCasing).color = Color.white;
			((Graphic)chemCasing).raycastTarget = true;
		}
		((Component)slimCasing).gameObject.SetActive(false);
		PixelPanelGraphic pixelPanelGraphic3 = ((Component)screen).gameObject.AddComponent<PixelPanelGraphic>();
		pixelPanelGraphic3.RoundedRadius = 32f;
		((Graphic)pixelPanelGraphic3).color = ScreenColor;
		Color color = (pixelPanelGraphic3.BorderColor = ThemeColor);
		((Graphic)pixelPanelGraphic3).raycastTarget = false;
		Line(screen, "TitleDivider", 0f, 156f, 344f, 2f, color);
		Line(screen, "TestDivider", 0f, 84f, 344f, 2f, color);
		if ((Object)(object)chem != (Object)null)
		{
			Line(screen, "EffectDivider", 0f, -155f, 344f, 2f, color);
		}
		TextMeshProUGUI val = (((Object)(object)chem != (Object)null) ? chem.testedTMP : water.testedTMP);
		TextMeshProUGUI val2 = (((Object)(object)chem != (Object)null) ? chem.labelTMP : water.labelTMP);
		MoveText(val, -79f, 131f, 154f, 60f, 12f);
		MoveText(val2, 79f, 131f, 154f, 60f, 12f);
		waterQualityText = new WaterQualityText(val, val2);
		if ((Object)(object)chem != (Object)null)
		{
			MoveText(chem.productNameTMP, 0f, 205f, 312f, 32f, 18f);
			MoveText(chem.totalVolumeTMP, 0f, 180f, 300f, 18f, 11f);
			MoveEffectGroup("chemPropertyGroup", -19.59265f, -197f);
			MoveEffectGroup("ChemPropertyTMP", -3.09265f, -197f);
		}
		else
		{
			waterHeaderRoot = Own("WaterHeading", (Transform)(object)vanillaPanel);
			Center(waterHeaderRoot, 0f, 187f, 312f, 60f);
			waterHeading = Text(waterHeaderRoot, "ItemName", 18f, AccentTextColor, (TextAlignmentOptions)514);
			Center(((TMP_Text)waterHeading).rectTransform, 0f, 12f, 312f, 32f);
			waterVolume = Text(waterHeaderRoot, "TotalVolume", 11f, BodyTextColor, (TextAlignmentOptions)514);
			Center(((TMP_Text)waterVolume).rectTransform, 0f, -13f, 300f, 18f);
		}
		RectTransform val3 = Own("Composition", (Transform)(object)vanillaPanel);
		compositionRoot = ((Component)val3).gameObject;
		Center(val3, 0f, -24f, 320f, 222f);
		heading = Text(val3, "Heading", 12f, AccentTextColor, (TextAlignmentOptions)4097);
		TopLeft(((TMP_Text)heading).rectTransform, 0f, 0f, 250f, 20f);
		order = Child("Order", (Transform)(object)val3);
		TopLeft(order, 227f, 0f, 93f, 20f);
		Image targetGraphic = AddImage(order, TrackColor, raycast: true);
		Button obj = ((Component)order).gameObject.AddComponent<Button>();
		((Selectable)obj).targetGraphic = (Graphic)(object)targetGraphic;
		orderLabel = Text(order, "Label", 10f, AccentTextColor, (TextAlignmentOptions)514);
		Stretch(((TMP_Text)orderLabel).rectTransform);
		((UnityEvent)obj.onClick).AddListener((UnityAction)delegate
		{
			descending = !descending;
			forceOrder = true;
			if (latest != null)
			{
				Render(latest);
			}
			if ((Object)(object)scroll != (Object)null)
			{
				scroll.verticalNormalizedPosition = 1f;
			}
		});
		hover = ((Component)val3).gameObject.AddComponent<ScannerHover>();
		pinnedViewport = Child("PinnedViewport", (Transform)(object)val3);
		TopLeft(pinnedViewport, 0f, -24f, 320f, 180f);
		AddImage(pinnedViewport, Color.clear, raycast: true);
		((Component)pinnedViewport).gameObject.AddComponent<RectMask2D>();
		pinnedRoot = Child("Pinned", (Transform)(object)pinnedViewport);
		TopLeft(pinnedRoot, 0f, 0f, 320f, 180f);
		pinnedScroll = ((Component)pinnedViewport).gameObject.AddComponent<ScrollRect>();
		pinnedScroll.viewport = pinnedViewport;
		pinnedScroll.content = pinnedRoot;
		pinnedScroll.horizontal = false;
		pinnedScroll.vertical = true;
		pinnedScroll.inertia = false;
		pinnedScroll.movementType = (ScrollRect.MovementType)2;
		pinDivider = Child("PinDivider", (Transform)(object)val3);
		AddImage(pinDivider, Color.Lerp(ScreenColor, ThemeColor, 0.3f), raycast: false);
		viewport = Child("Viewport", (Transform)(object)val3);
		TopLeft(viewport, 0f, -24f, viewWidth, 180f);
		AddImage(viewport, Color.clear, raycast: true);
		((Component)viewport).gameObject.AddComponent<RectMask2D>();
		content = Child("Rows", (Transform)(object)viewport);
		content.anchorMin = new Vector2(0f, 1f);
		content.anchorMax = new Vector2(1f, 1f);
		content.pivot = new Vector2(0.5f, 1f);
		content.anchoredPosition = Vector2.zero;
		content.sizeDelta = new Vector2(0f, 180f);
		scroll = ((Component)viewport).gameObject.AddComponent<ScrollRect>();
		scroll.viewport = viewport;
		scroll.content = content;
		scroll.horizontal = false;
		scroll.vertical = true;
		scroll.inertia = false;
		scroll.movementType = (ScrollRect.MovementType)2;
		scroll.scrollSensitivity = RowHeight;
		if ((Object)(object)pinnedScroll != (Object)null)
		{
			pinnedScroll.scrollSensitivity = RowHeight;
		}
		scroll.verticalScrollbar = CreateScrollbar(val3);
		scroll.verticalScrollbarVisibility = (ScrollRect.ScrollbarVisibility)1;
		emptyLabel = Text(viewport, "Empty", 13f, BodyTextColor, (TextAlignmentOptions)514);
		Stretch(((TMP_Text)emptyLabel).rectTransform);
		legend = (TextMeshProUGUI[])(object)new TextMeshProUGUI[4];
		Color[] array = (Color[])(object)new Color[4] { WaterColor, IngredientColor, OtherColor, PollutantColor };
		for (int num = 0; num < legend.Length; num++)
		{
			RectTransform val4 = Child("LegendMark" + num, (Transform)(object)val3);
			legendMarks[num] = val4;
			AddImage(val4, array[num], raycast: false);
			legend[num] = Text(val3, "Legend" + num, 9f, BodyTextColor, (TextAlignmentOptions)4097);
		}
		spectrum = new SpectrumView(val3, Text, TogglePin);
		BuildSettings();
		((Behaviour)template).enabled = false;
	}

	internal void Render(CompositionSnapshot snapshot)
	{
		//IL_0730: Unknown result type (might be due to invalid IL or missing references)
		//IL_0767: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d14: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d19: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d78: Unknown result type (might be due to invalid IL or missing references)
		//IL_0da3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a64: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a52: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b6d: Expected O, but got Unknown
		//IL_0c2a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c52: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c23: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c1c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c15: Unknown result type (might be due to invalid IL or missing references)
		if (!IsAlive || snapshot == null)
		{
			return;
		}
		latest = snapshot;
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
		GameItem val = (((Object)(object)chem != (Object)null) ? chem.currentScannedItem : (((Object)(object)water != (Object)null) ? water.currentWaterContainer : null));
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
		((Behaviour)template).enabled = false;
		SyncFonts();
		((TMP_Text)settingsTitle).text = L10n.T("settings_title");
		((TMP_Text)barsLabel).text = L10n.T("show_bars");
		((TMP_Text)legendLabel).text = L10n.T("show_legend");
		legendToggle.SetIsOnWithoutNotify(legendSetting.Value);
		((Selectable)legendToggle).interactable = ShowBars;
		legendSettingGroup.alpha = (ShowBars ? 1f : 0.45f);
		((TMP_Text)heightModeLabel).text = (fixedHeightSetting.Value ? L10n.T("mode_fixed") : L10n.T("mode_auto"));
		heightControlsGroup.alpha = (fixedHeightSetting.Value ? 1f : 0.4f);
		heightControlsGroup.interactable = fixedHeightSetting.Value;
		heightControlsGroup.blocksRaycasts = fixedHeightSetting.Value;
		heightModeToggle.SetIsOnWithoutNotify(fixedHeightSetting.Value);
		if (!heightInput.isFocused)
		{
			heightInput.SetTextWithoutNotify(ShellHeight.ToString());
		}
		((Selectable)heightInput).interactable = fixedHeightSetting.Value;
		((Selectable)heightMinus).interactable = fixedHeightSetting.Value && ShellHeight > 620;
		((Selectable)heightPlus).interactable = fixedHeightSetting.Value && ShellHeight < 1000;
		((TMP_Text)fontLabel).text = L10n.T("font_size");
		((TMP_Text)fontValue).text = FontSize.ToString();
		((TMP_Text)spacingLabel).text = L10n.T("row_spacing");
		((TMP_Text)spacingValue).text = RowSpacing + "%";
		((Selectable)spacingMinus).interactable = RowSpacing > 70;
		((Selectable)spacingPlus).interactable = RowSpacing < 150;
		((Selectable)fontMinus).interactable = FontSize > 10;
		((Selectable)fontPlus).interactable = FontSize < 18;
		((TMP_Text)emptyLabel).fontSize = FontSize;
		scroll.scrollSensitivity = RowHeight;
		if ((Object)(object)pinnedScroll != (Object)null)
		{
			pinnedScroll.scrollSensitivity = RowHeight;
		}
		barsToggle.SetIsOnWithoutNotify(ShowBars);
		((TMP_Text)heading).text = L10n.T("composition_title");
		((TMP_Text)orderLabel).text = L10n.T(descending ? "order_desc" : "order_original");
		((TMP_Text)emptyLabel).text = L10n.T("empty");
		((Component)emptyLabel).gameObject.SetActive(list.Count == 0);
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
			float num4 = Mathf.Ceil(((TMP_Text)emptyLabel).GetPreferredValues(item4.Name).x) + 1f;
			float num5 = Mathf.Ceil(((TMP_Text)emptyLabel).GetPreferredValues(L10n.T("inline_volume", item4.VolumeText)).x) + 2f;
			num3 = Mathf.Max(num3, num4 + num5);
		}
		barLeft = Mathf.Min(174f + (float)(FontSize - 13) * 5f, num3 + 4f + 18f);
		if (ShowSpectrum)
		{
			spectrum.SetVisible(true);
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
			groupHeaders.Add(Text(content, "GroupHeader" + groupHeaders.Count, 10f, BodyTextColor, (TextAlignmentOptions)4097));
		}
		for (int h = 0; h < groupHeaders.Count; h++)
		{
			TextMeshProUGUI header = groupHeaders[h];
			((Component)header).gameObject.SetActive(h < headers.Count);
			if (h < headers.Count)
			{
				((TMP_Text)header).text = SpectrumView.ZoneName(headers[h].Kind);
				((TMP_Text)header).fontSize = Mathf.Max(9, FontSize - 3);
				((Graphic)header).color = KindColor(headers[h].Kind);
				TopLeft(((TMP_Text)header).rectTransform, 18f, 0f - headers[h].Y, viewWidth - 18f, HeaderHeight);
			}
		}
		PositionEffects();
		PositionAction(((Object)(object)chem != (Object)null) ? chem.matchButton : water.matchButton);
		PositionAction(((Object)(object)chem != (Object)null) ? chem.confrontButton : water.confrontButton);
		scrollHint.tooltipText = ((listHeight > viewHeight) ? L10n.T("scroll_hint") : string.Empty);
		waterQualityText.Refresh(val, (Object)(object)chem == (Object)null || val == null || !val.IsTag("CHEM_ITEM_TAG"), FontSize);
		if ((Object)(object)chem != (Object)null)
		{
			((TMP_Text)chem.totalVolumeTMP).text = L10n.T("total_volume", snapshot.TotalVolumeText);
		}
		if ((Object)(object)chem != (Object)null && (Object)(object)chem.productNameTMP != (Object)null)
		{
			((TMP_Text)chem.productNameTMP).text = L10n.ItemHeading(val);
		}
		if ((Object)(object)waterHeading != (Object)null)
		{
			((TMP_Text)waterHeading).text = L10n.ItemHeading(val);
			((TMP_Text)waterVolume).text = L10n.T("total_volume", snapshot.TotalVolumeText);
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
			((Component)rowView.Root).gameObject.SetActive(num6 < list.Count);
			if (num6 < list.Count)
			{
				ComponentRow componentRow = list[num6];
				bool flag = num6 < pinnedCount;
				((Transform)rowView.Root).SetParent((Transform)(object)content, false);
				TopLeft(rowView.Root, 0f, 0f - rowY[num6], viewWidth, RowHeight);
				rowView.Identifier = componentRow.Identifier;
				((Graphic)rowView.Pin).color = (flag ? ThemeColor : Color.Lerp(ScreenColor, BodyTextColor, 0.55f));
				rowView.Pin.Pinned = flag;
				((Graphic)rowView.Pin).SetVerticesDirty();
				rowView.PinTooltip.tooltipText = L10n.T(flag ? "unpin" : "pin");
				((Component)((Component)rowView.Fill).transform.parent).gameObject.SetActive(RowBars || ShowSpectrum);
				TextMeshProUGUI name2 = rowView.Name;
				float fontSize = (((TMP_Text)rowView.Volume).fontSize = FontSize);
				((TMP_Text)name2).fontSize = fontSize;
				((TMP_Text)rowView.Percent).fontSize = FontSize + 1;
				TopLeft(((Graphic)rowView.Pin).rectTransform, 0f, 0f, 18f, RowHeight);
				RectTransform track = (RectTransform)((Component)rowView.Fill).transform.parent;
				if (ShowSpectrum)
				{
					// Category square instead of a bar: the spectrum already shows the amounts.
					TopLeft(track, viewWidth - PercentWidth - 8f, Mathf.Round((0f - (RowHeight - 6f)) * 0.5f), 6f, 6f);
					((Graphic)((Component)track).GetComponent<Image>()).color = KindColor(componentRow.Kind);
				}
				else
				{
					TopLeft(track, barLeft, (0f - (RowHeight - 8f)) * 0.5f, trackWidth, 8f);
					((Graphic)((Component)track).GetComponent<Image>()).color = TrackColor;
				}
				TopLeft(((TMP_Text)rowView.Percent).rectTransform, viewWidth - PercentWidth, 0f, PercentWidth, RowHeight);
				((TMP_Text)rowView.Name).text = componentRow.Name;
				((TMP_Text)rowView.Volume).text = L10n.T("inline_volume", componentRow.VolumeText);
				((Component)rowView.Drop).gameObject.SetActive(componentRow.Evaporative);
				if (componentRow.Evaporative)
				{
					rowView.DropTooltip.tooltipText = L10n.T("evap_tooltip", componentRow.Name, L10n.FormatVolume(evaporativeUl), evapState);
				}
				LayoutRowLabel(rowView);
				((TMP_Text)rowView.Percent).text = componentRow.PercentText;
				((Graphic)rowView.Fill).color = KindColor(componentRow.Kind);
				((Graphic)rowView.Fill).rectTransform.anchorMax = new Vector2(ShowSpectrum ? 1f : Mathf.Clamp01((float)componentRow.Fraction), 1f);
				rowView.Tooltip.tooltipText = L10n.T("component_tooltip", componentRow.Name, componentRow.VolumeText, componentRow.PercentText) + "\n" + L10n.T("amount_exact", componentRow.AmountUl) + (componentRow.Evaporative ? ("\n" + L10n.T("evap_row_hint")) : string.Empty);
				rowView.VolumeTooltip.tooltipText = rowView.Tooltip.tooltipText;
				rowView.PercentTooltip.tooltipText = rowView.Tooltip.tooltipText;
			}
		}
		RectTransform obj = content;
		Rect rect = viewport.rect;
		obj.SetSizeWithCurrentAnchors((RectTransform.Axis)1, Mathf.Max(rect.height, listHeight));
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
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0372: Unknown result type (might be due to invalid IL or missing references)
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_033d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0342: Unknown result type (might be due to invalid IL or missing references)
		//IL_0347: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03be: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_043f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0519: Unknown result type (might be due to invalid IL or missing references)
		//IL_0533: Unknown result type (might be due to invalid IL or missing references)
		//IL_053d: Expected O, but got Unknown
		//IL_0549: Unknown result type (might be due to invalid IL or missing references)
		//IL_0553: Expected O, but got Unknown
		//IL_0582: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0606: Unknown result type (might be due to invalid IL or missing references)
		//IL_0655: Unknown result type (might be due to invalid IL or missing references)
		//IL_0673: Unknown result type (might be due to invalid IL or missing references)
		//IL_0689: Unknown result type (might be due to invalid IL or missing references)
		//IL_071d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0766: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_080e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0824: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0937: Unknown result type (might be due to invalid IL or missing references)
		//IL_0982: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a09: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a53: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b0d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b40: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b8f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bc3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c71: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c8f: Expected O, but got Unknown
		//IL_0c9a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cb8: Expected O, but got Unknown
		//IL_0cea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cf4: Expected O, but got Unknown
		//IL_0d06: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d10: Expected O, but got Unknown
		//IL_0d53: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d6e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e82: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ecb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0efe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f4d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f6b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f80: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fd4: Unknown result type (might be due to invalid IL or missing references)
		//IL_101f: Unknown result type (might be due to invalid IL or missing references)
		//IL_102a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1035: Unknown result type (might be due to invalid IL or missing references)
		//IL_1044: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e4: Unknown result type (might be due to invalid IL or missing references)
		Transform obj = ((Transform)vanillaPanel).Find("CloseButton");
		RectTransform val = (RectTransform)(object)((obj is RectTransform) ? obj : null);
		if ((Object)(object)val != (Object)null)
		{
			Remember(val);
			val.anchoredPosition += new Vector2(-8f, -6f);
		}
		closeRect = val;
		if ((Object)(object)val != (Object)null)
		{
			closeClassic = new RectState(val);
		}
		RectTransform val2 = Own("SettingsButton", (Transform)(object)vanillaPanel);
		gearRect = val2;
		Vector2 val3 = default(Vector2);
		val3 = new Vector2(1f, 1f);
		val2.anchorMax = val3;
		val2.anchorMin = val3;
		val2.pivot = new Vector2(1f, 1f);
		val2.sizeDelta = new Vector2(32f, 32f);
		val2.anchoredPosition = (Vector2)(((Object)(object)val != (Object)null) ? (val.anchoredPosition + new Vector2(-40f, 0f)) : new Vector2(-78f, -26f));
		Image val4 = AddImage(val2, Color.white, raycast: true);
		val4.sprite = MachineryStyle.ButtonNormal;
		val4.type = (Image.Type)1;
		val4.pixelsPerUnitMultiplier = 0.5f;
		Button obj2 = ((Component)val2).gameObject.AddComponent<Button>();
		((Selectable)obj2).targetGraphic = (Graphic)(object)val4;
		((Selectable)obj2).transition = (Selectable.Transition)2;
		SpriteState spriteState = default(SpriteState);
		spriteState.highlightedSprite = MachineryStyle.ButtonHover;
		spriteState.pressedSprite = MachineryStyle.ButtonPressed;
		((Selectable)obj2).spriteState = spriteState;
		RectTransform obj3 = Child("Gear", (Transform)(object)val2);
		Center(obj3, 0f, 0f, 21f, 21f);
		ScannerGearGraphic scannerGearGraphic = ((Component)obj3).gameObject.AddComponent<ScannerGearGraphic>();
		((Graphic)scannerGearGraphic).color = ((Color32)(new Color32((byte)100, (byte)52, (byte)59, byte.MaxValue)));
		((Graphic)scannerGearGraphic).raycastTarget = false;
		((Component)val2).gameObject.AddComponent<CustomUITooltipTrigger>().tooltipText = L10n.T("settings_title");
		settingsPanel = Own("SettingsPanel", (Transform)(object)vanillaPanel);
		RectTransform obj4 = settingsPanel;
		RectTransform obj5 = settingsPanel;
		val3 = new Vector2(1f, 1f);
		obj5.anchorMax = val3;
		obj4.anchorMin = val3;
		settingsPanel.pivot = new Vector2(0f, 1f);
		Rect rect;
		float width;
		if (!((Object)(object)chem != (Object)null))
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
		settingsPanel.anchoredPosition = new Vector2(num, ((Object)(object)chem != (Object)null) ? (-110f) : (-220f));
		settingsPanel.sizeDelta = new Vector2(220f, 510f);
		settingsClassicPosition = settingsPanel.anchoredPosition;
		gearClassic = new RectState(val2);
		RectTransform val5 = Child("NativeCasing", (Transform)(object)settingsPanel);
		Center(val5, 110f, -255f, 252f, 542f);
		val5.anchoredPosition = Vector2.zero;
		if ((Object)(object)water != (Object)null)
		{
			PixelPanelGraphic pixelPanelGraphic = ((Component)val5).gameObject.AddComponent<PixelPanelGraphic>();
			pixelPanelGraphic.RoundedRadius = 54f;
			((Graphic)pixelPanelGraphic).color = ((Color32)(new Color32((byte)103, (byte)167, (byte)165, byte.MaxValue)));
			pixelPanelGraphic.BorderColor = ((Color32)(new Color32((byte)57, (byte)119, (byte)117, byte.MaxValue)));
			((Graphic)pixelPanelGraphic).raycastTarget = true;
		}
		else
		{
			SettingsCasingGraphic settingsCasingGraphic = ((Component)val5).gameObject.AddComponent<SettingsCasingGraphic>();
			settingsCasingGraphic.Source = originalChemicalImage.sprite;
			((Graphic)settingsCasingGraphic).color = Color.white;
			((Graphic)settingsCasingGraphic).raycastTarget = true;
		}
		RectTransform obj6 = Child("SettingsScreen", (Transform)(object)settingsPanel);
		Stretch(obj6);
		PixelPanelGraphic pixelPanelGraphic2 = ((Component)obj6).gameObject.AddComponent<PixelPanelGraphic>();
		pixelPanelGraphic2.RoundedRadius = 38f;
		((Graphic)pixelPanelGraphic2).color = ScreenColor;
		pixelPanelGraphic2.BorderColor = ScreenColor;
		((Graphic)pixelPanelGraphic2).raycastTarget = true;
		settingsTitle = Text(settingsPanel, "Title", 16f, ThemeColor, (TextAlignmentOptions)4097);
		TopLeft(((TMP_Text)settingsTitle).rectTransform, 18f, -12f, 150f, 30f);
		RectTransform obj7 = Child("Close", (Transform)(object)settingsPanel);
		TopLeft(obj7, 177f, -12f, 28f, 28f);
		Image val6 = AddImage(obj7, Color.white, raycast: true);
		Image val7 = (((Object)(object)val != (Object)null) ? ((Component)val).GetComponent<Image>() : null);
		Button val8 = (((Object)(object)val != (Object)null) ? ((Component)val).GetComponent<Button>() : null);
		val6.sprite = (((Object)(object)val7 != (Object)null) ? val7.sprite : RenderHandler.LoadFromAtlas("Window/elements_outer", "border_top_button_x"));
		val6.preserveAspect = true;
		Button val9 = ((Component)obj7).gameObject.AddComponent<Button>();
		((Selectable)val9).targetGraphic = (Graphic)(object)val6;
		if ((Object)(object)val8 != (Object)null)
		{
			((Selectable)val9).transition = ((Selectable)val8).transition;
			((Selectable)val9).spriteState = ((Selectable)val8).spriteState;
			((Selectable)val9).colors = ((Selectable)val8).colors;
		}
		RectTransform rect2 = Child("Divider", (Transform)(object)settingsPanel);
		TopLeft(rect2, 16f, -50f, 188f, 1f);
		AddImage(rect2, ThemeColor, raycast: false);
		((UnityEvent)val9.onClick).AddListener((UnityAction)delegate
		{
			((Component)settingsPanel).gameObject.SetActive(false);
		});
		((UnityEvent)obj2.onClick).AddListener((UnityAction)delegate
		{
			((Component)settingsPanel).gameObject.SetActive(!((Component)settingsPanel).gameObject.activeSelf);
			((Transform)settingsPanel).SetAsLastSibling();
		});
		RectTransform val10 = Child("ShowBars", (Transform)(object)settingsPanel);
		TopLeft(val10, 16f, -64f, 188f, 32f);
		AddImage(val10, Color.clear, raycast: true);
		barsToggle = ((Component)val10).gameObject.AddComponent<Toggle>();
		RectTransform val11 = Child("Box", (Transform)(object)val10);
		TopLeft(val11, 0f, -6f, 20f, 20f);
		Image val12 = AddImage(val11, Color.white, raycast: false);
		val12.sprite = MachineryStyle.RadioOff;
		val12.type = (Image.Type)0;
		val12.preserveAspect = true;
		RectTransform rect3 = Child("Check", (Transform)(object)val11);
		Stretch(rect3);
		Image val13 = AddImage(rect3, Color.white, raycast: false);
		val13.sprite = MachineryStyle.RadioOn;
		val13.preserveAspect = true;
		((Selectable)barsToggle).targetGraphic = (Graphic)(object)val12;
		barsToggle.graphic = (Graphic)(object)val13;
		((Selectable)barsToggle).transition = (Selectable.Transition)2;
		Toggle obj8 = barsToggle;
		spriteState = default(SpriteState);
		spriteState.highlightedSprite = MachineryStyle.RadioOffHover;
		spriteState.pressedSprite = MachineryStyle.RadioPressed;
		((Selectable)obj8).spriteState = spriteState;
		barsLabel = Text(val10, "Label", 13f, BodyTextColor, (TextAlignmentOptions)4097);
		TopLeft(((TMP_Text)barsLabel).rectTransform, 28f, 0f, 160f, 32f);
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
		RectTransform val14 = Child("ShowLegend", (Transform)(object)settingsPanel);
		TopLeft(val14, 16f, -102f, 188f, 32f);
		AddImage(val14, Color.clear, raycast: true);
		legendToggle = ((Component)val14).gameObject.AddComponent<Toggle>();
		RectTransform val15 = Child("Box", (Transform)(object)val14);
		TopLeft(val15, 0f, -6f, 20f, 20f);
		Image val16 = AddImage(val15, Color.white, raycast: false);
		val16.sprite = MachineryStyle.RadioOff;
		val16.type = (Image.Type)0;
		val16.preserveAspect = true;
		RectTransform rect4 = Child("Check", (Transform)(object)val15);
		Stretch(rect4);
		Image val17 = AddImage(rect4, Color.white, raycast: false);
		val17.sprite = MachineryStyle.RadioOn;
		val17.preserveAspect = true;
		((Selectable)legendToggle).targetGraphic = (Graphic)(object)val16;
		legendToggle.graphic = (Graphic)(object)val17;
		((Selectable)legendToggle).transition = (Selectable.Transition)2;
		Toggle obj9 = legendToggle;
		spriteState = default(SpriteState);
		spriteState.highlightedSprite = MachineryStyle.RadioOffHover;
		spriteState.pressedSprite = MachineryStyle.RadioPressed;
		((Selectable)obj9).spriteState = spriteState;
		legendLabel = Text(val14, "Label", 13f, BodyTextColor, (TextAlignmentOptions)4097);
		TopLeft(((TMP_Text)legendLabel).rectTransform, 28f, 0f, 160f, 32f);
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
		legendSettingGroup = ((Component)val14).gameObject.AddComponent<CanvasGroup>();
		fontLabel = Text(settingsPanel, "FontLabel", 13f, BodyTextColor, (TextAlignmentOptions)4097);
		TopLeft(((TMP_Text)fontLabel).rectTransform, 16f, -208f, 188f, 28f);
		fontMinus = CreateFontButton("Minus", "−", 16f, -1);
		fontPlus = CreateFontButton("Plus", "+", 108f, 1);
		fontValue = Text(settingsPanel, "FontValue", 16f, ThemeColor, (TextAlignmentOptions)514);
		TopLeft(((TMP_Text)fontValue).rectTransform, 44f, -244f, 60f, 32f);
		spacingLabel = Text(settingsPanel, "SpacingLabel", 13f, BodyTextColor, (TextAlignmentOptions)4097);
		TopLeft(((TMP_Text)spacingLabel).rectTransform, 16f, -286f, 188f, 28f);
		spacingMinus = CreateFontButton("SpacingMinus", "−", 16f, -10, spacing: true);
		spacingPlus = CreateFontButton("SpacingPlus", "+", 108f, 10, spacing: true);
		spacingValue = Text(settingsPanel, "SpacingValue", 16f, ThemeColor, (TextAlignmentOptions)514);
		TopLeft(((TMP_Text)spacingValue).rectTransform, 44f, -322f, 60f, 32f);
		TextMeshProUGUI obj10 = Text(settingsPanel, "HeightTitle", 13f, BodyTextColor, (TextAlignmentOptions)4097);
		TopLeft(((TMP_Text)obj10).rectTransform, 16f, -364f, 188f, 28f);
		((TMP_Text)obj10).text = L10n.T("shell_height");
		RectTransform val18 = Child("HeightMode", (Transform)(object)settingsPanel);
		TopLeft(val18, 16f, -398f, 188f, 32f);
		AddImage(val18, Color.clear, raycast: true);
		heightModeToggle = ((Component)val18).gameObject.AddComponent<Toggle>();
		RectTransform val19 = Child("Box", (Transform)(object)val18);
		TopLeft(val19, 0f, -6f, 20f, 20f);
		Image val20 = AddImage(val19, Color.white, raycast: false);
		val20.sprite = MachineryStyle.RadioOff;
		val20.preserveAspect = true;
		RectTransform rect5 = Child("Check", (Transform)(object)val19);
		Stretch(rect5);
		Image val21 = AddImage(rect5, Color.white, raycast: false);
		val21.sprite = MachineryStyle.RadioOn;
		val21.preserveAspect = true;
		((Selectable)heightModeToggle).targetGraphic = (Graphic)(object)val20;
		heightModeToggle.graphic = (Graphic)(object)val21;
		((Selectable)heightModeToggle).transition = (Selectable.Transition)2;
		Toggle obj11 = heightModeToggle;
		spriteState = default(SpriteState);
		spriteState.highlightedSprite = MachineryStyle.RadioOffHover;
		spriteState.pressedSprite = MachineryStyle.RadioPressed;
		((Selectable)obj11).spriteState = spriteState;
		heightModeLabel = Text(val18, "Label", 13f, BodyTextColor, (TextAlignmentOptions)4097);
		TopLeft(((TMP_Text)heightModeLabel).rectTransform, 28f, 0f, 160f, 32f);
		heightModeToggle.SetIsOnWithoutNotify(fixedHeightSetting.Value);
		((UnityEvent<bool>)(object)heightModeToggle.onValueChanged).AddListener((UnityAction<bool>)delegate(bool value)
		{
			fixedHeightSetting.Set(value);
			RefreshHeight();
		});
		heightMinus = CreateFontButton("HeightMinus", "−", 16f, 0);
		heightPlus = CreateFontButton("HeightPlus", "+", 108f, 0);
		TopLeft((RectTransform)((Component)heightMinus).transform, 16f, -448f, 24f, 24f);
		TopLeft((RectTransform)((Component)heightPlus).transform, 108f, -448f, 24f, 24f);
		((UnityEventBase)heightMinus.onClick).RemoveAllListeners();
		((UnityEventBase)heightPlus.onClick).RemoveAllListeners();
		((UnityEvent)heightMinus.onClick).AddListener((UnityAction)delegate
		{
			SetHeight((ShellHeight - 1) / 10 * 10);
		});
		((UnityEvent)heightPlus.onClick).AddListener((UnityAction)delegate
		{
			SetHeight((ShellHeight / 10 + 1) * 10);
		});
		RectTransform val22 = Child("HeightInput", (Transform)(object)settingsPanel);
		TopLeft(val22, 44f, -444f, 60f, 32f);
		Image targetGraphic = AddImage(val22, new Color(0f, 0f, 0f, 0.08f), raycast: true);
		TextMeshProUGUI val23 = Text(val22, "Value", 16f, ThemeColor, (TextAlignmentOptions)514);
		Stretch(((TMP_Text)val23).rectTransform);
		heightInput = ((Component)val22).gameObject.AddComponent<TMP_InputField>();
		((Selectable)heightInput).targetGraphic = (Graphic)(object)targetGraphic;
		heightInput.textViewport = val22;
		heightInput.textComponent = (TMP_Text)(object)val23;
		heightInput.contentType = (TMP_InputField.ContentType)2;
		heightInput.characterLimit = 4;
		((UnityEvent<string>)(object)heightInput.onEndEdit).AddListener((UnityAction<string>)delegate(string value)
		{
			if (int.TryParse(value, out var result))
			{
				SetHeight(result);
			}
			heightInput.SetTextWithoutNotify(ShellHeight.ToString());
		});
		RectTransform val24 = Child("HeightControls", (Transform)(object)settingsPanel);
		Stretch(val24);
		heightControlsGroup = ((Component)val24).gameObject.AddComponent<CanvasGroup>();
		((Component)heightMinus).transform.SetParent((Transform)(object)val24, false);
		((Component)heightPlus).transform.SetParent((Transform)(object)val24, false);
		((Transform)val22).SetParent((Transform)(object)val24, false);
		RectTransform val25 = Child("PersistPins", (Transform)(object)settingsPanel);
		TopLeft(val25, 16f, -140f, 188f, 32f);
		AddImage(val25, Color.clear, raycast: true);
		persistPinsToggle = ((Component)val25).gameObject.AddComponent<Toggle>();
		RectTransform val26 = Child("Box", (Transform)(object)val25);
		TopLeft(val26, 0f, -6f, 20f, 20f);
		Image val27 = AddImage(val26, Color.white, raycast: false);
		val27.sprite = MachineryStyle.RadioOff;
		val27.preserveAspect = true;
		RectTransform rect6 = Child("Check", (Transform)(object)val26);
		Stretch(rect6);
		Image val28 = AddImage(rect6, Color.white, raycast: false);
		val28.sprite = MachineryStyle.RadioOn;
		val28.preserveAspect = true;
		((Selectable)persistPinsToggle).targetGraphic = (Graphic)(object)val27;
		persistPinsToggle.graphic = (Graphic)(object)val28;
		((Selectable)persistPinsToggle).transition = (Selectable.Transition)2;
		Toggle obj12 = persistPinsToggle;
		spriteState = default(SpriteState);
		spriteState.highlightedSprite = MachineryStyle.RadioOffHover;
		spriteState.pressedSprite = MachineryStyle.RadioPressed;
		((Selectable)obj12).spriteState = spriteState;
		TextMeshProUGUI obj13 = Text(val25, "Label", 13f, BodyTextColor, (TextAlignmentOptions)4097);
		TopLeft(((TMP_Text)obj13).rectTransform, 28f, 0f, 160f, 32f);
		((TMP_Text)obj13).text = L10n.T("persist_pins");
		TextMeshProUGUI obj14 = Text(settingsPanel, "PersistPinsDescription", 11f, BodyTextColor, (TextAlignmentOptions)257);
		TopLeft(((TMP_Text)obj14).rectTransform, 16f, -178f, 188f, 20f);
		((TMP_Text)obj14).text = L10n.T("persist_description");
		((TMP_Text)obj14).enableWordWrapping = false;
		((Graphic)obj14).color = new Color(BodyTextColor.r, BodyTextColor.g, BodyTextColor.b, 0.75f);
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
		((Transform)settingsPanel).SetAsLastSibling();
		((Component)settingsPanel).gameObject.SetActive(false);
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
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Expected O, but got Unknown
		RectTransform val = Child(name, (Transform)(object)settingsPanel);
		TopLeft(val, x, spacing ? (-326f) : (-248f), 24f, 24f);
		Image val2 = AddImage(val, Color.white, raycast: true);
		val2.sprite = MachineryStyle.ButtonNormal;
		val2.type = (Image.Type)1;
		val2.pixelsPerUnitMultiplier = 0.5f;
		Button obj = ((Component)val).gameObject.AddComponent<Button>();
		((Selectable)obj).targetGraphic = (Graphic)(object)val2;
		((Selectable)obj).transition = (Selectable.Transition)2;
		SpriteState spriteState = default(SpriteState);
		spriteState.highlightedSprite = MachineryStyle.ButtonHover;
		spriteState.pressedSprite = MachineryStyle.ButtonPressed;
		((Selectable)obj).spriteState = spriteState;
		TextMeshProUGUI obj2 = Text(val, "Label", 18f, MachineryStyle.BUTTON_TEXT, (TextAlignmentOptions)514);
		((TMP_Text)obj2).text = symbol;
		Center(((TMP_Text)obj2).rectTransform, 0f, 0f, 24f, 40f);
		((TMP_Text)obj2).overflowMode = (TextOverflowModes)0;
		((TMP_Text)obj2).enableWordWrapping = false;
		((UnityEvent)obj.onClick).AddListener((UnityAction)delegate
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
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		originalChemicalImage = ((Component)vanillaPanel).GetComponent<Image>();
		if ((Object)(object)originalChemicalImage != (Object)null)
		{
			originalChemicalImageEnabled = ((Behaviour)originalChemicalImage).enabled;
		}
		if ((Object)(object)originalChemicalImage == (Object)null || (Object)(object)originalChemicalImage.sprite == (Object)null)
		{
			throw new InvalidOperationException("Missing chemical scanner device sprite.");
		}
		Sprite sprite = originalChemicalImage.sprite;
		Rect rect = sprite.rect;
		float num = rect.width * 2.325733f;
		chemicalArt = Own("ChemicalDevice", (Transform)(object)vanillaPanel);
		Center(chemicalArt, 0f, 0f, num * 0.94f, 714f);
		Image obj = AddImage(chemicalArt, ((Graphic)originalChemicalImage).color, ((Graphic)originalChemicalImage).raycastTarget);
		float num2 = 2.325733f;
		Canvas canvas = ((Graphic)originalChemicalImage).canvas;
		float num3 = (((Object)(object)canvas != (Object)null) ? canvas.referencePixelsPerUnit : 100f);
		slicedChemicalSprite = Sprite.Create(sprite.texture, sprite.rect, new Vector2(0.5f, 0.5f), num3 / num2, 0u, (SpriteMeshType)0, new Vector4(0f, 65f, 0f, 165f));
		((Object)slicedChemicalSprite).name = "BLS_ChemicalDevice";
		obj.sprite = slicedChemicalSprite;
		obj.type = (Image.Type)1;
		obj.preserveAspect = false;
		((Behaviour)originalChemicalImage).enabled = false;
		AlignChemicalAction(chem.matchButton);
		AlignChemicalAction(chem.confrontButton);
	}

	private void AlignChemicalAction(Button button)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)button == (Object)null))
		{
			RectTransform component = ((Component)button).GetComponent<RectTransform>();
			Remember(component);
			Vector2 val = default(Vector2);
			val = new Vector2(0.5f, 0f);
			component.anchorMax = val;
			component.anchorMin = val;
			component.pivot = new Vector2(0.5f, 0f);
			component.anchoredPosition = new Vector2(0f, 46f);
			component.sizeDelta = new Vector2(158f, 44f);
			TextMeshProUGUI componentInChildren = ((Component)button).GetComponentInChildren<TextMeshProUGUI>(true);
			if ((Object)(object)componentInChildren != (Object)null)
			{
				Remember(((TMP_Text)componentInChildren).rectTransform);
				originalTextStyles.Add(new TextState(componentInChildren));
				((TMP_Text)componentInChildren).enableAutoSizing = false;
				((TMP_Text)componentInChildren).fontSize = 18f;
				((TMP_Text)componentInChildren).alignment = (TextAlignmentOptions)514;
				Center(((TMP_Text)componentInChildren).rectTransform, 0f, 0f, 150f, 44f);
			}
		}
	}

	private void PositionAction(Button button)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)button == (Object)null))
		{
			RectTransform component = ((Component)button).GetComponent<RectTransform>();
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
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		originalWaterImage = ((Component)vanillaPanel).GetComponent<Image>();
		if ((Object)(object)originalWaterImage != (Object)null)
		{
			originalWaterImageEnabled = ((Behaviour)originalWaterImage).enabled;
		}
		if ((Object)(object)originalWaterImage == (Object)null || (Object)(object)originalWaterImage.sprite == (Object)null)
		{
			throw new InvalidOperationException("Missing water scanner device sprite.");
		}
		Sprite sprite = originalWaterImage.sprite;
		Canvas canvas = ((Graphic)originalWaterImage).canvas;
		float num = (((Object)(object)canvas != (Object)null) ? canvas.referencePixelsPerUnit : 100f);
		slicedWaterSprite = Sprite.Create(sprite.texture, sprite.rect, new Vector2(0.5f, 0.5f), num / 2.325733f, 0u, (SpriteMeshType)0, new Vector4(0f, 65f, 0f, 180f));
		((Object)slicedWaterSprite).name = "BLS_WaterDevice";
		waterArt = Own("WaterDevice", (Transform)(object)vanillaPanel);
		Center(waterArt, 0f, 0f, 461.28586f, 714f);
		Image obj = AddImage(waterArt, ((Graphic)originalWaterImage).color, ((Graphic)originalWaterImage).raycastTarget);
		obj.sprite = slicedWaterSprite;
		obj.type = (Image.Type)1;
		((Behaviour)originalWaterImage).enabled = false;
		AlignChemicalAction(water.matchButton);
		AlignChemicalAction(water.confrontButton);
	}

	private bool HasChemicalEffects()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		Transform val = ((Transform)vanillaPanel).Find("chemPropertyGroup");
		if ((Object)(object)val == (Object)null || !((Component)val).gameObject.activeSelf)
		{
			return false;
		}
		foreach (Transform item in val)
		{
			if (((Component)item).gameObject.activeSelf)
			{
				return true;
			}
		}
		return false;
	}

	private void Layout(int rowCount, int legendMask)
	{
		//IL_05df: Unknown result type (might be due to invalid IL or missing references)
		//IL_0562: Unknown result type (might be due to invalid IL or missing references)
		//IL_0589: Expected O, but got Unknown
		//IL_03aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0718: Unknown result type (might be due to invalid IL or missing references)
		//IL_0830: Unknown result type (might be due to invalid IL or missing references)
		//IL_083c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0841: Unknown result type (might be due to invalid IL or missing references)
		//IL_085a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0866: Unknown result type (might be due to invalid IL or missing references)
		//IL_086b: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0905: Unknown result type (might be due to invalid IL or missing references)
		//IL_090a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0923: Unknown result type (might be due to invalid IL or missing references)
		//IL_092f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0934: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b57: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b76: Expected O, but got Unknown
		//IL_09eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_09fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a15: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a21: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a26: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bc5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be5: Expected O, but got Unknown
		//IL_0c3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f3e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f6b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f77: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f7c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f8d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f9f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fa4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fc4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fce: Expected O, but got Unknown
		//IL_0cf4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fd7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fe9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ef4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f21: Expected O, but got Unknown
		//IL_0d69: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d79: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d89: Unknown result type (might be due to invalid IL or missing references)
		//IL_0da9: Unknown result type (might be due to invalid IL or missing references)
		bool hasBottomAction = HasBottomAction;
		bool flag = (Object)(object)chem != (Object)null && HasChemicalEffects();
		float num = (hasBottomAction ? 0f : 70f);
		float num2 = (((Object)(object)chem != (Object)null && !flag) ? 65f : 0f);
		int num3 = Mathf.Clamp(rowCount, 2, 6);
		string text = fixedHeightSetting.Value + "|" + ShellHeight + "|" + hasBottomAction + "|" + flag + "|" + FontSize + "|" + RowSpacing + "|" + ShowLegend + "|" + ShowBars + "|" + pinnedCount + "|" + rowCount + "|" + legendMask + "|" + barLeft + "|" + ((TMP_Text)orderLabel).text + "|" + string.Join("|", ((TMP_Text)legend[0]).text, ((TMP_Text)legend[1]).text, ((TMP_Text)legend[2]).text, ((TMP_Text)legend[3]).text) + "|" + ((Object)((TMP_Text)template).font).GetInstanceID() + "|" + ShowSpectrum + "|" + spectrumHeight + "|" + listHeight + "|" + SlimCasing;
		if (layoutKey == text)
		{
			return;
		}
		layoutKey = text;
		float num4 = (((Object)(object)water != (Object)null) ? 620f : 560f);
		float num5 = (((Object)(object)water != (Object)null) ? 804f : 744f) + spectrumHeight;
		float num6 = 220f;
		float num7 = (ShowSpectrum ? Mathf.Clamp(listHeight, 2f * RowHeight, 6f * RowHeight + (float)groupCount * HeaderHeight + ((pinnedCount > 0) ? 6f : 0f)) : ((float)num3 * RowHeight + ((pinnedCount > 0) ? 6f : 0f)));
		float num8 = (((Object)(object)chem != (Object)null) ? 451f : 549f) + num7 + (ShowLegend ? 36f : 0f) + (flag ? 65f : 0f) - num + spectrumHeight;
		float num9 = (fixedHeightSetting.Value ? ((float)ShellHeight) : Mathf.Clamp(num8, num4, num5));
		if (fixedHeightSetting.Value && (Object)(object)water != (Object)null)
		{
			num9 += 88f + (hasBottomAction ? 10f : 0f);
		}
		float num10 = num9 - 714f;
		vanillaPanel.SetSizeWithCurrentAnchors((RectTransform.Axis)1, num9);
		if ((Object)(object)chemicalArt != (Object)null)
		{
			float num11 = (hasBottomAction ? 0f : 5f);
			float num12 = (hasBottomAction ? 0f : 6f);
			chemicalArt.SetSizeWithCurrentAnchors((RectTransform.Axis)1, num9 - num11 - num12);
			chemicalArt.anchoredPosition = new Vector2(0f, (num11 - num12) * 0.5f);
		}
		viewHeight = (((Object)(object)chem != (Object)null) ? (180f + num + num2 + num10) : (num9 - 549f + num)) - spectrumHeight;
		((Component)screenExtension).gameObject.SetActive(true);
		if ((Object)(object)chem != (Object)null)
		{
			Center(screen, 0f, 1f - num * 0.5f + 6f, 348f, 450f + num + num10);
			LayoutScreenSurround();
			PositionLine("TitleDivider", 0f, 156f + (num + num10) * 0.5f, 344f, 2f);
			PositionLine("TestDivider", 0f, 84f + (num + num10) * 0.5f, 344f, 2f);
			Center(((TMP_Text)chem.productNameTMP).rectTransform, 0f, 205f + num10 * 0.5f, 312f, 32f);
			Center(((TMP_Text)chem.totalVolumeTMP).rectTransform, 0f, 180f + num10 * 0.5f, 300f, 18f);
			Center(((TMP_Text)chem.testedTMP).rectTransform, -79f, 131f + num10 * 0.5f, 154f, 60f);
			Center(((TMP_Text)chem.labelTMP).rectTransform, 79f, 131f + num10 * 0.5f, 154f, 60f);
			Center((RectTransform)compositionRoot.transform, 0f, -24f + num10 * 0.5f, 320f, 222f);
			((Component)((Transform)screen).Find("BLS_EffectDivider")).gameObject.SetActive(flag);
			PositionLine("EffectDivider", 0f, -155f - (num + num10) * 0.5f, 344f, 2f);
		}
		float num13 = Mathf.Ceil(((TMP_Text)orderLabel).GetPreferredValues(((TMP_Text)orderLabel).text).x) + 16f;
		num13 = Mathf.Clamp(num13, 32f, 180f);
		TopLeft(order, 320f - num13, 0f, num13, 20f);
		TopLeft(((TMP_Text)heading).rectTransform, 0f, 0f, 312f - num13, 20f);
		float y = -24f - spectrumHeight - viewHeight - 2f;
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
		if ((Object)(object)chem != (Object)null && legendLines > 1)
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
		if ((Object)(object)chem != (Object)null && !ShowLegend)
		{
			viewHeight += 18f;
		}
		if ((Object)(object)water != (Object)null && legendLines > 0)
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
		if (hasBottomAction && ((Object)(object)water != (Object)null || !flag))
		{
			float num16 = viewHeight;
			float num17 = num9 * 0.5f - (((Object)(object)water != (Object)null) ? 365f : 294f);
			float num18 = (0f - num9) * 0.5f + 114f;
			viewHeight = Mathf.Max(0f, num17 - num18 - 18f - (float)legendLines * 18f - spectrumHeight);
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
		((Component)pinnedViewport).gameObject.SetActive(false);
		((Transform)pinDivider).SetParent((Transform)(object)content, false);
		((Component)pinDivider).gameObject.SetActive(num20 > 0f);
		TopLeft(pinDivider, 18f, (float)(-pinnedCount) * RowHeight - 2f, viewWidth - 18f, 1f);
		TopLeft(viewport, 0f, -24f - spectrumHeight, viewWidth, viewHeight);
		TopLeft((RectTransform)((Component)scroll.verticalScrollbar).transform, 314f, -24f - spectrumHeight, 6f, viewHeight);
		((Component)scroll.verticalScrollbar).gameObject.SetActive(flag3);
		foreach (RowView row in rows)
		{
			row.Root.SetSizeWithCurrentAnchors((RectTransform.Axis)0, viewWidth);
			TopLeft((RectTransform)((Component)row.Fill).transform.parent, barLeft, -11f, trackWidth, 8f);
			TopLeft(((TMP_Text)row.Percent).rectTransform, viewWidth - PercentWidth, -1f, PercentWidth, 28f);
		}
		if (!flag3)
		{
			scroll.StopMovement();
			content.anchoredPosition = Vector2.zero;
		}
		if ((Object)(object)water != (Object)null)
		{
			float num21 = 24f + spectrumHeight + viewHeight + 2f + (float)legendLines * 18f;
			float num22 = 127f + num21 + 8f;
			float num23 = num9 * 0.5f - num6;
			vanillaPanel.SetSizeWithCurrentAnchors((RectTransform.Axis)1, num9);
			float num24 = (hasBottomAction ? 0f : (-21f));
			float num25 = (hasBottomAction ? 0f : 6f);
			waterArt.SetSizeWithCurrentAnchors((RectTransform.Axis)1, num9 + num24 - num25);
			waterArt.anchoredPosition = new Vector2(0f, (0f - num24 - num25) * 0.5f);
			float num26 = (hasBottomAction ? 10f : 0f);
			Center(screen, 0f, num23 - num22 * 0.5f + 6f + num26 * 0.5f, 336f, num22 + 36f - num26);
			LayoutScreenSurround();
			if ((Object)(object)settingsPanel != (Object)null)
			{
				settingsPanel.anchoredPosition = new Vector2(settingsPanel.anchoredPosition.x, screenExtension.anchoredPosition.y + screenExtension.sizeDelta.y * 0.5f - num9 * 0.5f + 3f);
			}
			PositionLine("TitleDivider", 0f, num22 * 0.5f - 51f - num26 * 0.5f, 332f, 2f);
			PositionLine("TestDivider", 0f, num22 * 0.5f - 123f - num26 * 0.5f, 332f, 2f);
			Center(waterHeaderRoot, 0f, num23 - 21f + 6f, 312f, 60f);
			Center(((TMP_Text)waterHeading).rectTransform, 0f, 12f, 312f, 32f);
			Center(((TMP_Text)waterVolume).rectTransform, 0f, -13f, 300f, 18f);
			Center(((TMP_Text)water.testedTMP).rectTransform, -79f, num23 - 83f + 6f, 154f, 60f);
			Center(((TMP_Text)water.labelTMP).rectTransform, 79f, num23 - 83f + 6f, 154f, 60f);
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
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		((Component)screenLining).gameObject.SetActive(true);
		bool hasBottomAction = HasBottomAction;
		PixelPanelGraphic lining = ((Component)screenLining).GetComponent<PixelPanelGraphic>();
		float liningRadius = (SlimCasing ? 40f : 56f);
		if (lining.RoundedRadius != liningRadius)
		{
			lining.RoundedRadius = liningRadius;
			((Graphic)lining).SetVerticesDirty();
		}
		float side = (SlimCasing ? (SlimLining * 2f) : (((Object)(object)water != (Object)null) ? 48f : 44f));
		float vertical = (SlimCasing ? (SlimLining * 2f) : 52f);
		Center(screenLining, screen.anchoredPosition.x, screen.anchoredPosition.y - (hasBottomAction ? 6f : 0f), screen.sizeDelta.x + side, screen.sizeDelta.y + (hasBottomAction ? 64f : vertical));
		if (hasBottomAction)
		{
			float num = screen.anchoredPosition.y + screen.sizeDelta.y * 0.5f + (SlimCasing ? SlimLining : 26f);
			Rect rect = vanillaPanel.rect;
			float num2 = (0f - rect.height) * 0.5f + 34f;
			Center(screenLining, 0f, (num + num2) * 0.5f, screen.sizeDelta.x + side, num - num2);
		}
		PixelPanelGraphic component = ((Component)screenExtension).GetComponent<PixelPanelGraphic>();
		component.RoundedRadius = 44f;
		((Graphic)component).SetVerticesDirty();
		Center(screenExtension, screen.anchoredPosition.x, screen.anchoredPosition.y, screen.sizeDelta.x + 24f, screen.sizeDelta.y + 24f);
		((Component)screenExtension).gameObject.SetActive(!SlimCasing);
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
		RectTransform art = (((Object)(object)waterArt != (Object)null) ? waterArt : chemicalArt);
		if ((Object)(object)art != (Object)null)
		{
			((Component)art).gameObject.SetActive(!slim);
		}
		((Component)slimCasing).gameObject.SetActive(slim);
		if (!slim)
		{
			closeClassic?.Restore();
			gearClassic?.Restore();
			if ((Object)(object)settingsPanel != (Object)null)
			{
				settingsPanel.anchoredPosition = new Vector2(settingsClassicPosition.x, ((Object)(object)water != (Object)null) ? settingsPanel.anchoredPosition.y : settingsClassicPosition.y);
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
		((Graphic)((Component)slimCasing).GetComponent<MaskableGraphic>()).SetVerticesDirty();
		float buttonY = top - 10f;
		float x = right - 14f;
		if ((Object)(object)closeRect != (Object)null)
		{
			PlaceTopRight(closeRect, x, buttonY);
			x -= closeRect.rect.width + 8f;
		}
		if ((Object)(object)gearRect != (Object)null)
		{
			PlaceTopRight(gearRect, x, buttonY);
		}
		if ((Object)(object)settingsPanel != (Object)null)
		{
			Rect panelRect = vanillaPanel.rect;
			float sx = right + 12f - panelRect.width * 0.5f;
			float sy = (((Object)(object)water != (Object)null) ? settingsPanel.anchoredPosition.y : (top - panelRect.height * 0.5f));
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
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		Center((RectTransform)((Transform)screen).Find("BLS_" + name), x, y, width, height);
	}

	private void PositionEffects()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)chem == (Object)null)
		{
			return;
		}
		Transform obj = ((Transform)vanillaPanel).Find("chemPropertyGroup");
		RectTransform val = (RectTransform)(object)((obj is RectTransform) ? obj : null);
		if ((Object)(object)val == (Object)null)
		{
			return;
		}
		int num = 0;
		foreach (Transform item in (Transform)val)
		{
			if (((Component)item).gameObject.activeSelf)
			{
				num++;
			}
		}
		float num2 = ((num <= 1) ? (-209.35f) : (-185f)) - (HasBottomAction ? 0f : 70f) + 6f;
		Rect rect = vanillaPanel.rect;
		val.anchoredPosition = new Vector2(-19.59265f, num2 - (rect.height - 714f) * 0.5f);
	}

	private RowView CreateRow(int index)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Expected O, but got Unknown
		RectTransform val = Child("Row" + index, (Transform)(object)content);
		TopLeft(val, 0f, (float)(-index) * RowHeight, viewWidth, RowHeight);
		AddImage(val, Color.clear, raycast: true);
		TextMeshProUGUI val2 = Text(val, "Name", 13f, BodyTextColor, (TextAlignmentOptions)4097);
		((Graphic)val2).raycastTarget = true;
		CustomUITooltipTrigger tooltip = ((Component)val2).gameObject.AddComponent<CustomUITooltipTrigger>();
		TopLeft(((TMP_Text)val2).rectTransform, 0f, 0f, barLeft - 4f, RowHeight);
		TextMeshProUGUI val3 = Text(val, "Volume", 13f, BodyTextColor, (TextAlignmentOptions)4097);
		TopLeft(((TMP_Text)val3).rectTransform, 0f, 0f, barLeft - 4f, RowHeight);
		RectTransform val4 = Child("Track", (Transform)(object)val);
		TopLeft(val4, barLeft, -11f, trackWidth, 8f);
		AddImage(val4, TrackColor, raycast: false);
		RectTransform obj = Child("Fill", (Transform)(object)val4);
		Stretch(obj);
		obj.pivot = new Vector2(0f, 0.5f);
		Image fill = AddImage(obj, OtherColor, raycast: false);
		TextMeshProUGUI val5 = Text(val, "Percent", 14f, BodyTextColor, (TextAlignmentOptions)4100);
		TopLeft(((TMP_Text)val5).rectTransform, viewWidth - PercentWidth, -1f, PercentWidth, 28f);
		RowView row = new RowView(val, val2, val3, val5, fill, tooltip);
		((Graphic)val3).raycastTarget = true;
		((Graphic)val5).raycastTarget = true;
		row.VolumeTooltip = ((Component)val3).gameObject.AddComponent<CustomUITooltipTrigger>();
		row.PercentTooltip = ((Component)val5).gameObject.AddComponent<CustomUITooltipTrigger>();
		RectTransform val6 = Child("Pin", (Transform)(object)val);
		TopLeft(val6, 0f, 0f, 18f, RowHeight);
		row.Pin = ((Component)val6).gameObject.AddComponent<ScannerPinGraphic>();
		row.PinTooltip = ((Component)val6).gameObject.AddComponent<CustomUITooltipTrigger>();
		RectTransform dropRect = Child("Drop", (Transform)(object)val);
		TopLeft(dropRect, 0f, 0f, DropWidth, RowHeight);
		row.Drop = ((Component)dropRect).gameObject.AddComponent<ScannerDropGraphic>();
		((Graphic)row.Drop).color = DropColor;
		((Graphic)row.Drop).raycastTarget = true;
		row.DropTooltip = ((Component)dropRect).gameObject.AddComponent<CustomUITooltipTrigger>();
		((Component)dropRect).gameObject.SetActive(false);
		Button obj2 = ((Component)val6).gameObject.AddComponent<Button>();
		((Selectable)obj2).targetGraphic = (Graphic)(object)row.Pin;
		((UnityEvent)obj2.onClick).AddListener((UnityAction)delegate
		{
			TogglePin(row.Identifier);
		});
		return row;
	}

	private void LayoutRowLabel(RowView row)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		float num = (RowBars ? barLeft : (viewWidth - PercentWidth - (ShowSpectrum ? 12f : 4f)));
		float num2 = Mathf.Ceil(((TMP_Text)row.Volume).GetPreferredValues(((TMP_Text)row.Volume).text).x) + 2f;
		bool hasDrop = (Object)(object)row.Drop != (Object)null && ((Component)row.Drop).gameObject.activeSelf;
		float dropSpace = (hasDrop ? DropWidth : 0f);
		float num3 = Mathf.Min(Mathf.Ceil(((TMP_Text)row.Name).GetPreferredValues(((TMP_Text)row.Name).text).x) + 1f, Mathf.Max(0f, num - 4f - num2 - 18f - dropSpace));
		TopLeft(((TMP_Text)row.Name).rectTransform, 18f, 0f, num3, RowHeight);
		TopLeft(((TMP_Text)row.Volume).rectTransform, 18f + num3, 0f, num2, RowHeight);
		if (hasDrop)
		{
			TopLeft(((Graphic)row.Drop).rectTransform, 18f + num3 + num2, 0f, DropWidth, RowHeight);
			((Graphic)row.Drop).SetVerticesDirty();
		}
	}

	private Scrollbar CreateScrollbar(RectTransform parent)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		RectTransform val = Child("Scrollbar", (Transform)(object)parent);
		TopLeft(val, 314f, -24f, 6f, 180f);
		AddImage(val, Color.Lerp(ScreenColor, ThemeColor, 0.2f), raycast: true);
		RectTransform val2 = Child("SlidingArea", (Transform)(object)val);
		Stretch(val2);
		RectTransform val3 = Child("Handle", (Transform)(object)val2);
		Stretch(val3);
		Image targetGraphic = AddImage(val3, ThemeColor, raycast: true);
		Scrollbar obj = ((Component)val).gameObject.AddComponent<Scrollbar>();
		scrollHint = ((Component)val).gameObject.AddComponent<CustomUITooltipTrigger>();
		obj.handleRect = val3;
		((Selectable)obj).targetGraphic = (Graphic)(object)targetGraphic;
		obj.direction = (Scrollbar.Direction)2;
		return obj;
	}

	private void MoveEffectGroup(string name, float x, float y)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		Transform val = ((Transform)vanillaPanel).Find(name);
		if (!((Object)(object)val == (Object)null))
		{
			RectTransform val2 = (RectTransform)(object)((val is RectTransform) ? val : null);
			if (!((Object)(object)val2 == (Object)null))
			{
				Remember(val2);
				val2.anchoredPosition = new Vector2(x, y);
			}
		}
	}

	private void MoveText(TextMeshProUGUI text, float x, float y, float width, float height, float size)
	{
		if (!((Object)(object)text == (Object)null))
		{
			Remember(((TMP_Text)text).rectTransform);
			originalTextStyles.Add(new TextState(text));
			Center(((TMP_Text)text).rectTransform, x, y, width, height);
			((TMP_Text)text).enableAutoSizing = false;
			((TMP_Text)text).fontSize = size;
			((TMP_Text)text).alignment = (TextAlignmentOptions)514;
		}
	}

	private TextMeshProUGUI Text(RectTransform parent, string name, float size, Color color, TextAlignmentOptions alignment)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		TextMeshProUGUI val = ((Component)Child(name, (Transform)(object)parent)).gameObject.AddComponent<TextMeshProUGUI>();
		((TMP_Text)val).font = ((TMP_Text)template).font;
		((TMP_Text)val).fontSharedMaterial = ((TMP_Text)template).fontSharedMaterial;
		((TMP_Text)val).fontSize = size;
		((TMP_Text)val).enableAutoSizing = false;
		((TMP_Text)val).enableWordWrapping = false;
		((TMP_Text)val).overflowMode = (TextOverflowModes)1;
		((TMP_Text)val).richText = false;
		((Graphic)val).raycastTarget = false;
		((Graphic)val).color = color;
		((TMP_Text)val).alignment = alignment;
		((TMP_Text)val).margin = Vector4.zero;
		ownedTexts.Add(val);
		return val;
	}

	private void SyncFonts()
	{
		if ((Object)(object)template == (Object)null)
		{
			return;
		}
		ChemScannerUIManager instance = ChemScannerUIManager.Instance;
		foreach (TextMeshProUGUI ownedText in ownedTexts)
		{
			if ((Object)(object)ownedText == (Object)null)
			{
				continue;
			}
			if ((Object)(object)instance != (Object)null && (Object)(object)ownedText == (Object)(object)waterHeading && (Object)(object)instance.productNameTMP != (Object)null)
			{
				SyncHeaderStyle(ownedText, instance.productNameTMP, 18f);
				continue;
			}
			if ((Object)(object)instance != (Object)null && (Object)(object)ownedText == (Object)(object)waterVolume && (Object)(object)instance.totalVolumeTMP != (Object)null)
			{
				SyncHeaderStyle(ownedText, instance.totalVolumeTMP, 11f);
				continue;
			}
			if ((Object)(object)((TMP_Text)ownedText).font != (Object)(object)((TMP_Text)template).font)
			{
				((TMP_Text)ownedText).font = ((TMP_Text)template).font;
			}
			if ((Object)(object)((TMP_Text)ownedText).fontSharedMaterial != (Object)(object)((TMP_Text)template).fontSharedMaterial)
			{
				((TMP_Text)ownedText).fontSharedMaterial = ((TMP_Text)template).fontSharedMaterial;
			}
		}
	}

	private static void SyncHeaderStyle(TextMeshProUGUI target, TextMeshProUGUI source, float size)
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		TMP_FontAsset font = ((TMP_Text)source).font;
		if ((Object)(object)((TMP_Text)target).font != (Object)(object)font)
		{
			((TMP_Text)target).font = font;
		}
		Material val = (((Object)(object)font == (Object)(object)((TMP_Text)source).font) ? ((TMP_Text)source).fontSharedMaterial : (((Object)(object)font != (Object)null) ? ((TMP_Asset)font).material : null));
		if ((Object)(object)val != (Object)null && (Object)(object)((TMP_Text)target).fontSharedMaterial != (Object)(object)val)
		{
			((TMP_Text)target).fontSharedMaterial = val;
		}
		((TMP_Text)target).fontSize = size;
		((TMP_Text)target).enableAutoSizing = false;
		((TMP_Text)target).fontStyle = ((TMP_Text)source).fontStyle;
		((TMP_Text)target).fontWeight = ((TMP_Text)source).fontWeight;
		((TMP_Text)target).characterSpacing = ((TMP_Text)source).characterSpacing;
		((TMP_Text)target).wordSpacing = ((TMP_Text)source).wordSpacing;
		((TMP_Text)target).lineSpacing = ((TMP_Text)source).lineSpacing;
		((TMP_Text)target).paragraphSpacing = ((TMP_Text)source).paragraphSpacing;
		((TMP_Text)target).margin = ((TMP_Text)source).margin;
		((TMP_Text)target).enableKerning = ((TMP_Text)source).enableKerning;
		((TMP_Text)target).extraPadding = ((TMP_Text)source).extraPadding;
		((TMP_Text)target).alignment = (TextAlignmentOptions)514;
	}

	private void Remember(RectTransform rect)
	{
		foreach (RectState originalRect in originalRects)
		{
			if ((Object)(object)originalRect.Rect == (Object)(object)rect)
			{
				return;
			}
		}
		originalRects.Add(new RectState(rect));
	}

	private RectTransform Own(string name, Transform parent)
	{
		RectTransform val = Child(name, parent);
		ownedRoots.Add(((Component)val).gameObject);
		return val;
	}

	internal static RectTransform Child(string name, Transform parent)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected O, but got Unknown
		RectTransform val = (RectTransform)new GameObject("BLS_" + name, new Type[1] { typeof(RectTransform) })
		{
			layer = ((Component)parent).gameObject.layer
		}.transform;
		((Transform)val).SetParent(parent, false);
		return val;
	}

	private static Image AddImage(RectTransform rect, Color color, bool raycast)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Image obj = ((Component)rect).gameObject.AddComponent<Image>();
		((Graphic)obj).color = color;
		((Graphic)obj).raycastTarget = raycast;
		return obj;
	}

	private static void Line(RectTransform parent, string name, float x, float y, float width, float height, Color color)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		RectTransform rect = Child(name, (Transform)(object)parent);
		Center(rect, x, y, width, height);
		AddImage(rect, color, raycast: false);
	}

	private static void Center(RectTransform rect, float x, float y, float width, float height)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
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
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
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
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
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
			if (!((Object)(object)ownedRoot == (Object)null))
			{
				ownedRoot.SetActive(false);
				Object.Destroy((Object)(object)ownedRoot);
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
		if ((Object)(object)originalWaterImage != (Object)null)
		{
			((Behaviour)originalWaterImage).enabled = originalWaterImageEnabled;
		}
		if ((Object)(object)originalChemicalImage != (Object)null)
		{
			((Behaviour)originalChemicalImage).enabled = originalChemicalImageEnabled;
		}
		if ((Object)(object)slicedWaterSprite != (Object)null)
		{
			Object.Destroy((Object)(object)slicedWaterSprite);
		}
		if ((Object)(object)slicedChemicalSprite != (Object)null)
		{
			Object.Destroy((Object)(object)slicedChemicalSprite);
		}
		if ((Object)(object)template != (Object)null)
		{
			((Behaviour)template).enabled = originalTextEnabled;
		}
		latest = null;
		previousItem = null;
	}

	static ScannerPanel()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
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
