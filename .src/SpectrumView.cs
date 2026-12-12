using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace FancyLiquidScanner;

/// <summary>Flat-colour quads in top-left coordinates (x right, "top" down). Pixel-art friendly: no textures, no AA.</summary>
internal sealed class QuadGraphic : MaskableGraphic
{
	private readonly List<Rect> rects = new List<Rect>();

	private readonly List<Color32> colors = new List<Color32>();

	internal void Clear()
	{
		rects.Clear();
		colors.Clear();
	}

	internal void Add(float x, float top, float width, float height, Color color)
	{
		if (width > 0f && height > 0f)
		{
			rects.Add(new Rect(x, 0f - top - height, width, height));
			colors.Add(color);
		}
	}

	internal void Commit()
	{
		SetVerticesDirty();
	}

	protected override void OnPopulateMesh(VertexHelper vh)
	{
		vh.Clear();
		for (int i = 0; i < rects.Count; i++)
		{
			Rect r = rects[i];
			Color32 c = colors[i];
			int n = vh.currentVertCount;
			vh.AddVert(new Vector3(r.xMin, r.yMin), c, Vector4.zero);
			vh.AddVert(new Vector3(r.xMin, r.yMax), c, Vector4.zero);
			vh.AddVert(new Vector3(r.xMax, r.yMax), c, Vector4.zero);
			vh.AddVert(new Vector3(r.xMax, r.yMin), c, Vector4.zero);
			vh.AddTriangle(n, n + 1, n + 2);
			vh.AddTriangle(n, n + 2, n + 3);
		}
	}
}

/// <summary>
/// Pixel-style line spectrum of a liquid: every liquid in the container gets a column (grouped by category,
/// width follows the count), the column height is logarithmic (0.01 % .. 100 %). Adds the chlorine / tilapia purity thresholds
/// and a temperature strip with the decay / boiling / reaction temperatures of what is in the container.
/// All numbers come from the game code (see Fakten-Chemie-Aquakultur.md).
/// </summary>
internal sealed class SpectrumView
{
	private sealed class Slot
	{
		internal string Id;

		internal ComponentKind Kind;

		internal int Registry;
	}

	private sealed class Hit
	{
		internal RectTransform Rect;

		internal CustomUITooltipTrigger Tooltip;

		internal string Id;
	}

	private struct TempEvent
	{
		internal float From;

		internal float To;

		internal string Text;

		internal Color Color;

		internal string Subject;

		/// <summary>Range events of modelled reactions: the <see cref="ReactionForecast.Key"/> whose card replaces the line.</summary>
		internal string Key;

		internal bool IsRange => To > From;
	}

	private struct Threshold
	{
		internal string Id;

		internal double Percent;

		internal bool Chlorine;
	}

	internal const float Width = 320f;

	private const float ChartHeight = 92f;

	private const float ZoneLabelHeight = 16f;

	private const float Gutter = 22f;

	private const float PlotTop = 10f;

	private const float BaselineInset = 8f;

	private const float TempGap = 6f;

	private const float TempHeader = 17f;

	private const float StripHeight = 18f;

	private const float EventLine = 15f;

	private const int MaxEvents = 5;

	private const float TempMin = 20f;

	private const float TempMax = 160f;

	private static readonly Color FrameColor = new Color32(29, 24, 40, byte.MaxValue);

	private static readonly Color FrameBorder = new Color32(58, 52, 70, byte.MaxValue);

	private static readonly Color GridColor = new Color32(58, 52, 70, byte.MaxValue);

	private static readonly Color LabelColor = new Color32(120, 112, 136, byte.MaxValue);

	private static readonly Color TempColor = new Color32(227, 178, 90, byte.MaxValue);

	/// <summary>The yellowish green of chlorine bottles in the game.</summary>
	internal static readonly Color ChlorineColor = new Color32(160, 196, 72, byte.MaxValue);

	internal static readonly Color FishColor = new Color32(127, 181, 217, byte.MaxValue);

	private static readonly Color ReactionColor = new Color32(126, 190, 106, byte.MaxValue);

	private static readonly Color MarkerColor = new Color32(240, 230, 210, byte.MaxValue);

	private static readonly Color HeatCold = new Color32(59, 79, 107, byte.MaxValue);

	private static readonly Color HeatMid = new Color32(160, 122, 71, byte.MaxValue);

	private static readonly Color HeatHot = new Color32(201, 61, 61, byte.MaxValue);

	private static readonly ComponentKind[] ZoneOrder = new ComponentKind[4]
	{
		ComponentKind.Liquid,
		ComponentKind.Pollutant,
		ComponentKind.Ingredient,
		ComponentKind.Other
	};

	private static readonly Threshold[] Thresholds = new Threshold[4]
	{
		new Threshold { Id = "chemical_contaminant", Percent = 0.7, Chlorine = true },
		new Threshold { Id = "chemical_contaminant", Percent = 0.16 },
		new Threshold { Id = "heavy_metal", Percent = 0.25 },
		new Threshold { Id = "physical_contaminant", Percent = 0.07 }
	};

	private static readonly double[] GridLines = new double[4] { 100.0, 10.0, 1.0, 0.1 };

	private readonly RectTransform root;

	private readonly QuadGraphic chart;

	private readonly QuadGraphic strip;

	private readonly RectTransform hitRoot;

	private readonly TextMeshProUGUI[] gridLabels = new TextMeshProUGUI[GridLines.Length];

	private readonly TextMeshProUGUI[] zoneLabels = new TextMeshProUGUI[4];

	private readonly TextMeshProUGUI tempTitle;

	private readonly TextMeshProUGUI tempValue;

	private readonly TextMeshProUGUI[] eventLines = new TextMeshProUGUI[MaxEvents];

	private readonly List<Hit> hits = new List<Hit>();

	private readonly Func<RectTransform, string, float, Color, TextAlignmentOptions, TextMeshProUGUI> makeText;

	private readonly Action<string> togglePin;

	internal float Height { get; private set; }

	internal SpectrumView(RectTransform parent, Func<RectTransform, string, float, Color, TextAlignmentOptions, TextMeshProUGUI> makeText, Action<string> togglePin)
	{
		this.makeText = makeText;
		this.togglePin = togglePin;
		root = ScannerPanel.Child("Spectrum", parent);
		ScannerPanel.TopLeft(root, 0f, -24f, Width, ChartHeight);
		RectTransform chartRect = ScannerPanel.Child("Chart", root);
		ScannerPanel.TopLeft(chartRect, 0f, 0f, Width, ChartHeight);
		chart = chartRect.gameObject.AddComponent<QuadGraphic>();
		chart.raycastTarget = false;
		hitRoot = ScannerPanel.Child("Hits", root);
		ScannerPanel.TopLeft(hitRoot, 0f, 0f, Width, ChartHeight);
		for (int i = 0; i < gridLabels.Length; i++)
		{
			gridLabels[i] = Loose(makeText(root, "Grid" + i, 10f, LabelColor, TextAlignmentOptions.Left));
		}
		for (int j = 0; j < zoneLabels.Length; j++)
		{
			zoneLabels[j] = Loose(makeText(root, "Zone" + j, 11f, ScannerPanel.KindColor(ZoneOrder[j]), TextAlignmentOptions.Left));
		}
		tempTitle = Loose(makeText(root, "TempTitle", 12f, LabelColor, TextAlignmentOptions.Left));
		tempValue = Loose(makeText(root, "TempValue", 12f, TempColor, TextAlignmentOptions.Right));
		RectTransform stripRect = ScannerPanel.Child("TempStrip", root);
		ScannerPanel.TopLeft(stripRect, 0f, 0f, Width, StripHeight);
		strip = stripRect.gameObject.AddComponent<QuadGraphic>();
		strip.raycastTarget = false;
		RectTransform backRect = ScannerPanel.Child("ReactionCardBacks", root);
		ScannerPanel.TopLeft(backRect, 0f, 0f, Width, 10f);
		cardBack = backRect.gameObject.AddComponent<QuadGraphic>();
		cardBack.raycastTarget = false;
		RectTransform cardRect = ScannerPanel.Child("ReactionCards", root);
		ScannerPanel.TopLeft(cardRect, 0f, 0f, Width, 10f);
		cardGraphic = cardRect.gameObject.AddComponent<QuadGraphic>();
		cardGraphic.raycastTarget = false;
		cardRoot = cardRect;
		for (int k = 0; k < eventLines.Length; k++)
		{
			eventLines[k] = Loose(makeText(root, "TempEvent" + k, 11f, LabelColor, TextAlignmentOptions.Left));
		}
	}

	/// <summary>The scanner's text factory ellipsizes; a line that is a bit too short for the game font then
	/// vanishes completely. Spectrum labels are small and placed by hand, so let them overflow instead.</summary>
	private static TextMeshProUGUI Loose(TextMeshProUGUI text)
	{
		text.overflowMode = TextOverflowModes.Overflow;
		return text;
	}

	internal void SetTop(float top)
	{
		ScannerPanel.TopLeft(root, 0f, 0f - top, Width, ChartHeight);
	}

	internal void SetVisible(bool visible)
	{
		root.gameObject.SetActive(visible);
		if (!visible)
		{
			Height = 0f;
		}
	}

	/// <summary>Stored memory level (MR on): a short bar across the column at the stored share.</summary>
	internal static readonly Color MemoryColor = new Color32(214, 140, 224, byte.MaxValue);

	internal void Render(CompositionSnapshot snapshot, double? temperature, ICollection<string> pins, RecipeResult recipes, IReadOnlyDictionary<string, double> memory)
	{
		Dictionary<string, ComponentRow> present = new Dictionary<string, ComponentRow>();
		foreach (ComponentRow row in snapshot.Rows)
		{
			if (row.AmountUl > 0)
			{
				present[row.Identifier] = row;
			}
		}
		float plotWidth = Width - Gutter - 6f;
		List<Slot> slots = BuildSlots(present, memory, Mathf.FloorToInt(plotWidth / MinSlot));
		chart.Clear();
		chart.Add(0f, 0f, Width, ChartHeight, FrameBorder);
		chart.Add(2f, 2f, Width - 4f, ChartHeight - 4f, FrameColor);
		// Only what is in the container (or in the compared memory) gets a column: the width per column follows
		// the count, so modded liquid registries of any size never push the chart out of the panel.
		int n = Mathf.Max(1, slots.Count);
		float slotW = Mathf.Clamp(Mathf.Floor(plotWidth / (float)n / 2f) * 2f, MinSlot, MaxSlot);
		// Few columns: the slot grows, the bar stops at MaxColumn, so they stand apart instead of turning into blocks.
		float colW = Mathf.Min(MaxColumn, (slotW >= 6f) ? (slotW - 2f) : Mathf.Max(2f, slotW - 1f));
		float x0 = 4f + Mathf.Floor((plotWidth - slotW * (float)n) / 4f) * 2f;
		float plotLeft = 4f;
		float plotRight = 4f + plotWidth;
		float baseline = ChartHeight - BaselineInset;
		float usable = baseline - PlotTop;
		for (int g = 0; g < GridLines.Length; g++)
		{
			float y = baseline - Level(GridLines[g], usable);
			for (float x = plotLeft; x < plotRight; x += 6f)
			{
				chart.Add(x, y, 2f, 2f, GridColor);
			}
			TextMeshProUGUI label = gridLabels[g];
			label.text = (GridLines[g] >= 1.0) ? GridLines[g].ToString("0") : L10n.Number(GridLines[g], 1).Substring(1);
			ScannerPanel.TopLeft(label.rectTransform, Width - Gutter + 2f, 0f - y + 8f, Gutter, 16f);
		}
		// Category bars under the baseline + labels underneath the chart.
		float labelCursor = 0f;
		for (int z = 0; z < ZoneOrder.Length; z++)
		{
			int first = slots.FindIndex((Slot s) => s.Kind == ZoneOrder[z]);
			int count = slots.FindAll((Slot s) => s.Kind == ZoneOrder[z]).Count;
			TextMeshProUGUI zoneLabel = zoneLabels[z];
			if (first < 0 || count == 0)
			{
				zoneLabel.gameObject.SetActive(false);
				continue;
			}
			Color kindColor = ScannerPanel.KindColor(ZoneOrder[z]);
			float zx = x0 + (float)first * slotW;
			// Flush with the outer edges of the first and last column of the group.
			float inset = Mathf.Floor((slotW - colW) / 2f);
			chart.Add(zx + inset, baseline + 2f, (float)(count - 1) * slotW + colW, 2f, kindColor);
			zoneLabel.text = ZoneName(ZoneOrder[z]);
			float labelWidth = Mathf.Ceil(zoneLabel.GetPreferredValues(zoneLabel.text).x) + 2f;
			float lx = Mathf.Max(zx, labelCursor);
			bool fits = lx + labelWidth <= Width;
			zoneLabel.gameObject.SetActive(fits);
			if (fits)
			{
				ScannerPanel.TopLeft(zoneLabel.rectTransform, lx, 0f - ChartHeight - 1f, labelWidth, ZoneLabelHeight);
				labelCursor = lx + labelWidth + 6f;
			}
		}
		List<TempEvent> events = BuildEvents(present, recipes);
		// Columns.
		while (hits.Count < slots.Count)
		{
			hits.Add(CreateHit(hits.Count));
		}
		for (int i = 0; i < hits.Count; i++)
		{
			Hit hit = hits[i];
			bool active = i < slots.Count && present.ContainsKey(slots[i].Id);
			hit.Rect.gameObject.SetActive(active);
			if (!active)
			{
				continue;
			}
			Slot slot = slots[i];
			ComponentRow row = present[slot.Id];
			hit.Id = slot.Id;
			float slotX = x0 + (float)i * slotW;
			float cx = slotX + Mathf.Floor((slotW - colW) / 2f);
			float h = Mathf.Max(2f, Level(row.Percentage, usable));
			Color body = ScannerPanel.KindColor(slot.Kind);
			Color cap = Color.Lerp(body, Color.white, 0.45f);
			chart.Add(cx, baseline - h, colW, h, body);
			chart.Add(cx, baseline - h, colW, 2f, cap);
			if (pins != null && pins.Contains(slot.Id))
			{
				chart.Add(cx, baseline - h - 4f, colW, 2f, MarkerColor);
			}
			ScannerPanel.TopLeft(hit.Rect, slotX, 0f - PlotTop, slotW, usable + 6f);
			hit.Tooltip.tooltipText = Tooltip(row, slot, events);
		}
		// Memory comparison: the stored share as a bar one pixel row wider than the column on each side.
		if (memory != null)
		{
			for (int i = 0; i < slots.Count; i++)
			{
				if (!memory.TryGetValue(slots[i].Id, out double stored) || stored <= 0.0)
				{
					continue;
				}
				float slotX = x0 + (float)i * slotW;
				float my = baseline - Mathf.Max(2f, Level(stored, usable));
				chart.Add(slotX - 1f, my, Mathf.Min(slotW, colW + 2f) + 1f, 2f, MemoryColor);
			}
		}
		// Purity thresholds of the present contaminants (dashed; chlorine limit in chlorine green).
		foreach (Threshold threshold in Thresholds)
		{
			int index = slots.FindIndex((Slot s) => s.Id == threshold.Id);
			if (index < 0 || !present.TryGetValue(threshold.Id, out var row2))
			{
				continue;
			}
			float slotX2 = x0 + (float)index * slotW;
			float ty = baseline - Level(threshold.Percent, usable);
			Color dash = threshold.Chlorine ? ChlorineColor : FishColor;
			// Only across the own column (2 px overhang), so it cannot be mistaken for a neighbour's limit.
			float dashFrom = Mathf.Max(plotLeft, slotX2 + Mathf.Floor((slotW - colW) / 2f) - 2f);
			float dashTo = Mathf.Min(plotRight, dashFrom + colW + 4f);
			for (float dx = dashFrom; dx < dashTo; dx += 4f)
			{
				chart.Add(dx, ty, 2f, 2f, dash);
			}
		}
		chart.Commit();
		RenderTemperature(temperature, events, snapshot.Rows, recipes);
	}

	private void RenderTemperature(double? temperature, List<TempEvent> events, IReadOnlyList<ComponentRow> rows, RecipeResult recipes)
	{
		float y0 = ChartHeight + ZoneLabelHeight + TempGap;
		bool show = temperature.HasValue || events.Count > 0;
		tempTitle.gameObject.SetActive(show);
		tempValue.gameObject.SetActive(show);
		strip.gameObject.SetActive(show);
		forecasts = temperature.HasValue ? ReactionForecast.Predict(rows, temperature.Value, recipes) : new List<ReactionForecast>();
		ReactionIds.Clear();
		foreach (ReactionForecast forecast in forecasts)
		{
			ReactionIds.UnionWith(forecast.Ids);
		}
		if (!show)
		{
			foreach (TextMeshProUGUI line in eventLines)
			{
				line.gameObject.SetActive(false);
			}
			RenderCards(0f, rows);
			Height = ChartHeight + ZoneLabelHeight + 4f;
			return;
		}
		tempTitle.text = L10n.T("temp_title");
		tempValue.text = temperature.HasValue ? (L10n.Number(temperature.Value, 1) + " °C") : "-";
		ScannerPanel.TopLeft(tempTitle.rectTransform, 0f, 0f - y0, Width * 0.5f, TempHeader);
		ScannerPanel.TopLeft(tempValue.rectTransform, Width * 0.5f, 0f - y0, Width * 0.5f, TempHeader);
		float stripTop = y0 + TempHeader;
		ScannerPanel.TopLeft(strip.rectTransform, 0f, 0f - stripTop, Width, StripHeight);
		strip.Clear();
		const int blocks = 32;
		for (int b = 0; b < blocks; b++)
		{
			float t = (float)b / (float)(blocks - 1);
			Color heat = (t < 0.5f) ? Color.Lerp(HeatCold, HeatMid, t * 2f) : Color.Lerp(HeatMid, HeatHot, (t - 0.5f) * 2f);
			strip.Add(4f + (float)b * 10f, 6f, 8f, 6f, heat);
		}
		foreach (TempEvent ev in events)
		{
			if (ev.IsRange)
			{
				float a = TempX(ev.From);
				strip.Add(a, 14f, Mathf.Max(2f, TempX(ev.To) - a), 4f, ReactionColor);
			}
			else
			{
				strip.Add(TempX(ev.From), 2f, 2f, 12f, ev.Color);
			}
		}
		if (temperature.HasValue)
		{
			float m = TempX((float)temperature.Value);
			strip.Add(m - 3f, 0f, 8f, 2f, MarkerColor);
			strip.Add(m - 1f, 2f, 4f, 2f, MarkerColor);
			strip.Add(m, 4f, 2f, 14f, MarkerColor);
		}
		strip.Commit();
		// Running reactions as cards right under the strip; their range lines are not repeated below.
		float cardsTop = stripTop + StripHeight + 2f;
		float cardsHeight = RenderCards(cardsTop, rows);
		// Event list: the ones closest to the current temperature, shown in temperature order.
		List<TempEvent> shown = events.FindAll((TempEvent ev) => ev.Key == null || !forecasts.Exists((ReactionForecast f) => f.Key == ev.Key));
		int maxEvents = (forecasts.Count > 0) ? 3 : MaxEvents;
		float current = temperature.HasValue ? (float)temperature.Value : 26f;
		shown.Sort((TempEvent l, TempEvent r) => Distance(l, current).CompareTo(Distance(r, current)));
		if (shown.Count > maxEvents)
		{
			shown.RemoveRange(maxEvents, shown.Count - maxEvents);
		}
		shown.Sort((TempEvent l, TempEvent r) => l.From.CompareTo(r.From));
		float lineTop = cardsTop + cardsHeight;
		for (int i = 0; i < eventLines.Length; i++)
		{
			TextMeshProUGUI line = eventLines[i];
			bool active = i < shown.Count;
			line.gameObject.SetActive(active);
			if (active)
			{
				line.text = L10n.T("temp_line", RangeText(shown[i]), shown[i].Text);
				line.color = shown[i].IsRange ? ReactionColor : shown[i].Color;
				ScannerPanel.TopLeft(line.rectTransform, 0f, 0f - lineTop - (float)i * EventLine, Width, EventLine);
			}
		}
		Height = lineTop + (float)shown.Count * EventLine + 4f;
	}

	private sealed class CardLine
	{
		internal TextMeshProUGUI Name;

		internal TextMeshProUGUI Rate;

		internal TextMeshProUGUI Total;
	}

	private const float CardLineHeight = 15f;

	private const float CardPad = 3f;

	private const float CardGap = 4f;

	private static readonly Color CardText = new Color32(214, 208, 222, byte.MaxValue);

	private static readonly Color CardColor = new Color32(36, 31, 50, byte.MaxValue);

	private static readonly Color WarnColor = new Color32(224, 137, 106, byte.MaxValue);

	private static readonly Color GainColor = new Color32(111, 191, 90, byte.MaxValue);

	private static readonly Color BarEmpty = new Color32(58, 52, 70, byte.MaxValue);

	private readonly QuadGraphic cardBack;

	private readonly QuadGraphic cardGraphic;

	private readonly RectTransform cardRoot;

	private readonly List<CardLine> cardLines = new List<CardLine>();

	private readonly List<CustomUITooltipTrigger> cardHits = new List<CustomUITooltipTrigger>();

	private List<ReactionForecast> forecasts = new List<ReactionForecast>();

	/// <summary>Liquids a running reaction card already explains: the rows leave out their change and extraction hints.</summary>
	internal readonly HashSet<string> ReactionIds = new HashSet<string>();

	private CardLine Line(int index)
	{
		while (cardLines.Count <= index)
		{
			int i = cardLines.Count;
			cardLines.Add(new CardLine
			{
				Name = Loose(makeText(root, "CardName" + i, 11f, LabelColor, TextAlignmentOptions.Left)),
				Rate = Loose(makeText(root, "CardRate" + i, 11f, LabelColor, TextAlignmentOptions.Right)),
				Total = Loose(makeText(root, "CardTotal" + i, 11f, LabelColor, TextAlignmentOptions.Right))
			});
		}
		return cardLines[index];
	}

	private CustomUITooltipTrigger CardHit(int index)
	{
		while (cardHits.Count <= index)
		{
			RectTransform rect = ScannerPanel.Child("CardHit" + cardHits.Count, root);
			Image image = rect.gameObject.AddComponent<Image>();
			image.color = Color.clear;
			image.raycastTarget = true;
			cardHits.Add(rect.gameObject.AddComponent<CustomUITooltipTrigger>());
		}
		return cardHits[index];
	}

	private static string Rate(long ul)
	{
		return (ul < 0 ? "−" : "+") + L10n.FormatVolume(Math.Abs(ul)) + "/s";
	}

	private static string Amount(long ul)
	{
		return (ul < 0 ? "−" : "+") + L10n.FormatVolume(Math.Abs(ul));
	}

	private static string Duration(int seconds)
	{
		if (seconds >= ReactionForecast.Limit)
		{
			return L10n.T("rx_long");
		}
		if (seconds < 60)
		{
			return L10n.T("rx_done", seconds + " s");
		}
		return L10n.T("rx_done", (seconds / 60) + " min " + (seconds % 60).ToString("00") + " s");
	}

	private static Color KindOf(string id)
	{
		return ScannerPanel.KindColor(ComponentRow.Classify(id));
	}

	/// <summary>
	/// One card per running reaction, as a small table with exact values:
	/// header (reaction, time until done) · consumed liquids · capacity bar (extractions) · products · heat losses.
	/// Columns: name, change in the coming second, change until the reaction stops.
	/// </summary>
	private float RenderCards(float top, IReadOnlyList<ComponentRow> rows)
	{
		cardGraphic.Clear();
		cardBack.Clear();
		ScannerPanel.TopLeft(cardRoot, 0f, 0f - top, Width, 10f);
		ScannerPanel.TopLeft((RectTransform)cardBack.transform, 0f, 0f - top, Width, 10f);
		Dictionary<string, ComponentRow> present = new Dictionary<string, ComponentRow>();
		foreach (ComponentRow row in rows)
		{
			present[row.Identifier] = row;
		}
		int used = 0;
		int hitsUsed = 0;
		float y = 0f;
		foreach (ReactionForecast card in forecasts)
		{
			float cardTop = y;
			y += CardPad;
			SetLine(Line(used++), y, CardTitle(card), ReactionColor, string.Empty, Duration(card.Seconds), MarkerColor);
			y += CardLineHeight;
			foreach (ReactionForecast.Flow flow in card.Inputs)
			{
				if (flow.FirstTick == 0)
				{
					// "+0 uL/s": a trace (a few uL over the whole reaction) is no line of its own.
					continue;
				}
				present.TryGetValue(flow.Id, out ComponentRow row);
				string name = NameOf(flow.Id) + " <color=#" + ColorUtility.ToHtmlStringRGB(LabelColor) + ">" + L10n.FormatVolume(row?.AmountUl ?? 0) + "</color>";
				cardGraphic.Add(6f, y + 6f, 4f, 4f, KindOf(flow.Id));
				SetLine(Line(used++), y, name, CardText, Rate(flow.FirstTick), Amount(flow.Total), WarnColor);
				y += CardLineHeight;
			}
			if (card.SubjectMaxUl > 0)
			{
				bool full = card.Yield >= card.MaxYield;
				bool over = card.SubjectUl > card.SubjectMaxUl;
				const float barX = 14f;
				const float barW = 80f;
				float filled = Mathf.Round(barW * Mathf.Clamp01(card.SubjectUl / (float)card.SubjectMaxUl));
				cardGraphic.Add(barX, y + 5f, barW, 6f, BarEmpty);
				cardGraphic.Add(barX, y + 5f, filled, 6f, over ? WarnColor : GainColor);
				if (over)
				{
					// The part above the limit sticks out of the bar in red.
					float extra = Mathf.Min(8f, Mathf.Round(barW * (card.SubjectUl - card.SubjectMaxUl) / (float)card.SubjectMaxUl));
					cardGraphic.Add(barX + barW + 2f, y + 5f, Mathf.Max(2f, extra), 6f, WarnColor);
				}
				string capacity = L10n.FormatVolume(card.SubjectUl) + " / " + L10n.FormatVolume(card.SubjectMaxUl);
				string yield = full ? L10n.T("rx_full") : L10n.T("rx_yield", L10n.Number(card.Yield * 100.0, 0) + " %", L10n.Number(card.MaxYield * 100.0, 1).Replace(",0", string.Empty).Replace(".0", string.Empty) + " %");
				SetLine(Line(used++), y, string.Empty, CardText, string.Empty, capacity + " · " + yield, full && !over ? GainColor : WarnColor);
				y += CardLineHeight;
			}
			foreach (ReactionForecast.Flow flow in card.Outputs)
			{
				if (flow.FirstTick == 0)
				{
					// "+0 uL/s": a trace (a few uL over the whole reaction) is no line of its own.
					continue;
				}
				present.TryGetValue(flow.Id, out ComponentRow row);
				cardGraphic.Add(6f, y + 4f, 2f, 8f, GainColor);
				cardGraphic.Add(8f, y + 6f, 2f, 4f, GainColor);
				cardGraphic.Add(10f, y + 7f, 2f, 2f, GainColor);
				SetLine(Line(used++), y, NameOf(flow.Id), CardText, Rate(flow.FirstTick), Amount(flow.Total), GainColor);
				y += CardLineHeight;
			}
			foreach (ReactionForecast.Flow flow in card.Losses)
			{
				if (flow.FirstTick == 0)
				{
					// "+0 uL/s": a trace (a few uL over the whole reaction) is no line of its own.
					continue;
				}
				cardGraphic.Add(7f, y + 4f, 2f, 5f, WarnColor);
				cardGraphic.Add(7f, y + 10f, 2f, 2f, WarnColor);
				SetLine(Line(used++), y, L10n.T("rx_decay", NameOf(flow.Id)), WarnColor, Rate(flow.FirstTick), Amount(flow.Total), WarnColor);
				y += CardLineHeight;
			}
			y += CardPad;
			// Card background and a reaction-colored edge on the left.
			cardBack.Add(0f, cardTop, Width, y - cardTop, CardColor);
			cardBack.Add(0f, cardTop, 2f, y - cardTop, ReactionColor);
			CustomUITooltipTrigger hit = CardHit(hitsUsed++);
			hit.gameObject.SetActive(true);
			ScannerPanel.TopLeft((RectTransform)hit.transform, 0f, 0f - top - cardTop, Width, y - cardTop);
			hit.tooltipText = CardTooltip(card, present);
			y += CardGap;
		}
		cardBack.Commit();
		cardGraphic.Commit();
		for (int i = used; i < cardLines.Count; i++)
		{
			cardLines[i].Name.gameObject.SetActive(false);
			cardLines[i].Rate.gameObject.SetActive(false);
			cardLines[i].Total.gameObject.SetActive(false);
		}
		for (int i = hitsUsed; i < cardHits.Count; i++)
		{
			cardHits[i].gameObject.SetActive(false);
		}
		return y;

		void SetLine(CardLine line, float lineY, string name, Color nameColor, string rate, string total, Color numberColor)
		{
			float abs = top + lineY;
			line.Name.gameObject.SetActive(name.Length > 0);
			line.Rate.gameObject.SetActive(rate.Length > 0);
			line.Total.gameObject.SetActive(total.Length > 0);
			line.Name.richText = true;
			line.Name.text = name;
			line.Name.color = nameColor;
			line.Rate.text = rate;
			line.Rate.color = numberColor;
			line.Total.text = total;
			line.Total.color = numberColor;
			bool wideTotal = rate.Length == 0;
			ScannerPanel.TopLeft(line.Name.rectTransform, 14f, 0f - abs, wideTotal ? 200f : 156f, CardLineHeight);
			ScannerPanel.TopLeft(line.Rate.rectTransform, 170f, 0f - abs, 74f, CardLineHeight);
			ScannerPanel.TopLeft(line.Total.rectTransform, wideTotal ? 104f : 244f, 0f - abs, wideTotal ? Width - 108f : 72f, CardLineHeight);
		}
	}

	private string CardTooltip(ReactionForecast card, Dictionary<string, ComponentRow> present)
	{
		float to = card.Key == "coffee_alcohol" ? BoilingPoint("alcohol", card.To) : card.To;
		// NaN: the reaction does not depend on the temperature (black powder).
		string range = float.IsNaN(card.From) ? L10n.T("rx_any_temp") : Mathf.RoundToInt(card.From) + "-" + Mathf.RoundToInt(to) + " °C";
		string text = CardTitle(card) + " · " + range + "\n" + L10n.T("rx_tt_columns");
		if (card.Solvent != null && present.TryGetValue(card.Solvent, out ComponentRow solvent))
		{
			text += "\n" + L10n.T("rx_tt_solvent", solvent.Name, solvent.VolumeText);
		}
		if (card.SubjectMaxUl > 0)
		{
			long free = card.SubjectMaxUl - card.SubjectUl;
			text += "\n" + L10n.T(free >= 0 ? "ex_free" : "ex_over", L10n.FormatVolume(Math.Abs(free)));
			text += "\n\n" + L10n.T("ex_tt");
		}
		if (!string.IsNullOrEmpty(card.Note))
		{
			text += "\n\n" + card.Note;
		}
		return text + "\n\n" + L10n.T("rx_tt_constant");
	}

	private static string CardTitle(ReactionForecast card)
	{
		return string.IsNullOrEmpty(card.Title) ? L10n.T(card.TitleKey, NameOf(card.Product)) : card.Title;
	}

	private static float Distance(TempEvent ev, float t)
	{
		if (ev.IsRange && t >= ev.From && t <= ev.To)
		{
			return 0f;
		}
		return Mathf.Min(Mathf.Abs(ev.From - t), ev.IsRange ? Mathf.Abs(ev.To - t) : float.MaxValue);
	}

	private static string RangeText(TempEvent ev)
	{
		if (ev.IsRange)
		{
			return Mathf.RoundToInt(ev.From) + "-" + Mathf.RoundToInt(ev.To) + " °C";
		}
		return L10n.Number(ev.From, (Mathf.Abs(ev.From - Mathf.Round(ev.From)) < 0.05f) ? 0 : 1) + " °C";
	}

	private static float TempX(float t)
	{
		float f = Mathf.Clamp01((t - TempMin) / (TempMax - TempMin));
		return 4f + Mathf.Round(f * (Width - 10f) / 2f) * 2f;
	}

	private static float Level(double percent, float usable)
	{
		if (percent <= 0.0)
		{
			return 0f;
		}
		float f = Mathf.Clamp01(((float)Math.Log10(percent) + 2f) / 4f);
		return Mathf.Round(f * usable / 2f) * 2f;
	}

	private string Tooltip(ComponentRow row, Slot slot, List<TempEvent> events)
	{
		string text = L10n.T("component_tooltip", row.Name, row.VolumeText, L10n.FormatPercentShort(row.Percentage));
		foreach (Threshold threshold in Thresholds)
		{
			if (threshold.Id != slot.Id)
			{
				continue;
			}
			if (threshold.Chlorine)
			{
				if (row.Percentage > threshold.Percent)
				{
					long excess = (long)Math.Round((double)row.AmountUl - threshold.Percent / 100.0 * (double)row.AmountUl / row.Fraction);
					text = text + "\n" + L10n.T("thr_chlorine_over", L10n.FormatVolume(excess));
				}
				else
				{
					text = text + "\n" + L10n.T("thr_chlorine_under");
				}
			}
			else
			{
				text = text + "\n" + L10n.T("thr_fish", L10n.FormatPercentShort(threshold.Percent));
			}
		}
		foreach (TempEvent ev in events)
		{
			if (ev.Subject == slot.Id)
			{
				text = text + "\n" + L10n.T("temp_line", RangeText(ev), ev.Text);
			}
		}
		if (row.Evaporative)
		{
			text = text + "\n" + L10n.T("evap_row_hint");
		}
		return text + "\n" + L10n.T("pin_click");
	}

	private Hit CreateHit(int index)
	{
		RectTransform rect = ScannerPanel.Child("Hit" + index, hitRoot);
		Image image = rect.gameObject.AddComponent<Image>();
		image.color = Color.clear;
		image.raycastTarget = true;
		Hit hit = new Hit
		{
			Rect = rect,
			Tooltip = rect.gameObject.AddComponent<CustomUITooltipTrigger>()
		};
		Button button = rect.gameObject.AddComponent<Button>();
		button.targetGraphic = image;
		button.transition = Selectable.Transition.None;
		button.onClick.AddListener((UnityAction)delegate
		{
			if (!string.IsNullOrEmpty(hit.Id))
			{
				togglePin(hit.Id);
			}
		});
		return hit;
	}

	/// <summary>Narrowest column (incl. gap) still readable as a bar; caps how many columns fit at all.</summary>
	private const float MinSlot = 2f;

	/// <summary>Widest slot (column incl. gap) for a handful of liquids.</summary>
	private const float MaxSlot = 18f;

	/// <summary>Widest bar; the rest of a wide slot is gap between the bars.</summary>
	private const float MaxColumn = 10f;

	/// <summary>
	/// Columns for the liquids in the container plus those of the compared memory, grouped by category and kept
	/// in registry order inside a group (stable positions while things are added). If more than <paramref name="max"/>
	/// would be needed, the smallest shares are dropped; they stay listed in the rows below.
	/// </summary>
	private static List<Slot> BuildSlots(Dictionary<string, ComponentRow> present, IReadOnlyDictionary<string, double> memory, int max)
	{
		List<Slot> slots = new List<Slot>();
		List<Liquid> liquids = Liquid.Liquids;
		if (liquids == null)
		{
			return slots;
		}
		for (int i = 0; i < liquids.Count; i++)
		{
			Liquid liquid = liquids[i];
			if (liquid == null || string.IsNullOrEmpty(liquid.identifier))
			{
				continue;
			}
			bool wanted = present.ContainsKey(liquid.identifier) || (memory != null && memory.TryGetValue(liquid.identifier, out double stored) && stored > 0.0);
			if (wanted)
			{
				slots.Add(new Slot
				{
					Id = liquid.identifier,
					Kind = liquid.isEvaporative ? ComponentKind.Liquid : ComponentRow.Classify(liquid.identifier),
					Registry = i
				});
			}
		}
		if (max > 0 && slots.Count > max)
		{
			double Share(Slot s)
			{
				if (present.TryGetValue(s.Id, out ComponentRow row))
				{
					return row.Percentage;
				}
				return (memory != null && memory.TryGetValue(s.Id, out double stored)) ? stored : 0.0;
			}
			slots.Sort((Slot a, Slot b) => Share(b).CompareTo(Share(a)));
			slots.RemoveRange(max, slots.Count - max);
		}
		slots.Sort(delegate(Slot a, Slot b)
		{
			int num = Array.IndexOf(ZoneOrder, a.Kind).CompareTo(Array.IndexOf(ZoneOrder, b.Kind));
			return (num != 0) ? num : a.Registry.CompareTo(b.Registry);
		});
		return slots;
	}

	internal static string ZoneName(ComponentKind kind)
	{
		return kind switch
		{
			ComponentKind.Liquid => L10n.T("legend_water"),
			ComponentKind.Pollutant => L10n.T("legend_pollutant"),
			ComponentKind.Ingredient => L10n.T("legend_ingredient"),
			_ => L10n.T("legend_other"),
		};
	}

	private static string NameOf(string id)
	{
		if (Liquid.LiquidDict != null && Liquid.LiquidDict.TryGetValue(id, out var liquid) && liquid != null)
		{
			return L10n.LiquidName(liquid);
		}
		return id;
	}

	/// <summary>Decay / boiling / reaction temperatures from the game code, only for what is in the container.</summary>
	private static List<TempEvent> BuildEvents(Dictionary<string, ComponentRow> present, RecipeResult recipes)
	{
		List<TempEvent> list = new List<TempEvent>();
		bool Has(string id) => present.ContainsKey(id);
		void Tick(string subject, float t, string key)
		{
			list.Add(new TempEvent
			{
				From = t,
				To = t,
				Text = L10n.T(key, present[subject].Name),
				Color = ScannerPanel.KindColor(present[subject].Kind),
				Subject = subject
			});
		}
		void Range(string subject, float from, float to, string key, string product, string reaction)
		{
			list.Add(new TempEvent
			{
				Key = reaction,
				From = from,
				To = to,
				Text = L10n.T(key, NameOf(product)),
				Color = ReactionColor,
				Subject = subject
			});
		}
		foreach (ComponentRow row in present.Values)
		{
			if (row.Evaporative && Liquid.LiquidDict != null && Liquid.LiquidDict.TryGetValue(row.Identifier, out var liquid) && liquid != null && liquid.boilingPoint > 0.0)
			{
				Tick(row.Identifier, (float)liquid.boilingPoint, "temp_boil");
			}
		}
		if (Has("microbe"))
		{
			Tick("microbe", 70f, "temp_microbe_slow");
			Tick("microbe", 100f, "temp_kill");
		}
		if (Has("organic_waste"))
		{
			Tick("organic_waste", 80f, "temp_waste");
		}
		if (Has("dream_cap_extract"))
		{
			Tick("dream_cap_extract", 60f, "temp_decay");
		}
		if (Has("nightmare_extract"))
		{
			Tick("nightmare_extract", 50f, "temp_decay");
		}
		if (Has("dream_cap_mush"))
		{
			Tick("dream_cap_mush", 50f, "temp_plant");
		}
		if (Has("nightmare_cap_mush"))
		{
			Tick("nightmare_cap_mush", 50f, "temp_plant");
		}
		if (Has("fanta"))
		{
			Tick("fanta", 130f, "temp_decay");
		}
		if (Has("catalytic_culture"))
		{
			Tick("catalytic_culture", 70f, "temp_microbe_slow");
			Tick("catalytic_culture", 100f, "temp_kill");
		}
		if (Has("char"))
		{
			Tick("char", 150f, "temp_ash");
		}
		float alcoholBoil = BoilingPoint("alcohol", 78.37f);
		if (Has("dream_cap_mush") && Has("alcohol"))
		{
			Range("dream_cap_mush", 40f, 49f, "rx_extract", "dream_cap_extract", "dream_cap");
		}
		if (Has("nightmare_cap_mush") && Has("alcohol"))
		{
			Range("nightmare_cap_mush", 40f, 49f, "rx_extract", "nightmare_extract", "nightmare_cap");
		}
		if (Has("coffee_mush") && Has("alcohol"))
		{
			Range("coffee_mush", 50f, alcoholBoil, "rx_extract_alcohol", "caffeine", "coffee_alcohol");
		}
		if (Has("coffee_mush") && Has("water"))
		{
			Range("coffee_mush", 80f, BoilingPoint("water", 100f), "rx_extract_water", "caffeine", "coffee_water");
		}
		if (Has("dream_cap_extract") && Has("reducing_agent") && Has("lipobond_agent"))
		{
			Range("dream_cap_extract", 45f, 55f, "rx_reaction", "nomore", "nomore");
		}
		string charrable = Has("plant_matter") ? "plant_matter" : Has("starch") ? "starch" : Has("sugar") ? "sugar" : null;
		if (charrable != null)
		{
			Range(charrable, 130f, 150f, "rx_char", "char", "char");
		}
		if (Has("organic_waste") && Has("mineral") && Has("catalytic_culture"))
		{
			Range("organic_waste", 20f, 40f, "rx_reaction", "saltpeter", "saltpeter");
		}
		if (Has("methylol") && Has("reducing_agent"))
		{
			Range("methylol", 110f, 130f, "rx_reaction", "fanta", "methylol");
		}
		// Reactions other mods added through ScannerRecipes.Collect.
		if (recipes != null)
		{
			foreach (RecipeResult.Reaction reaction in recipes.Reactions)
			{
				list.Add(new TempEvent
				{
					// A forecast card of the same mod for this subject replaces the range.
					Key = reaction.To > reaction.From ? recipes.ForecastKey(reaction.Subject) : null,
					From = reaction.From,
					To = reaction.To,
					Text = reaction.Text,
					Color = present.TryGetValue(reaction.Subject, out var subject) ? ScannerPanel.KindColor(subject.Kind) : MarkerColor,
					Subject = reaction.Subject
				});
			}
		}
		return list;
	}

	private static float BoilingPoint(string id, float fallback)
	{
		if (Liquid.LiquidDict != null && Liquid.LiquidDict.TryGetValue(id, out var liquid) && liquid != null && liquid.boilingPoint > 0.0)
		{
			return (float)liquid.boilingPoint;
		}
		return fallback;
	}
}
