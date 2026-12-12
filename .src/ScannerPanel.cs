using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using Object = UnityEngine.Object;
using UnityEngine.Events;
using UnityEngine.UI;

namespace FancyLiquidScanner;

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

		/// <summary>"+12.00 mL/s" (live change, fades) or "M +1.20 mL" (memory comparison).</summary>
		internal TextMeshProUGUI Delta;

		/// <summary>True while Delta shows a live change that the ticker fades out.</summary>
		internal bool DeltaLive;

		internal Color DeltaColor;

		/// <summary>Second line of a crowded row: the colored suffix (extraction / tank / recipe hints).</summary>
		internal TextMeshProUGUI Detail;

		internal CustomUITooltipTrigger DetailTooltip;

		/// <summary>Plain volume text and the colored suffix behind it.</summary>
		internal string VolumeBase = string.Empty;

		internal string Suffix = string.Empty;

		/// <summary>True when name, change, volume and suffix do not fit one line: change and suffix move below.</summary>
		internal bool TwoLine;

		internal readonly RectTransform Root;

		internal readonly TextMeshProUGUI Name;

		internal readonly TextMeshProUGUI Volume;

		internal readonly TextMeshProUGUI Percent;

		/// <summary>Small category-colored square left of the percentage.</summary>
		internal readonly Image Square;

		internal readonly CustomUITooltipTrigger Tooltip;

		internal RowView(RectTransform root, TextMeshProUGUI name, TextMeshProUGUI volume, TextMeshProUGUI percent, Image square, CustomUITooltipTrigger tooltip)
		{
			Root = root;
			Name = name;
			Volume = volume;
			Percent = percent;
			Square = square;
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

		private readonly bool wrapping;

		private readonly TextOverflowModes overflow;

		private readonly bool richText;

		private readonly float fontSizeMin;

		private readonly float fontSizeMax;

		internal TextState(TextMeshProUGUI target)
		{
			text = target;
			fontSize = target.fontSize;
			autoSizing = target.enableAutoSizing;
			alignment = target.alignment;
			wrapping = target.enableWordWrapping;
			overflow = target.overflowMode;
			richText = target.richText;
			fontSizeMin = target.fontSizeMin;
			fontSizeMax = target.fontSizeMax;
		}

		internal void Restore()
		{
			if (!(text == null))
			{
				text.fontSize = fontSize;
				text.enableAutoSizing = autoSizing;
				text.alignment = alignment;
				text.enableWordWrapping = wrapping;
				text.overflowMode = overflow;
				text.richText = richText;
				text.fontSizeMin = fontSizeMin;
				text.fontSizeMax = fontSizeMax;
			}
		}
	}

	private static readonly Color ScreenColor;


	internal static readonly Color WaterColor;

	internal static readonly Color IngredientColor;

	internal static readonly Color OtherColor;

	internal static readonly Color PollutantColor;

	private const float DropWidth = 12f;

	private static readonly Color DropColor = new Color32(96, 176, 236, byte.MaxValue);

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


	private RectTransform screenLining;

	private RectTransform viewport;

	private RectTransform waterHeaderRoot;

	private RectTransform waterArt;

	private RectTransform chemicalArt;

	private Image originalWaterImage;

	private bool originalWaterImageEnabled;

	private Image originalChemicalImage;

	private bool originalChemicalImageEnabled;

	private Sprite slicedWaterSprite;

	private Sprite slicedChemicalSprite;

	private float viewHeight = 180f;

	private float viewWidth = 320f;

	private string layoutKey;

	private GameObject compositionRoot;

	private ScrollRect scroll;

	private TextMeshProUGUI emptyLabel;

	private TextMeshProUGUI waterHeading;

	private TextMeshProUGUI waterVolume;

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

	private static readonly ConfigEntry<int> fontSetting;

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

	private const float SlimLining = 8f;

	private const float SlimInset = 16f;

	private const float SlimTopBar = 44f;

	private RectTransform slimCasing;

	private RectTransform closeRect;

	private RectTransform gearRect;

	private SpectrumView spectrum;

	private readonly List<TextMeshProUGUI> groupHeaders = new List<TextMeshProUGUI>();

	/// <summary>Height of the spectrum block above the rows (0 when hidden).</summary>
	private float spectrumHeight;

	/// <summary>Total height of the row list including pin gap and group headers.</summary>
	private float listHeight;

	/// <summary>Height of the pinned rows above the divider (rows can be one or two lines).</summary>
	private float pinnedListHeight;

	private int groupCount;

	private RectTransform settingsPanel;

	private TextMeshProUGUI settingsTitle;

	private Toggle changesToggle;

	private TextMeshProUGUI changesLabel;

	private Toggle slowFadeToggle;

	private TextMeshProUGUI slowFadeLabel;

	private CanvasGroup slowFadeGroup;

	private TextMeshProUGUI heightTitle;

	private bool disposed;

	private static readonly ConfigEntry<bool> showChangesSetting;

	private static readonly ConfigEntry<bool> slowFadeSetting;



	private readonly ChangeTracker changes = new ChangeTracker();

	private RecipeResult recipes = RecipeResult.Empty;

	private Button memoryStore;

	private Button memoryRecall;

	private Button memoryClear;

	private TextMeshProUGUI memoryRecallLabel;

	private Image memoryRecallImage;

	private CustomUITooltipTrigger memoryRecallTooltip;

	private readonly List<RectTransform> memoryButtons = new List<RectTransform>();

	private Action onMemoryChanged;

	private bool ShowChanges => showChangesSetting.Value;

	private bool Comparing => ScannerMemory.Compare && ScannerMemory.HasValue;

	/// <summary>Rounded to whole screen pixels: fractional rows put thin strokes (the minus of "−1 uL")
	/// between two pixel rows, where the scaled canvas (0.75 at 1440x810) lost them.</summary>
	private float RowHeight => Mathf.Max(pixelUnit, SnapToPixel(22f * (float)FontSize / 13f * (float)RowSpacing / 100f));

	/// <summary>Canvas units per screen pixel (1 / scaleFactor); refreshed on every render.</summary>
	private float pixelUnit = 1f;

	private float SnapToPixel(float value)
	{
		// Up, never down: a text box even a little lower than its line is truncated to nothing by TMP.
		return Mathf.Ceil(value / pixelUnit - 0.01f) * pixelUnit;
	}

	// Compact header: title and fill level share one line, tested / labeled sit side by side below it.
	private const float TitleLineHeight = 24f;
	private const float TestLineHeight = 16f;

	/// <summary>Height of the tested / labeled columns: one line, or two when a column has to wrap.</summary>
	private float testBlockHeight = TestLineHeight;

	/// <summary>Distance from the screen top to the first spectrum line.</summary>
	private float TopBlock => 48f + testBlockHeight;

	/// <summary>Vertical center of the title line, in the coordinates of the title text's parent.</summary>
	private float headerLineY;

	// Chemical properties (euphoria, toxicity, ...): a wrapping flow of icon + text, as many per line as fit.
	private const float EffectLineHeight = 16f;
	private const float EffectLineGap = 2f;
	private const float EffectGap = 12f;
	private const float EffectIcon = 14f;
	private const float EffectWidth = 312f;
	private readonly List<(RectTransform Effect, RectTransform Icon, TextMeshProUGUI Text, float X, int Line, float TextWidth)> effectPlacements = new List<(RectTransform, RectTransform, TextMeshProUGUI, float, int, float)>();
	private float effectsHeight;
	private float effectsBottomY;
	private readonly List<Behaviour> disabledLayouts = new List<Behaviour>();
	private readonly HashSet<RectTransform> styledEffects = new HashSet<RectTransform>();

	private float HeaderHeight => SnapToPixel(Mathf.Round(14f * (float)FontSize / 13f));

	/// <summary>The original layout had a 24 px "Composition" heading above the rows; the spectrum replaced it.
	/// The shell is that much shorter, the row area keeps its size.</summary>
	private const float HeadingSaved = 24f;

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

	private string PinList => (chem != null) ? PinStore.Chemical : PinStore.Water;

	private int FontSize => fontSetting.Value;

	private int ShellHeight => Mathf.Clamp(shellHeightSetting.Value, 620, 1000);

	private int RowSpacing => Mathf.Clamp(spacingSetting.Value, 70, 150);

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
		PinStore.Save(PinList, pins);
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
		MoveText(val, -79f, 131f, 154f, TestLineHeight, 12f);
		MoveText(val2, 79f, 131f, 154f, TestLineHeight, 12f);
		CompactText(val, wrap: true);
		CompactText(val2, wrap: true);
		waterQualityText = new WaterQualityText(val, val2);
		if (chem != null)
		{
			MoveText(chem.productNameTMP, 0f, 205f, 200f, TitleLineHeight, 17f);
			MoveText(chem.totalVolumeTMP, 0f, 180f, 100f, TitleLineHeight, 12f);
			CompactText(chem.productNameTMP, wrap: false);
			CompactText(chem.totalVolumeTMP, wrap: false);
			chem.totalVolumeTMP.richText = true;
			MoveEffectGroup("chemPropertyGroup", -19.59265f, -197f);
			MoveEffectGroup("ChemPropertyTMP", -3.09265f, -197f);
			Transform effectGroup = vanillaPanel.Find("chemPropertyGroup");
			if (effectGroup != null)
			{
				// The vanilla group lays out two big cells per line; the flow in PositionEffects replaces it.
				foreach (Behaviour behaviour in effectGroup.GetComponents<Behaviour>())
				{
					if (behaviour is ILayoutController && behaviour.enabled)
					{
						behaviour.enabled = false;
						disabledLayouts.Add(behaviour);
					}
				}
			}
		}
		else
		{
			waterHeaderRoot = Own("WaterHeading", vanillaPanel);
			Center(waterHeaderRoot, 0f, 187f, 312f, TitleLineHeight);
			waterHeading = Text(waterHeaderRoot, "ItemName", 17f, AccentTextColor, TextAlignmentOptions.MidlineLeft);
			Center(waterHeading.rectTransform, 0f, 0f, 200f, TitleLineHeight);
			waterVolume = Text(waterHeaderRoot, "TotalVolume", 12f, BodyTextColor, TextAlignmentOptions.MidlineRight);
			waterVolume.richText = true;
			Center(waterVolume.rectTransform, 0f, 0f, 100f, TitleLineHeight);
		}
		RectTransform val3 = Own("Composition", vanillaPanel);
		compositionRoot = val3.gameObject;
		Center(val3, 0f, -24f, 320f, 222f);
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
		spectrum = new SpectrumView(val3, Text, TogglePin);
		BuildSettings();
		BuildMemoryButtons();
		compositionRoot.AddComponent<ScannerTicker>().Tick = FadeChanges;
		onMemoryChanged = delegate
		{
			if (IsAlive && latest != null)
			{
				layoutKey = null;
				Render(latest);
			}
		};
		ScannerMemory.Changed += onMemoryChanged;
		template.enabled = false;
	}

	/// <summary>MS / MR / MC next to the settings gear, like the memory keys of a pocket calculator.</summary>
	private void BuildMemoryButtons()
	{
		memoryStore = CreateSmallButton("MemoryStore", "MS", L10n.T("mem_store_tt"), out _, out _, out _);
		memoryRecall = CreateSmallButton("MemoryRecall", "MR", string.Empty, out memoryRecallLabel, out memoryRecallImage, out memoryRecallTooltip);
		memoryClear = CreateSmallButton("MemoryClear", "MC", L10n.T("mem_clear_tt"), out _, out _, out _);
		memoryStore.onClick.AddListener((UnityAction)delegate
		{
			if (latest != null)
			{
				GameItem item = (chem != null) ? chem.currentScannedItem : water?.currentWaterContainer;
				ScannerMemory.Store(latest, L10n.DisplayName(item));
			}
		});
		memoryRecall.onClick.AddListener((UnityAction)ScannerMemory.ToggleCompare);
		memoryClear.onClick.AddListener((UnityAction)ScannerMemory.Clear);
		// Right to left: MC sits next to the gear, MS is the outermost key.
		memoryButtons.Add((RectTransform)memoryClear.transform);
		memoryButtons.Add((RectTransform)memoryRecall.transform);
		memoryButtons.Add((RectTransform)memoryStore.transform);
		for (int i = 0; i < memoryButtons.Count; i++)
		{
			RectTransform rect = memoryButtons[i];
			rect.anchorMin = rect.anchorMax = new Vector2(1f, 1f);
			rect.pivot = new Vector2(1f, 1f);
			rect.sizeDelta = new Vector2(32f, 32f);
			rect.anchoredPosition = gearRect.anchoredPosition + new Vector2(-38f * (i + 1), 0f);
		}
		RefreshMemoryButtons();
	}

	private Button CreateSmallButton(string name, string label, string tooltip, out TextMeshProUGUI text, out Image image, out CustomUITooltipTrigger trigger)
	{
		RectTransform rect = Own(name, vanillaPanel);
		image = AddImage(rect, Color.white, raycast: true);
		image.sprite = MachineryStyle.ButtonNormal;
		image.type = Image.Type.Sliced;
		image.pixelsPerUnitMultiplier = 0.5f;
		Button button = rect.gameObject.AddComponent<Button>();
		button.targetGraphic = image;
		button.transition = Selectable.Transition.SpriteSwap;
		SpriteState spriteState = default(SpriteState);
		spriteState.highlightedSprite = MachineryStyle.ButtonHover;
		spriteState.pressedSprite = MachineryStyle.ButtonPressed;
		button.spriteState = spriteState;
		text = Text(rect, "Label", 12f, MachineryStyle.BUTTON_TEXT, TextAlignmentOptions.Center);
		text.text = label;
		text.overflowMode = TextOverflowModes.Overflow;
		Stretch(text.rectTransform);
		trigger = rect.gameObject.AddComponent<CustomUITooltipTrigger>();
		trigger.tooltipText = tooltip;
		return button;
	}

	private void RefreshMemoryButtons()
	{
		if (memoryRecall == null)
		{
			return;
		}
		bool has = ScannerMemory.HasValue;
		memoryRecall.interactable = has;
		memoryClear.interactable = has;
		memoryRecallLabel.color = Comparing ? new Color32(70, 140, 60, byte.MaxValue) : (has ? MachineryStyle.BUTTON_TEXT : new Color(MachineryStyle.BUTTON_TEXT.r, MachineryStyle.BUTTON_TEXT.g, MachineryStyle.BUTTON_TEXT.b, 0.4f));
		memoryRecallImage.color = Comparing ? new Color(0.85f, 1f, 0.8f) : Color.white;
		memoryRecallTooltip.tooltipText = has ? L10n.T(Comparing ? "mem_recall_on_tt" : "mem_recall_off_tt", ScannerMemory.Label, L10n.FormatVolume(ScannerMemory.TotalUl)) : L10n.T("mem_empty_tt");
	}

	/// <summary>Per frame: fade the live change labels; compare labels stay.</summary>
	private void FadeChanges()
	{
		if (!IsAlive)
		{
			return;
		}
		foreach (RowView row in rows)
		{
			if (!row.DeltaLive || row.Delta == null || !row.Root.gameObject.activeSelf)
			{
				continue;
			}
			changes.TryGet(row.Identifier, out _, out float alpha);
			Color color = row.DeltaColor;
			color.a *= alpha;
			row.Delta.color = color;
		}
	}

	private static string Signed(double ul)
	{
		long rounded = (long)Math.Round(Math.Abs(ul));
		return ((ul < 0.0) ? "−" : "+") + L10n.FormatVolume(rounded);
	}

	private ComponentRow ZeroRow(string id, long totalUl)
	{
		if (remembered.TryGetValue(id, out var known))
		{
			return new ComponentRow(id, known.Name, 0, known.RegistryIndex, totalUl);
		}
		List<Liquid> liquids = Liquid.Liquids;
		if (liquids != null)
		{
			for (int i = 0; i < liquids.Count; i++)
			{
				if (liquids[i] != null && liquids[i].identifier == id)
				{
					return new ComponentRow(id, L10n.LiquidName(liquids[i]), 0, i, totalUl);
				}
			}
		}
		return new ComponentRow(id, id, 0, int.MaxValue, totalUl);
	}

	/// <summary>Sets the row's delta label: memory comparison when MR is on, else the live change of the last scan.</summary>
	private void UpdateDelta(RowView row, ComponentRow data)
	{
		row.DeltaLive = false;
		string text = string.Empty;
		double value = 0.0;
		if (Comparing)
		{
			value = data.AmountUl - ScannerMemory.Amount(data.Identifier);
			if (Math.Round(value) != 0.0)
			{
				text = L10n.T("mem_delta", Signed(value));
			}
		}
		else if (ShowChanges && !spectrum.ReactionIds.Contains(data.Identifier) && changes.TryGet(data.Identifier, out var change, out _))
		{
			value = change.RatePerSecond;
			if (Math.Round(value) != 0.0)
			{
				text = L10n.T("change_rate", Signed(value));
				row.DeltaLive = true;
			}
		}
		row.Delta.gameObject.SetActive(text.Length > 0);
		row.Delta.richText = true;
		row.Delta.text = BoldSign(text);
		row.Delta.fontSize = Mathf.Max(9, FontSize - 2);
		row.DeltaColor = (value >= 0.0) ? (Color)new Color32(111, 191, 90, byte.MaxValue) : (Color)new Color32(224, 137, 106, byte.MaxValue);
		row.Delta.color = row.DeltaColor;
		if (row.DeltaLive)
		{
			FadeChanges();
		}
	}

	private string DeltaTooltip(ComponentRow row)
	{
		string text = string.Empty;
		if (changes.TryGet(row.Identifier, out var change, out _) && Math.Round(change.RatePerSecond) != 0.0)
		{
			text += "\n" + L10n.T("change_tt", Signed(change.RatePerSecond));
		}
		if (ScannerMemory.HasValue)
		{
			long stored = ScannerMemory.Amount(row.Identifier);
			text += "\n" + L10n.T("mem_row_tt", L10n.FormatVolume(stored), Signed(row.AmountUl - stored));
		}
		return text;
	}

	private string MemoryTotalSuffix(CompositionSnapshot snapshot)
	{
		return Comparing ? (" · " + BoldSign(L10n.T("mem_delta", Signed(snapshot.TotalUl - ScannerMemory.TotalUl)))) : string.Empty;
	}

	/// <summary>The minus is one thin stroke; bold keeps it visible at small sizes on the scaled canvas.</summary>
	private static string BoldSign(string text)
	{
		return text.Replace("−", "<b>−</b>");
	}

	/// <summary>Container capacity in uL, 0 when it has none (the fill level then shows the amount only).</summary>
	private static long Capacity(GameItem item)
	{
		if (item == null || !item.IsTag("LIQUID_CONTAINER_TAG"))
		{
			return 0L;
		}
		return item.ReadTagInt("LIQUID_CONTAINER_CAPACITY");
	}

	internal void Render(CompositionSnapshot snapshot)
	{
		if (!IsAlive || snapshot == null)
		{
			return;
		}
		latest = snapshot;
		Canvas rootCanvas = vanillaPanel.GetComponentInParent<Canvas>();
		rootCanvas = (rootCanvas != null) ? rootCanvas.rootCanvas : null;
		float unit = (rootCanvas != null && rootCanvas.scaleFactor > 0f) ? (1f / rootCanvas.scaleFactor) : 1f;
		if (!Mathf.Approximately(unit, pixelUnit))
		{
			pixelUnit = unit;
			layoutKey = null;
		}
		if (!pinsLoaded)
		{
			pinsLoaded = true;
			pins.Clear();
			pins.AddRange(PinStore.Load(PinList));
		}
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
		changes.Sample(val, snapshot, slowFadeSetting.Value);
		List<ComponentRow> list = new List<ComponentRow>(snapshot.Rows);
		tank = TankForecast.For(val);
		currentRows = snapshot.Rows;
		recipes = ScannerRecipes.Run(snapshot.Rows, ReadTemperature(val));
		RefreshMemoryButtons();
		// Rows that are gone but still explain something: a fading change ("−0.10 mL/s" of the last
		// drop of powder) or a stored memory amount the comparison shows as missing.
		List<string> extraIds = new List<string>();
		if (Comparing && ScannerMemory.Amounts != null)
		{
			extraIds.AddRange(ScannerMemory.Amounts.Keys);
		}
		else if (ShowChanges)
		{
			extraIds.AddRange(changes.ActiveIds);
		}
		foreach (string extraId in extraIds)
		{
			if (!list.Exists((ComponentRow r) => r.Identifier == extraId))
			{
				list.Add(ZeroRow(extraId, snapshot.TotalUl));
			}
		}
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
			list.Add(ZeroRow(id, snapshot.TotalUl));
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
			int kindOrder = KindRank(a.Kind).CompareTo(KindRank(b.Kind));
			if (kindOrder != 0)
			{
				return kindOrder;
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
			return (num12 == 0) ? a.RegistryIndex.CompareTo(b.RegistryIndex) : num12;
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
		heightTitle.text = L10n.T("shell_height");
		changesLabel.text = L10n.T("show_changes");
		changesToggle.SetIsOnWithoutNotify(ShowChanges);
		slowFadeLabel.text = L10n.T("slow_change_fade");
		slowFadeToggle.SetIsOnWithoutNotify(slowFadeSetting.Value);
		slowFadeToggle.interactable = ShowChanges;
		slowFadeGroup.alpha = ShowChanges ? 1f : 0.45f;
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
		emptyLabel.text = L10n.T("empty");
		emptyLabel.gameObject.SetActive(list.Count == 0);
		spectrum.SetTop(0f);
		spectrum.Render(snapshot, ReadTemperature(val), pins, recipes, Comparing ? ScannerMemory.Percentages() : null);
		spectrumHeight = spectrum.Height;
		while (rows.Count < list.Count)
		{
			rows.Add(CreateRow(rows.Count));
		}
		// Texts first: whether a row needs a second line decides the row positions below.
		for (int p = 0; p < list.Count; p++)
		{
			PrepareRowTexts(rows[p], list[p]);
		}
		float[] rowY = new float[list.Count];
		List<(ComponentKind Kind, float Y)> headers = new List<(ComponentKind, float)>();
		float listY = 0f;
		ComponentKind? lastKind = null;
		pinnedListHeight = 0f;
		for (int r = 0; r < list.Count; r++)
		{
			bool pinnedRow = r < pinnedCount;
			if (!pinnedRow && r == pinnedCount && pinnedCount > 0)
			{
				pinnedListHeight = listY;
				listY += SnapToPixel(6f);
			}
			if (!pinnedRow && list[r].Kind != lastKind)
			{
				headers.Add((list[r].Kind, listY));
				listY += HeaderHeight;
				lastKind = list[r].Kind;
			}
			rowY[r] = listY;
			listY += RowHeightOf(rows[r]);
		}
		listHeight = listY;
		groupCount = headers.Count;
		waterQualityText.Refresh(val, chem == null || val == null || !val.IsTag("CHEM_ITEM_TAG"));
		string fill = L10n.FormatFill(snapshot.TotalUl, Capacity(val)) + MemoryTotalSuffix(snapshot);
		if (chem != null)
		{
			chem.totalVolumeTMP.text = fill;
			if (chem.productNameTMP != null)
			{
				chem.productNameTMP.text = L10n.DisplayName(val);
			}
		}
		if (waterHeading != null)
		{
			waterHeading.text = L10n.DisplayName(val);
			waterVolume.text = fill;
		}
		testBlockHeight = MeasureTestBlock();
		if (testBlockHeight > TestLineHeight)
		{
			waterQualityText.Refresh(val, chem == null || val == null || !val.IsTag("CHEM_ITEM_TAG"), twoLines: true);
		}
		MeasureEffects();
		Layout(list.Count);
		if (chem != null)
		{
			PlaceHeader(chem.productNameTMP, chem.totalVolumeTMP);
		}
		else
		{
			PlaceHeader(waterHeading, waterVolume);
		}
		while (groupHeaders.Count < headers.Count)
		{
			TextMeshProUGUI groupHeader = Text(content, "GroupHeader" + groupHeaders.Count, 10f, BodyTextColor, TextAlignmentOptions.MidlineLeft);
			// The Japanese font's line is taller than HeaderHeight; with Ellipsis TMP would drop the whole line.
			groupHeader.overflowMode = TextOverflowModes.Overflow;
			groupHeaders.Add(groupHeader);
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
				TopLeft(rowView.Root, 0f, 0f - rowY[num6], viewWidth, RowHeightOf(rowView));
				rowView.Identifier = componentRow.Identifier;
				rowView.Pin.color = (flag ? ThemeColor : Color.Lerp(ScreenColor, BodyTextColor, 0.55f));
				rowView.Pin.Pinned = flag;
				rowView.Pin.SetVerticesDirty();
				rowView.PinTooltip.tooltipText = L10n.T(flag ? "unpin" : "pin");
				rowView.Percent.fontSize = FontSize + 1;
				TopLeft(rowView.Pin.rectTransform, 0f, 0f, 18f, RowHeight);
				// Category square; the spectrum above already shows the amounts.
				TopLeft(rowView.Square.rectTransform, viewWidth - PercentWidth - 8f, Mathf.Round((0f - (RowHeight - 6f)) * 0.5f), 6f, 6f);
				rowView.Square.color = KindColor(componentRow.Kind);
				TopLeft(rowView.Percent.rectTransform, viewWidth - PercentWidth, 0f, PercentWidth, RowHeight);
				if (componentRow.Evaporative)
				{
					rowView.DropTooltip.tooltipText = L10n.T("evap_tooltip", componentRow.Name, L10n.FormatVolume(evaporativeUl), evapState);
				}
				LayoutRowLabel(rowView);
				rowView.Percent.text = componentRow.PercentText;
				rowView.Tooltip.tooltipText = L10n.T("component_tooltip", componentRow.Name, componentRow.VolumeText, componentRow.PercentText) + "\n" + L10n.T("amount_exact", componentRow.AmountUl) + (componentRow.Evaporative ? ("\n" + L10n.T("evap_row_hint")) : string.Empty) + DeltaTooltip(componentRow) + TankTooltip(componentRow) + ExtractionTooltip(componentRow) + recipes.Tooltip(componentRow.Identifier);
				rowView.VolumeTooltip.tooltipText = rowView.Tooltip.tooltipText;
				rowView.PercentTooltip.tooltipText = rowView.Tooltip.tooltipText;
				rowView.DetailTooltip.tooltipText = rowView.Tooltip.tooltipText;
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

	private const float SettingsWidth = 220f;

	private const float SettingsHeight = 432f;

	/// <summary>
	/// Gear button and the settings panel docked next to the casing:
	/// font size, row spacing, shell height (auto / fixed), live changes (on / slow fade).
	/// </summary>
	private void BuildSettings()
	{
		RectTransform close = vanillaPanel.Find("CloseButton") as RectTransform;
		if (close != null)
		{
			Remember(close);
		}
		closeRect = close;
		gearRect = Own("SettingsButton", vanillaPanel);
		gearRect.anchorMin = gearRect.anchorMax = new Vector2(1f, 1f);
		gearRect.pivot = new Vector2(1f, 1f);
		gearRect.sizeDelta = new Vector2(32f, 32f);
		gearRect.anchoredPosition = (close != null) ? (close.anchoredPosition + new Vector2(-40f, 0f)) : new Vector2(-78f, -26f);
		Image gearImage = AddImage(gearRect, Color.white, raycast: true);
		gearImage.sprite = MachineryStyle.ButtonNormal;
		gearImage.type = Image.Type.Sliced;
		gearImage.pixelsPerUnitMultiplier = 0.5f;
		Button gearButton = gearRect.gameObject.AddComponent<Button>();
		gearButton.targetGraphic = gearImage;
		gearButton.transition = Selectable.Transition.SpriteSwap;
		SpriteState spriteState = default(SpriteState);
		spriteState.highlightedSprite = MachineryStyle.ButtonHover;
		spriteState.pressedSprite = MachineryStyle.ButtonPressed;
		gearButton.spriteState = spriteState;
		RectTransform gear = Child("Gear", gearRect);
		Center(gear, 0f, 0f, 21f, 21f);
		ScannerGearGraphic gearGraphic = gear.gameObject.AddComponent<ScannerGearGraphic>();
		gearGraphic.color = new Color32(100, 52, 59, byte.MaxValue);
		gearGraphic.raycastTarget = false;
		gearRect.gameObject.AddComponent<CustomUITooltipTrigger>().tooltipText = L10n.T("settings_title");

		settingsPanel = Own("SettingsPanel", vanillaPanel);
		settingsPanel.anchorMin = settingsPanel.anchorMax = new Vector2(1f, 1f);
		settingsPanel.pivot = new Vector2(0f, 1f);
		settingsPanel.sizeDelta = new Vector2(SettingsWidth, SettingsHeight);
		RectTransform casing = Child("NativeCasing", settingsPanel);
		Center(casing, 0f, 0f, SettingsWidth + 32f, SettingsHeight + 32f);
		casing.anchorMin = casing.anchorMax = new Vector2(0.5f, 0.5f);
		if (water != null)
		{
			PixelPanelGraphic waterCasing = casing.gameObject.AddComponent<PixelPanelGraphic>();
			waterCasing.RoundedRadius = 54f;
			waterCasing.color = new Color32(103, 167, 165, byte.MaxValue);
			waterCasing.BorderColor = new Color32(57, 119, 117, byte.MaxValue);
			waterCasing.raycastTarget = true;
		}
		else
		{
			SettingsCasingGraphic chemCasing = casing.gameObject.AddComponent<SettingsCasingGraphic>();
			chemCasing.Source = originalChemicalImage.sprite;
			chemCasing.color = Color.white;
			chemCasing.raycastTarget = true;
		}
		RectTransform settingsScreen = Child("SettingsScreen", settingsPanel);
		Stretch(settingsScreen);
		PixelPanelGraphic screenGraphic = settingsScreen.gameObject.AddComponent<PixelPanelGraphic>();
		screenGraphic.RoundedRadius = 38f;
		screenGraphic.color = ScreenColor;
		screenGraphic.BorderColor = ScreenColor;
		screenGraphic.raycastTarget = true;
		settingsTitle = Text(settingsPanel, "Title", 16f, ThemeColor, TextAlignmentOptions.MidlineLeft);
		TopLeft(settingsTitle.rectTransform, 18f, -12f, 150f, 30f);
		RectTransform closeSettings = Child("Close", settingsPanel);
		TopLeft(closeSettings, 177f, -12f, 28f, 28f);
		Image closeImage = AddImage(closeSettings, Color.white, raycast: true);
		Image vanillaCloseImage = (close != null) ? close.GetComponent<Image>() : null;
		Button vanillaClose = (close != null) ? close.GetComponent<Button>() : null;
		closeImage.sprite = (vanillaCloseImage != null) ? vanillaCloseImage.sprite : RenderHandler.LoadFromAtlas("Window/elements_outer", "border_top_button_x");
		closeImage.preserveAspect = true;
		Button closeButton = closeSettings.gameObject.AddComponent<Button>();
		closeButton.targetGraphic = closeImage;
		if (vanillaClose != null)
		{
			closeButton.transition = vanillaClose.transition;
			closeButton.spriteState = vanillaClose.spriteState;
			closeButton.colors = vanillaClose.colors;
		}
		RectTransform divider = Child("Divider", settingsPanel);
		TopLeft(divider, 16f, -50f, 188f, 1f);
		AddImage(divider, ThemeColor, raycast: false);
		closeButton.onClick.AddListener((UnityAction)delegate
		{
			settingsPanel.gameObject.SetActive(false);
		});
		gearButton.onClick.AddListener((UnityAction)delegate
		{
			settingsPanel.gameObject.SetActive(!settingsPanel.gameObject.activeSelf);
			settingsPanel.SetAsLastSibling();
		});

		// Font size and row spacing: label, then [-] value [+].
		fontLabel = Text(settingsPanel, "FontLabel", 13f, BodyTextColor, TextAlignmentOptions.MidlineLeft);
		TopLeft(fontLabel.rectTransform, 16f, -60f, 188f, 28f);
		fontMinus = CreateStepButton("FontMinus", 16f, -94f, () => fontSetting.Set(Mathf.Clamp(FontSize - 1, 10, 18)), "−");
		fontPlus = CreateStepButton("FontPlus", 108f, -94f, () => fontSetting.Set(Mathf.Clamp(FontSize + 1, 10, 18)), "+");
		fontValue = Text(settingsPanel, "FontValue", 16f, ThemeColor, TextAlignmentOptions.Center);
		TopLeft(fontValue.rectTransform, 44f, -90f, 60f, 32f);
		spacingLabel = Text(settingsPanel, "SpacingLabel", 13f, BodyTextColor, TextAlignmentOptions.MidlineLeft);
		TopLeft(spacingLabel.rectTransform, 16f, -130f, 188f, 28f);
		spacingMinus = CreateStepButton("SpacingMinus", 16f, -164f, () => spacingSetting.Set(Mathf.Clamp(RowSpacing - 10, 70, 150)), "−");
		spacingPlus = CreateStepButton("SpacingPlus", 108f, -164f, () => spacingSetting.Set(Mathf.Clamp(RowSpacing + 10, 70, 150)), "+");
		spacingValue = Text(settingsPanel, "SpacingValue", 16f, ThemeColor, TextAlignmentOptions.Center);
		TopLeft(spacingValue.rectTransform, 44f, -160f, 60f, 32f);

		// Shell height: auto / fixed, then [-] input [+] for the fixed height.
		heightTitle = Text(settingsPanel, "HeightTitle", 13f, BodyTextColor, TextAlignmentOptions.MidlineLeft);
		TopLeft(heightTitle.rectTransform, 16f, -200f, 188f, 28f);
		heightModeToggle = CreateToggle("HeightMode", -230f, out heightModeLabel);
		heightModeToggle.SetIsOnWithoutNotify(fixedHeightSetting.Value);
		heightModeToggle.onValueChanged.AddListener((UnityAction<bool>)delegate(bool value)
		{
			fixedHeightSetting.Set(value);
			RefreshHeight();
		});
		RectTransform heightControls = Child("HeightControls", settingsPanel);
		Stretch(heightControls);
		heightControlsGroup = heightControls.gameObject.AddComponent<CanvasGroup>();
		heightMinus = CreateStepButton("HeightMinus", 16f, -272f, () => SetHeight((ShellHeight - 1) / 10 * 10), "−");
		heightPlus = CreateStepButton("HeightPlus", 108f, -272f, () => SetHeight((ShellHeight / 10 + 1) * 10), "+");
		heightMinus.transform.SetParent(heightControls, false);
		heightPlus.transform.SetParent(heightControls, false);
		RectTransform inputRect = Child("HeightInput", heightControls);
		TopLeft(inputRect, 44f, -268f, 60f, 32f);
		Image inputImage = AddImage(inputRect, new Color(0f, 0f, 0f, 0.08f), raycast: true);
		TextMeshProUGUI inputText = Text(inputRect, "Value", 16f, ThemeColor, TextAlignmentOptions.Center);
		Stretch(inputText.rectTransform);
		heightInput = inputRect.gameObject.AddComponent<TMP_InputField>();
		heightInput.targetGraphic = inputImage;
		heightInput.textViewport = inputRect;
		heightInput.textComponent = inputText;
		heightInput.contentType = TMP_InputField.ContentType.IntegerNumber;
		heightInput.characterLimit = 4;
		heightInput.onEndEdit.AddListener((UnityAction<string>)delegate(string value)
		{
			if (int.TryParse(value, out int result))
			{
				SetHeight(result);
			}
			heightInput.SetTextWithoutNotify(ShellHeight.ToString());
		});

		// Live changes per second: on / off, then slow fade or "until the next scan".
		RectTransform changesDivider = Child("ChangesDivider", settingsPanel);
		TopLeft(changesDivider, 16f, -316f, 188f, 1f);
		AddImage(changesDivider, Color.Lerp(ScreenColor, ThemeColor, 0.4f), raycast: false);
		changesToggle = CreateToggle("ShowChanges", -326f, out changesLabel);
		changesToggle.gameObject.AddComponent<CustomUITooltipTrigger>().tooltipText = L10n.T("show_changes_tt");
		changesToggle.onValueChanged.AddListener((UnityAction<bool>)delegate(bool value)
		{
			showChangesSetting.Set(value);
			RefreshHeight();
		});
		slowFadeToggle = CreateToggle("SlowFade", -362f, out slowFadeLabel);
		slowFadeToggle.gameObject.AddComponent<CustomUITooltipTrigger>().tooltipText = L10n.T("slow_change_fade_tt");
		slowFadeGroup = slowFadeToggle.gameObject.AddComponent<CanvasGroup>();
		slowFadeToggle.onValueChanged.AddListener((UnityAction<bool>)delegate(bool value)
		{
			slowFadeSetting.Set(value);
		});
		settingsPanel.SetAsLastSibling();
		settingsPanel.gameObject.SetActive(false);
	}

	/// <summary>Radio-style toggle with a label, full settings width, 32 px high.</summary>
	private Toggle CreateToggle(string name, float y, out TextMeshProUGUI label)
	{
		RectTransform root = Child(name, settingsPanel);
		TopLeft(root, 16f, y, 188f, 32f);
		AddImage(root, Color.clear, raycast: true);
		Toggle toggle = root.gameObject.AddComponent<Toggle>();
		RectTransform box = Child("Box", root);
		TopLeft(box, 0f, -6f, 20f, 20f);
		Image boxImage = AddImage(box, Color.white, raycast: false);
		boxImage.sprite = MachineryStyle.RadioOff;
		boxImage.preserveAspect = true;
		RectTransform check = Child("Check", box);
		Stretch(check);
		Image checkImage = AddImage(check, Color.white, raycast: false);
		checkImage.sprite = MachineryStyle.RadioOn;
		checkImage.preserveAspect = true;
		toggle.targetGraphic = boxImage;
		toggle.graphic = checkImage;
		toggle.transition = Selectable.Transition.SpriteSwap;
		SpriteState spriteState = default(SpriteState);
		spriteState.highlightedSprite = MachineryStyle.RadioOffHover;
		spriteState.pressedSprite = MachineryStyle.RadioPressed;
		toggle.spriteState = spriteState;
		label = Text(root, "Label", 13f, BodyTextColor, TextAlignmentOptions.MidlineLeft);
		TopLeft(label.rectTransform, 28f, 0f, 160f, 32f);
		return toggle;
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

	/// <summary>Small [-] / [+] button; the setting change re-renders the panel.</summary>
	private Button CreateStepButton(string name, float x, float y, Action change, string symbol)
	{
		RectTransform rect = Child(name, settingsPanel);
		TopLeft(rect, x, y, 24f, 24f);
		Image image = AddImage(rect, Color.white, raycast: true);
		image.sprite = MachineryStyle.ButtonNormal;
		image.type = Image.Type.Sliced;
		image.pixelsPerUnitMultiplier = 0.5f;
		Button button = rect.gameObject.AddComponent<Button>();
		button.targetGraphic = image;
		button.transition = Selectable.Transition.SpriteSwap;
		SpriteState spriteState = default(SpriteState);
		spriteState.highlightedSprite = MachineryStyle.ButtonHover;
		spriteState.pressedSprite = MachineryStyle.ButtonPressed;
		button.spriteState = spriteState;
		TextMeshProUGUI label = Text(rect, "Label", 18f, MachineryStyle.BUTTON_TEXT, TextAlignmentOptions.Center);
		label.text = symbol;
		Center(label.rectTransform, 0f, 0f, 24f, 40f);
		label.overflowMode = TextOverflowModes.Overflow;
		button.onClick.AddListener((UnityAction)delegate
		{
			change();
			layoutKey = null;
			if (latest != null)
			{
				Render(latest);
			}
		});
		return button;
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

	private void Layout(int rowCount)
	{
		bool hasBottomAction = HasBottomAction;
		bool flag = chem != null && effectsHeight > 0f;
		float num = (hasBottomAction ? 0f : 70f);
		// Room the old header used and the compact one does not: tested / labeled in one or two lines
		// instead of three, the fill level on the title line.
		float headerSaved = 145f - TopBlock;
		// Space between the screen bottom and the rows: margin, and the property flow with its divider.
		float bottomBlock = (flag ? (effectsHeight + 15f) : 6f);
		float screenBottomInset = (hasBottomAction ? 114f : 69f);
		string text = fixedHeightSetting.Value + "|" + ShellHeight + "|" + hasBottomAction + "|" + effectsHeight + "|" + testBlockHeight + "|" + FontSize + "|" + RowSpacing + "|" + pinnedCount + "|" + rowCount + "|" + template.font.GetInstanceID() + "|" + spectrumHeight + "|" + listHeight + "|" + pinnedListHeight;
		if (layoutKey == text)
		{
			return;
		}
		layoutKey = text;
		float num4 = ((water != null) ? 620f : 560f);
		float num5 = ((water != null) ? 804f : 744f) + spectrumHeight;
		float num6 = 220f;
		float num7 = Mathf.Clamp(listHeight, 2f * RowHeight, 6f * RowHeight + (float)groupCount * HeaderHeight + ((pinnedCount > 0) ? 6f : 0f));
		float num8 = ((chem != null) ? (num7 + 125f + screenBottomInset + TopBlock + spectrumHeight + bottomBlock) : (549f + num7 - num + spectrumHeight - HeadingSaved - headerSaved));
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
		viewHeight = (num9 - 549f + num) - spectrumHeight + HeadingSaved + headerSaved;
		if (chem != null)
		{
			Center(screen, 0f, 1f - num * 0.5f + 6f, 348f, 450f + num + num10);
			LayoutScreenSurround();
			float top = 232f + num10 * 0.5f;
			float screenBottom = (0f - num9) * 0.5f + screenBottomInset;
			LayoutHeader(top, 344f);
			headerLineY = top - 25f;
			Center((RectTransform)compositionRoot.transform, 0f, top - TopBlock - 111f, 320f, 222f);
			effectsBottomY = screenBottom + 6f;
			((Component)screen.Find("BLS_EffectDivider")).gameObject.SetActive(flag);
			PositionLineAbs("EffectDivider", effectsBottomY + effectsHeight + 5f, 344f);
			viewHeight = top - TopBlock - spectrumHeight - (screenBottom + bottomBlock);
		}
		if (water != null && hasBottomAction)
		{
			float num17 = num9 * 0.5f - 365f;
			float num18 = (0f - num9) * 0.5f + 114f;
			viewHeight = Mathf.Max(0f, num17 - num18 - 18f - spectrumHeight + HeadingSaved + headerSaved);
		}
		float num20 = ((pinnedCount > 0 && pinnedCount < rowCount) ? 6f : 0f);
		viewHeight = Mathf.Max(viewHeight, Mathf.Min(listHeight, 2f * RowHeight));
		bool flag3 = listHeight > viewHeight + 0.5f;
		viewWidth = 320f - (flag3 ? 14f : 0f);
		pinnedViewport.gameObject.SetActive(false);
		pinDivider.SetParent(content, false);
		pinDivider.gameObject.SetActive(num20 > 0f);
		TopLeft(pinDivider, 18f, 0f - pinnedListHeight - 2f, viewWidth - 18f, 1f);
		TopLeft(viewport, 0f, 0f - spectrumHeight, viewWidth, viewHeight);
		TopLeft((RectTransform)scroll.verticalScrollbar.transform, 314f, 0f - spectrumHeight, 6f, viewHeight);
		scroll.verticalScrollbar.gameObject.SetActive(flag3);
		foreach (RowView row in rows)
		{
			row.Root.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, viewWidth);
		}
		if (!flag3)
		{
			scroll.StopMovement();
			content.anchoredPosition = Vector2.zero;
		}
		if (water != null)
		{
			float num21 = spectrumHeight + viewHeight + 2f;
			float num22 = 127f - headerSaved + num21 + 8f;
			float num23 = num9 * 0.5f - num6;
			vanillaPanel.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, num9);
			float num24 = (hasBottomAction ? 0f : (-21f));
			float num25 = (hasBottomAction ? 0f : 6f);
			waterArt.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, num9 + num24 - num25);
			waterArt.anchoredPosition = new Vector2(0f, (0f - num24 - num25) * 0.5f);
			float num26 = (hasBottomAction ? 10f : 0f);
			Center(screen, 0f, num23 - num22 * 0.5f + 6f + num26 * 0.5f, 336f, num22 + 36f - num26);
			LayoutScreenSurround();
			float waterTop = num23 + 24f;
			LayoutHeader(waterTop, 332f);
			Center(waterHeaderRoot, 0f, waterTop - 25f, 312f, TitleLineHeight);
			headerLineY = 0f;
			Center((RectTransform)compositionRoot.transform, 0f, waterTop - TopBlock - num21 * 0.5f, 320f, num21);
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
	}

	private void LayoutScreenSurround()
	{
		screenLining.gameObject.SetActive(true);
		bool hasBottomAction = HasBottomAction;
		PixelPanelGraphic lining = screenLining.GetComponent<PixelPanelGraphic>();
		if (lining.RoundedRadius != 40f)
		{
			lining.RoundedRadius = 40f;
			lining.SetVerticesDirty();
		}
		float side = SlimLining * 2f;
		Center(screenLining, screen.anchoredPosition.x, screen.anchoredPosition.y - (hasBottomAction ? 6f : 0f), screen.sizeDelta.x + side, screen.sizeDelta.y + (hasBottomAction ? 64f : side));
		if (hasBottomAction)
		{
			float num = screen.anchoredPosition.y + screen.sizeDelta.y * 0.5f + SlimLining;
			Rect rect = vanillaPanel.rect;
			float num2 = (0f - rect.height) * 0.5f + 34f;
			Center(screenLining, 0f, (num + num2) * 0.5f, screen.sizeDelta.x + side, num - num2);
		}
		LayoutCasing();
	}

	/// <summary>
	/// The stretched device sprite stays hidden; the screen sits in the same thin casing the settings panel
	/// uses (sprite-cut for the chemical scanner, teal pixel panel for the water scanner). Close, settings and
	/// memory buttons sit on the casing's top bar; the settings panel docks next to the casing.
	/// </summary>
	private void LayoutCasing()
	{
		RectTransform art = ((waterArt != null) ? waterArt : chemicalArt);
		if (art != null)
		{
			art.gameObject.SetActive(false);
		}
		slimCasing.gameObject.SetActive(true);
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
			x -= gearRect.rect.width + 6f;
		}
		foreach (RectTransform memoryButton in memoryButtons)
		{
			PlaceTopRight(memoryButton, x, buttonY);
			x -= memoryButton.rect.width + 4f;
		}
		if (settingsPanel != null)
		{
			Rect panelRect = vanillaPanel.rect;
			float sx = right + 12f - panelRect.width * 0.5f;
			float sy = top - panelRect.height * 0.5f;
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

	/// <summary>Places a screen divider at a panel y (the screen's own center may be anywhere).</summary>
	private void PositionLineAbs(string name, float panelY, float width)
	{
		PositionLine(name, 0f, panelY - screen.anchoredPosition.y, width, 2f);
	}

	/// <summary>Dividers and the tested / labeled columns below the title line; top = screen top in panel coordinates.</summary>
	private void LayoutHeader(float top, float lineWidth)
	{
		PositionLineAbs("TitleDivider", top - 41f, lineWidth);
		PositionLineAbs("TestDivider", top - 45f - testBlockHeight, lineWidth);
		TextMeshProUGUI tested = (chem != null) ? chem.testedTMP : water.testedTMP;
		TextMeshProUGUI labeled = (chem != null) ? chem.labelTMP : water.labelTMP;
		float y = top - 43f - testBlockHeight * 0.5f;
		Center(tested.rectTransform, -79f, y, 150f, testBlockHeight);
		Center(labeled.rectTransform, 79f, y, 150f, testBlockHeight);
		tested.alignment = TextAlignmentOptions.Center;
		labeled.alignment = TextAlignmentOptions.Center;
	}

	/// <summary>Title left, fill level right on one line; the title gets what the fill level leaves.</summary>
	private void PlaceHeader(TextMeshProUGUI title, TextMeshProUGUI volume)
	{
		if (title == null || volume == null)
		{
			return;
		}
		float volumeWidth = Mathf.Min(170f, volume.GetPreferredValues(volume.text, 999f, TitleLineHeight).x + 2f);
		float titleWidth = 312f - volumeWidth - 8f;
		Center(volume.rectTransform, 156f - volumeWidth * 0.5f, headerLineY, volumeWidth, TitleLineHeight);
		Center(title.rectTransform, -156f + titleWidth * 0.5f, headerLineY, titleWidth, TitleLineHeight);
		title.alignment = TextAlignmentOptions.MidlineLeft;
		// A long custom name from the labeler shrinks a little before it is cut.
		title.enableAutoSizing = true;
		title.fontSizeMax = 17f;
		title.fontSizeMin = 12f;
		volume.alignment = TextAlignmentOptions.MidlineRight;
	}

	/// <summary>One line if both columns fit unwrapped, else two.</summary>
	private float MeasureTestBlock()
	{
		TextMeshProUGUI tested = (chem != null) ? chem.testedTMP : water.testedTMP;
		TextMeshProUGUI labeled = (chem != null) ? chem.labelTMP : water.labelTMP;
		bool fits = Fits(tested) && Fits(labeled);
		return fits ? TestLineHeight : 34f;
	}

	private static bool Fits(TextMeshProUGUI text)
	{
		return text == null || string.IsNullOrEmpty(text.text) || text.GetPreferredValues(text.text, 9999f, 99f).x <= 148f;
	}

	/// <summary>
	/// Lays the active chemical properties out as a wrapping flow (icon + text, as wide as the text),
	/// so one property costs one 16 px line and any number of them still fits. Sets <see cref="effectsHeight"/>;
	/// <see cref="PositionEffects"/> places them once the layout knows where the screen ends.
	/// </summary>
	private void MeasureEffects()
	{
		effectPlacements.Clear();
		effectsHeight = 0f;
		if (chem == null)
		{
			return;
		}
		RectTransform group = vanillaPanel.Find("chemPropertyGroup") as RectTransform;
		if (group == null || !group.gameObject.activeSelf)
		{
			return;
		}
		float x = 0f;
		int line = 0;
		foreach (Transform child in (Transform)group)
		{
			RectTransform effect = child as RectTransform;
			if (effect == null || !effect.gameObject.activeSelf)
			{
				continue;
			}
			ChemScannerEffect component = effect.GetComponent<ChemScannerEffect>();
			TextMeshProUGUI text = (component != null) ? component.effectTMP : effect.GetComponentInChildren<TextMeshProUGUI>(true);
			RectTransform icon = null;
			foreach (Transform part in (Transform)effect)
			{
				if (part is RectTransform partRect && (text == null || partRect != text.rectTransform))
				{
					icon = partRect;
					break;
				}
			}
			if (styledEffects.Add(effect))
			{
				Remember(effect);
				if (icon != null)
				{
					Remember(icon);
				}
				if (text != null)
				{
					Remember(text.rectTransform);
					originalTextStyles.Add(new TextState(text));
				}
			}
			float textWidth = 0f;
			if (text != null)
			{
				text.enableAutoSizing = false;
				text.fontSize = 11f;
				text.enableWordWrapping = false;
				text.overflowMode = TextOverflowModes.Ellipsis;
				text.alignment = TextAlignmentOptions.MidlineLeft;
				textWidth = Mathf.Ceil(text.GetPreferredValues(text.text ?? string.Empty, 9999f, EffectLineHeight).x) + 2f;
			}
			float width = Mathf.Min(EffectWidth, EffectIcon + 4f + textWidth);
			if (x > 0f && x + width > EffectWidth)
			{
				line++;
				x = 0f;
			}
			effectPlacements.Add((effect, icon, text, x, line, Mathf.Min(textWidth, EffectWidth - EffectIcon - 4f)));
			x += width + EffectGap;
		}
		if (effectPlacements.Count > 0)
		{
			effectsHeight = (float)(line + 1) * EffectLineHeight + (float)line * EffectLineGap;
		}
	}

	private void PositionEffects()
	{
		if (chem == null || effectPlacements.Count == 0)
		{
			return;
		}
		RectTransform group = vanillaPanel.Find("chemPropertyGroup") as RectTransform;
		if (group == null)
		{
			return;
		}
		// Each line is centered; the last item of a line tells its width.
		Dictionary<int, float> lineWidths = new Dictionary<int, float>();
		foreach (var placement in effectPlacements)
		{
			lineWidths[placement.Line] = placement.X + EffectIcon + 4f + placement.TextWidth;
		}
		Center(group, 0f, effectsBottomY + effectsHeight * 0.5f, EffectWidth, effectsHeight);
		foreach (var placement in effectPlacements)
		{
			float lineOffset = Mathf.Round((EffectWidth - lineWidths[placement.Line]) * 0.5f);
			TopLeft(placement.Effect, lineOffset + placement.X, 0f - (float)placement.Line * (EffectLineHeight + EffectLineGap), EffectIcon + 4f + placement.TextWidth, EffectLineHeight);
			if (placement.Icon != null)
			{
				LeftMiddle(placement.Icon, 0f, EffectIcon, EffectIcon);
			}
			if (placement.Text != null)
			{
				LeftMiddle(placement.Text.rectTransform, EffectIcon + 4f, placement.TextWidth, EffectLineHeight);
			}
		}
	}

	private static void LeftMiddle(RectTransform rect, float x, float width, float height)
	{
		Vector2 anchor = new Vector2(0f, 0.5f);
		rect.anchorMin = anchor;
		rect.anchorMax = anchor;
		rect.pivot = anchor;
		rect.anchoredPosition = new Vector2(x, 0f);
		rect.sizeDelta = new Vector2(width, height);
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
		TopLeft(val2.rectTransform, 18f, 0f, 160f, RowHeight);
		TextMeshProUGUI val3 = Text(val, "Volume", 13f, BodyTextColor, TextAlignmentOptions.MidlineRight);
		val3.richText = true; // tank / extraction / recipe suffixes are colored
		TopLeft(val3.rectTransform, 180f, 0f, 60f, RowHeight);
		RectTransform squareRect = Child("Square", val);
		TopLeft(squareRect, viewWidth - PercentWidth - 8f, -8f, 6f, 6f);
		Image square = AddImage(squareRect, OtherColor, raycast: false);
		TextMeshProUGUI val5 = Text(val, "Percent", 14f, BodyTextColor, TextAlignmentOptions.MidlineRight);
		TopLeft(val5.rectTransform, viewWidth - PercentWidth, -1f, PercentWidth, 28f);
		RowView row = new RowView(val, val2, val3, val5, square, tooltip);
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
		row.Delta = Text(val, "Delta", 11f, BodyTextColor, TextAlignmentOptions.MidlineRight);
		row.Delta.overflowMode = TextOverflowModes.Overflow;
		row.Delta.gameObject.SetActive(false);
		row.Detail = Text(val, "Detail", 11f, BodyTextColor, TextAlignmentOptions.MidlineRight);
		row.Detail.richText = true;
		row.Detail.raycastTarget = true;
		row.DetailTooltip = row.Detail.gameObject.AddComponent<CustomUITooltipTrigger>();
		row.Detail.gameObject.SetActive(false);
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
		if (row == null || (tank != null && tank.FishCount > 0) || spectrum.ReactionIds.Contains(row.Identifier))
		{
			// A running reaction card shows the capacity with exact numbers already.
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
		return TankSuffix(row) + ExtractionSuffix(row) + recipes.Suffix(row.Identifier, TankCleanColor, TankWarnColor);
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

	private static float DeltaWidth(RowView row)
	{
		if (row.Delta == null || !row.Delta.gameObject.activeSelf || string.IsNullOrEmpty(row.Delta.text))
		{
			return 0f;
		}
		return Mathf.Ceil(row.Delta.GetPreferredValues(row.Delta.text).x) + 2f;
	}

	/// <summary>Height of the second line of a crowded row.</summary>
	private float DetailHeight => Mathf.Round(15f * (float)FontSize / 13f);

	private float RowHeightOf(RowView row)
	{
		return SnapToPixel(RowHeight + (row.TwoLine ? DetailHeight : 0f));
	}

	/// <summary>
	/// Sets name, volume, change and suffix of a row and decides whether it needs a second line.
	/// Runs before the rows are positioned; the decision uses the narrow width (with scrollbar) so it cannot flip-flop.
	/// </summary>
	private void PrepareRowTexts(RowView row, ComponentRow data)
	{
		// UpdateDelta fades every live row by its id: a row created for a component the reaction just made
		// must not reach it with a null id (or a reused row with the previous scan's id).
		row.Identifier = data.Identifier;
		row.Name.text = data.Name;
		row.Name.fontSize = FontSize;
		row.Name.enableAutoSizing = true;
		row.Name.fontSizeMax = FontSize;
		row.Name.fontSizeMin = Mathf.Max(9, FontSize - 4);
		row.VolumeBase = data.VolumeText;
		row.Suffix = RowSuffix(data).Trim();
		row.Volume.fontSize = Mathf.Max(9, FontSize - 2);
		row.Volume.color = Color.Lerp(BodyTextColor, ScreenColor, 0.35f);
		row.Volume.alignment = TextAlignmentOptions.MidlineRight;
		row.Detail.fontSize = Mathf.Max(9, FontSize - 3);
		row.Detail.color = row.Volume.color;
		UpdateDelta(row, data);
		row.Drop.gameObject.SetActive(data.Evaporative);
		row.TwoLine = false;
		row.Volume.text = OneLineVolume(row);
		if (row.Suffix.Length == 0 && DeltaWidth(row) == 0f)
		{
			return;
		}
		// One line fits when the name keeps its smallest auto size and the volume label needs no shrinking.
		float width = 320f - 14f;
		float squareX = width - PercentWidth - 8f;
		float volumeWidth = Mathf.Ceil(row.Volume.GetPreferredValues(row.Volume.text).x) + 2f;
		float maxVolumeWidth = Mathf.Max(40f, squareX - 6f - 18f - 6f - 90f);
		float nameRight = squareX - 6f - volumeWidth - 6f - (data.Evaporative ? DropWidth + 2f : 0f);
		float deltaWidth = DeltaWidth(row);
		if (deltaWidth > 0f)
		{
			nameRight -= deltaWidth + 4f;
		}
		float nameWidth = Mathf.Ceil(row.Name.GetPreferredValues(row.Name.text).x * row.Name.fontSizeMin / row.Name.fontSizeMax) + 2f;
		// A long name is cut ("Chemischer Konta…", full name in the tooltip) rather than costing a second
		// line; only when it would keep less than 60 units does the change move to a line of its own.
		row.TwoLine = volumeWidth > maxVolumeWidth || (nameWidth > nameRight - 18f && nameRight - 18f < 60f);
		row.Volume.text = OneLineVolume(row);
	}

	private static string OneLineVolume(RowView row)
	{
		return (row.TwoLine || row.Suffix.Length == 0) ? row.VolumeBase : (row.VolumeBase + " " + row.Suffix);
	}

	/// <summary>
	/// Spectrum rows: [pin] name ... [change] [drop] volume [square] percent. The name takes all remaining width.
	/// Crowded rows get a second, smaller line: change on the left under the name, suffix on the right under the volume.
	/// </summary>
	private void LayoutRowLabel(RowView row)
	{
		row.Detail.gameObject.SetActive(row.TwoLine && row.Suffix.Length > 0);
		row.Delta.alignment = row.TwoLine ? TextAlignmentOptions.MidlineLeft : TextAlignmentOptions.MidlineRight;
		float squareX = viewWidth - PercentWidth - 8f;
		if (row.TwoLine)
		{
			LayoutDetailLine(row, squareX);
		}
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
		float deltaWidth = row.TwoLine ? 0f : DeltaWidth(row);
		if (deltaWidth > 0f)
		{
			// The name gives way to the change label; it shrinks (auto size) before it is cut.
			deltaWidth = Mathf.Min(deltaWidth, Mathf.Max(0f, nameRight - 18f - 60f));
			nameRight -= deltaWidth + 4f;
			TopLeft(row.Delta.rectTransform, nameRight + 2f, 0f, deltaWidth, RowHeight);
		}
		TopLeft(row.Name.rectTransform, 18f, 0f, Mathf.Max(0f, nameRight - 18f), RowHeight);
	}

	/// <summary>Second line: change under the name, suffix right-aligned up to the square; the suffix shrinks before it is cut.</summary>
	private void LayoutDetailLine(RowView row, float squareX)
	{
		float y = Mathf.Round(-RowHeight + 3f);
		float left = 18f;
		float deltaWidth = DeltaWidth(row);
		if (deltaWidth > 0f)
		{
			TopLeft(row.Delta.rectTransform, left, y, deltaWidth, DetailHeight);
			left += deltaWidth + 8f;
		}
		if (!row.Detail.gameObject.activeSelf)
		{
			return;
		}
		row.Detail.text = row.Suffix;
		float right = squareX - 6f;
		float available = Mathf.Max(20f, right - left);
		float detailWidth = Mathf.Ceil(row.Detail.GetPreferredValues(row.Detail.text).x) + 2f;
		row.Detail.enableAutoSizing = detailWidth > available;
		row.Detail.fontSizeMax = row.Detail.fontSize;
		row.Detail.fontSizeMin = 8f;
		row.Detail.overflowMode = TextOverflowModes.Ellipsis;
		detailWidth = Mathf.Min(detailWidth, available);
		TopLeft(row.Detail.rectTransform, right - detailWidth, y, detailWidth, DetailHeight);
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

	private static void CompactText(TextMeshProUGUI text, bool wrap)
	{
		if (text != null)
		{
			text.enableWordWrapping = wrap;
			text.overflowMode = TextOverflowModes.Ellipsis;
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
				SyncHeaderStyle(ownedText, instance.productNameTMP, 17f);
				continue;
			}
			if (instance != null && ownedText == waterVolume && instance.totalVolumeTMP != null)
			{
				SyncHeaderStyle(ownedText, instance.totalVolumeTMP, 12f);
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
		if (onMemoryChanged != null)
		{
			ScannerMemory.Changed -= onMemoryChanged;
			onMemoryChanged = null;
		}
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
		foreach (Behaviour disabledLayout in disabledLayouts)
		{
			if (disabledLayout != null)
			{
				disabledLayout.enabled = true;
			}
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
		WaterColor = ((Color32)(new Color32((byte)117, (byte)182, (byte)179, byte.MaxValue)));
		IngredientColor = ((Color32)(new Color32((byte)173, (byte)147, (byte)193, byte.MaxValue)));
		OtherColor = ((Color32)(new Color32((byte)201, (byte)191, (byte)154, byte.MaxValue)));
		PollutantColor = ((Color32)(new Color32((byte)217, (byte)144, (byte)121, byte.MaxValue)));
		settingsConfig = ModConfig.For(L10n.ModId);
		fontSetting = settingsConfig.Define("component_font_size", 14, "Display", (Func<string>)(() => L10n.T("font_size")), (int?)10, (int?)18, (Func<string>)null, false);
		fixedHeightSetting = settingsConfig.Define("fixed_shell_height", false, "Display", (Func<string>)(() => L10n.T("fixed_height")), (Func<string>)null, false);
		shellHeightSetting = settingsConfig.Define("shell_height", 714, "Display", (Func<string>)(() => L10n.T("shell_height")), (int?)620, (int?)1000, (Func<string>)null, false);
		spacingSetting = settingsConfig.Define("component_row_spacing", 100, "Display", (Func<string>)(() => L10n.T("row_spacing")), (int?)70, (int?)150, (Func<string>)null, false);
		showChangesSetting = settingsConfig.Define("show_changes", true, "Display", (Func<string>)(() => L10n.T("show_changes")), (Func<string>)null, false);
		slowFadeSetting = settingsConfig.Define("slow_change_fade", true, "Display", (Func<string>)(() => L10n.T("slow_change_fade")), (Func<string>)null, false);
	}
}
