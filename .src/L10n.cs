using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using Object = UnityEngine.Object;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace BetterLiquidScanner;

internal static class L10n
{
	public const string ModId = "local.better_liquid_scanner_drops";

	private static readonly Dictionary<string, string> Labels = new Dictionary<string, string>
	{
		["composition_title"] = "成分比例",
		["empty"] = "无成分数据",
		["legend_water"] = "液体",
		["legend_ingredient"] = "有效成分",
		["legend_other"] = "其他成分",
		["legend_pollutant"] = "污染物",
		["order_desc"] = "占比 ↓",
		["order_original"] = "原顺序",
		["total_volume"] = "总体积：{0}",
		["inline_volume"] = "：{0}",
		["scroll_hint"] = "滚动查看更多成分",
		["sort_tooltip"] = "切换占比排序与原顺序",
		["component_tooltip"] = "{0}\n{1}（{2}）",
		["amount_exact"] = "{0} uL",
		["pin"] = "置顶",
		["unpin"] = "取消置顶",
		["settings_title"] = "设置",
		["show_bars"] = "显示条形图",
		["font_size"] = "成分字号",
		["row_spacing"] = "成分行距",
		["show_legend"] = "显示色标",
		["persist_pins"] = "保存置顶成分",
		["chemical_pins"] = "光谱仪置顶记录",
		["water_pins"] = "水质仪置顶记录",
		["fixed_height"] = "固定外壳高度",
		["shell_height"] = "外壳高度",
		["mode_fixed"] = "模式：固定",
		["mode_auto"] = "模式：自适应",
		["persist_description"] = "重启后保留置顶及顺序",
		["evap_tooltip"] = "{0}：可蒸发液体\n蒸发器：会蒸发\n精加工机：容器内可蒸发液体总量 > 0.1 mL 时阻止\n当前总量：{1} → {2}",
		["evap_blocks"] = "阻止",
		["evap_ok"] = "不阻止",
		["evap_row_hint"] = "可蒸发 / 液体"
	};

	private static readonly Dictionary<string, string> EnglishLabels = new Dictionary<string, string>
	{
		["composition_title"] = "Composition",
		["empty"] = "No ingredients",
		["legend_water"] = "Liquid",
		["legend_ingredient"] = "Active ingredients",
		["legend_other"] = "Other ingredients",
		["legend_pollutant"] = "Pollutants",
		["order_desc"] = "Most first",
		["order_original"] = "Original order",
		["total_volume"] = "Total volume: {0}",
		["inline_volume"] = ": {0}",
		["scroll_hint"] = "Scroll for more ingredients",
		["sort_tooltip"] = "Toggle amount sorting and original order",
		["component_tooltip"] = "{0}\n{1} ({2})",
		["amount_exact"] = "{0} uL",
		["pin"] = "Pin",
		["unpin"] = "Unpin",
		["settings_title"] = "Settings",
		["show_bars"] = "Show bars",
		["font_size"] = "Ingredient font size",
		["row_spacing"] = "Row spacing",
		["show_legend"] = "Show legend",
		["persist_pins"] = "Save pinned ingredients",
		["chemical_pins"] = "Chemical scanner pins",
		["water_pins"] = "Water scanner pins",
		["fixed_height"] = "Fixed shell height",
		["shell_height"] = "Shell height",
		["mode_fixed"] = "Mode: Fixed",
		["mode_auto"] = "Mode: Auto",
		["persist_description"] = "Keep pins and order after restart",
		["evap_tooltip"] = "{0}: evaporative liquid\nEvaporator: evaporates it\nChem finisher: blocked when evaporative liquids in the container total > 0.1 mL\nCurrent total: {1} → {2}",
		["evap_blocks"] = "BLOCKED",
		["evap_ok"] = "not blocked",
		["evap_row_hint"] = "Evaporative / liquid",
		["show_spectrum"] = "Show spectrum",
		["slim_casing"] = "Slim casing",
		["temp_title"] = "Temperature",
		["temp_boil"] = "{0} boils",
		["temp_microbe_slow"] = "{0}: -20 %/s",
		["temp_kill"] = "{0}: gone at once",
		["temp_waste"] = "{0} -> phys. contaminant",
		["temp_decay"] = "{0} decays",
		["temp_plant"] = "{0} -> plant matter",
		["rx_extract"] = "Extraction: {0}",
		["rx_extract_alcohol"] = "Extraction: {0} (alcohol)",
		["rx_extract_water"] = "Extraction: {0} (water)",
		["rx_reaction"] = "Reaction: {0}",
		["thr_chlorine_over"] = "Chlorine removes it down to 0.7 % ({0} left)",
		["thr_chlorine_under"] = "Below 0.7 %: chlorine no longer removes it",
		["thr_fish"] = "Tilapia cleans it down to {0}",
		["temp_line"] = "{0}: {1}",
		["pin_click"] = "Click: pin / unpin"
	};


	private static readonly Dictionary<string, string> GermanLabels = new Dictionary<string, string>
	{
		["composition_title"] = "Zusammensetzung",
		["empty"] = "Keine Bestandteile",
		["legend_water"] = "Flüssigkeit",
		["legend_ingredient"] = "Wirkstoffe",
		["legend_other"] = "Sonstige",
		["legend_pollutant"] = "Schadstoffe",
		["order_desc"] = "Meiste zuerst",
		["order_original"] = "Originalreihenfolge",
		["total_volume"] = "Gesamtvolumen: {0}",
		["inline_volume"] = ": {0}",
		["scroll_hint"] = "Scrollen für weitere Bestandteile",
		["sort_tooltip"] = "Zwischen Mengensortierung und Originalreihenfolge wechseln",
		["component_tooltip"] = "{0}\n{1} ({2})",
		["amount_exact"] = "{0} µL",
		["pin"] = "Anheften",
		["unpin"] = "Lösen",
		["settings_title"] = "Einstellungen",
		["show_bars"] = "Balken anzeigen",
		["font_size"] = "Schriftgröße Bestandteile",
		["row_spacing"] = "Zeilenabstand",
		["show_legend"] = "Legende anzeigen",
		["persist_pins"] = "Angeheftete speichern",
		["chemical_pins"] = "Angeheftet (Chemie-Scanner)",
		["water_pins"] = "Angeheftet (Wasser-Scanner)",
		["fixed_height"] = "Feste Gehäusehöhe",
		["shell_height"] = "Gehäusehöhe",
		["mode_fixed"] = "Modus: Fest",
		["mode_auto"] = "Modus: Auto",
		["persist_description"] = "Angeheftete und Reihenfolge nach Neustart behalten",
		["evap_tooltip"] = "{0}: verdampfbare Flüssigkeit\nVerdampfer: wird verdampft\nKonfektion: blockiert, wenn verdampfbare Flüssigkeiten im Behälter zusammen > 0,1 mL sind\nAktuell gesamt: {1} → {2}",
		["evap_blocks"] = "BLOCKIERT",
		["evap_ok"] = "nicht blockiert",
		["evap_row_hint"] = "Verdampfbar / Flüssigkeit",
		["show_spectrum"] = "Spektrum anzeigen",
		["slim_casing"] = "Schlankes Gehäuse",
		["temp_title"] = "Temperatur",
		["temp_boil"] = "{0} siedet",
		["temp_microbe_slow"] = "{0}: -20 %/s",
		["temp_kill"] = "{0}: sofort weg",
		["temp_waste"] = "{0} -> phys. Verunr.",
		["temp_decay"] = "{0} zerfällt",
		["temp_plant"] = "{0} -> Pflanzenmasse",
		["rx_extract"] = "Extraktion: {0}",
		["rx_extract_alcohol"] = "Extraktion: {0} (Alkohol)",
		["rx_extract_water"] = "Extraktion: {0} (Wasser)",
		["rx_reaction"] = "Reaktion: {0}",
		["thr_chlorine_over"] = "Chlor baut ab bis 0,7 % (noch {0})",
		["thr_chlorine_under"] = "Unter 0,7 %: Chlor baut nichts mehr ab",
		["thr_fish"] = "Tilapia reinigt bis {0}",
		["temp_line"] = "{0}: {1}",
		["pin_click"] = "Klick: anheften / lösen"
	};

	private static bool germanLabels;

	private static bool chineseLabels = true;

	private static readonly Dictionary<string, string> LiquidKeys = new Dictionary<string, string>
	{
		["water"] = "liquid_water",
		["heavy_metal"] = "liquid_heavy_metal",
		["organic_waste"] = "liquid_organic_waste",
		["microplastic"] = "liquid_microplastic",
		["microbe"] = "liquid_microbes",
		["chemical_contaminant"] = "liquid_chemical_contaminant",
		["physical_contaminant"] = "liquid_physical_contaminant",
		["mineral"] = "liquid_mineral",
		["dream_cap_mush"] = "liquid_dream_cap_mush",
		["dream_cap_extract"] = "liquid_dream_cap_extract",
		["plant_matter"] = "liquid_plant_matter",
		["alcohol"] = "liquid_alcohol",
		["caffeine"] = "liquid_caffeine",
		["protein"] = "liquid_protein",
		["fat"] = "liquid_fat_oil",
		["starch"] = "liquid_starch",
		["sugar"] = "liquid_sugar",
		["coffee_mush"] = "liquid_coffee_bean_mush",
		["contraceptive"] = "liquid_contraceptive_hormones",
		["zyanide"] = "liquid_zyanide",
		["nightmare_extract"] = "liquid_nightmare_extract",
		["nightmare_cap_mush"] = "liquid_nightmare_cap_mush",
		["chlorine"] = "liquid_chlorine",
		["synaprest"] = "liquid_synaprest",
		["fanta"] = "liquid_fanta",
		["methylol"] = "liquid_n_methylol_base",
		["reducing_agent"] = "liquid_reducing_agent",
		["acid"] = "liquid_acid",
		["base"] = "liquid_base",
		["stabilizing_agent"] = "liquid_stabilizing_agent",
		["debris"] = "liquid_insoluble_debris",
		["lipobond_agent"] = "liquid_lipobond_agent",
		["livestock_steroid"] = "liquid_livestock_steroid",
		["livestock_immunity"] = "liquid_livestock_immunity",
		["wine_extract"] = "liquid_wine_extract",
		["nomore"] = "liquid_nomore"
	};

	private static readonly Dictionary<string, string> NameCache = new Dictionary<string, string>();

	private static Locale cachedLocale;

	private static float retryAfter;

	private static float nextWarning;

	internal static void SetLabelLocale(string code)
	{
		if (!string.IsNullOrEmpty(code))
		{
			chineseLabels = code.Equals("zh", StringComparison.OrdinalIgnoreCase) || code.StartsWith("zh-", StringComparison.OrdinalIgnoreCase) || code.StartsWith("zh_", StringComparison.OrdinalIgnoreCase);
			germanLabels = code.Equals("de", StringComparison.OrdinalIgnoreCase) || code.StartsWith("de-", StringComparison.OrdinalIgnoreCase) || code.StartsWith("de_", StringComparison.OrdinalIgnoreCase);
		}
	}

	internal static void OnLabelLocaleChanged(Locale locale)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)locale != (Object)null)
		{
			LocaleIdentifier identifier = locale.Identifier;
			SetLabelLocale(identifier.Code);
		}
	}

	public static string T(string key, params object[] args)
	{
		if (!(chineseLabels ? Labels : (germanLabels ? GermanLabels : EnglishLabels)).TryGetValue(key, out var value) && !EnglishLabels.TryGetValue(key, out value))
		{
			return key;
		}
		if (args == null || args.Length == 0)
		{
			return value;
		}
		return string.Format(CultureInfo.InvariantCulture, value, args);
	}

	public static string LiquidName(Liquid liquid)
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Invalid comparison between Unknown and I4
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Invalid comparison between Unknown and I4
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Invalid comparison between Unknown and I4
		if (liquid == null)
		{
			return string.Empty;
		}
		string result = (string.IsNullOrWhiteSpace(liquid.displayName) ? (liquid.identifier ?? string.Empty).Replace('_', ' ') : liquid.displayName);
		if (liquid.identifier == null || !LiquidKeys.TryGetValue(liquid.identifier, out var value))
		{
			return result;
		}
		if (Time.realtimeSinceStartup < retryAfter)
		{
			return result;
		}
		string locale = "unavailable";
		try
		{
			if (!LocalizationSettings.HasSettings)
			{
				return result;
			}
			AsyncOperationHandle<LocalizationSettings> initializationOperation = LocalizationSettings.InitializationOperation;
			if (!initializationOperation.IsDone)
			{
				return result;
			}
			if ((int)initializationOperation.Status != 1)
			{
				TranslationFailed(locale, "Localization initialization failed.");
				return result;
			}
			AsyncOperationHandle<Locale> selectedLocaleAsync = LocalizationSettings.SelectedLocaleAsync;
			if (!selectedLocaleAsync.IsDone || (int)selectedLocaleAsync.Status != 1 || (Object)(object)selectedLocaleAsync.Result == (Object)null)
			{
				return result;
			}
			Locale result2 = selectedLocaleAsync.Result;
			LocaleIdentifier identifier = result2.Identifier;
			locale = identifier.Code;
			if ((Object)(object)cachedLocale != (Object)(object)result2)
			{
				NameCache.Clear();
				cachedLocale = result2;
			}
			if (NameCache.TryGetValue(value, out var value2))
			{
				return value2;
			}
			AsyncOperationHandle<StringTable> tableAsync = ((LocalizedDatabase<StringTable, StringTableEntry>)(object)LocalizationSettings.StringDatabase).GetTableAsync(((TableReference)("Mechanic")), result2);
			if (!tableAsync.IsDone)
			{
				return result;
			}
			if ((int)tableAsync.Status != 1 || (Object)(object)tableAsync.Result == (Object)null)
			{
				TranslationFailed(locale, "Mechanic table unavailable.");
				return result;
			}
			StringTableEntry entry = ((DetailedLocalizationTable<StringTableEntry>)(object)tableAsync.Result).GetEntry(value);
			string text = ((entry != null) ? entry.Value : null);
			if (string.IsNullOrWhiteSpace(text) || text == value)
			{
				TranslationFailed(locale, "Missing liquid translation: " + value);
				return result;
			}
			NameCache[value] = text;
			return text;
		}
		catch (Exception ex)
		{
			TranslationFailed(locale, ex.GetType().Name + ": " + ex.Message);
			return result;
		}
	}

	private static void TranslationFailed(string locale, string reason)
	{
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		retryAfter = realtimeSinceStartup + 5f;
		if (!(realtimeSinceStartup < nextWarning))
		{
			nextWarning = realtimeSinceStartup + 60f;
			Debug.LogWarning((object)("[BetterLiquidScanner] " + typeof(L10n).Assembly.GetName().Version?.ToString() + " translation deferred; locale=" + locale + "; " + reason));
		}
	}

	internal static string SavedName(string tableName, string key, string original)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Invalid comparison between Unknown and I4
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(original))
		{
			return original;
		}
		try
		{
			AsyncOperationHandle<LocalizationSettings> initializationOperation = LocalizationSettings.InitializationOperation;
			if (!initializationOperation.IsDone || (int)initializationOperation.Status != 1)
			{
				return original;
			}
			ILocalesProvider availableLocales = LocalizationSettings.AvailableLocales;
			Locale locale = availableLocales.GetLocale(((LocaleIdentifier)("zh")));
			Locale locale2 = availableLocales.GetLocale(((LocaleIdentifier)("en")));
			if ((Object)(object)locale == (Object)null || (Object)(object)locale2 == (Object)null)
			{
				return original;
			}
			LocalizedStringDatabase stringDatabase = LocalizationSettings.StringDatabase;
			AsyncOperationHandle<StringTable> tableAsync = ((LocalizedDatabase<StringTable, StringTableEntry>)(object)stringDatabase).GetTableAsync(((TableReference)(tableName)), locale);
			AsyncOperationHandle<StringTable> tableAsync2 = ((LocalizedDatabase<StringTable, StringTableEntry>)(object)stringDatabase).GetTableAsync(((TableReference)(tableName)), locale2);
			if (!tableAsync.IsDone || !tableAsync2.IsDone || (Object)(object)tableAsync.Result == (Object)null || (Object)(object)tableAsync2.Result == (Object)null)
			{
				return original;
			}
			StringTableEntry entry = ((DetailedLocalizationTable<StringTableEntry>)(object)tableAsync.Result).GetEntry(key);
			string text = ((entry != null) ? entry.Value : null);
			StringTableEntry entry2 = ((DetailedLocalizationTable<StringTableEntry>)(object)tableAsync2.Result).GetEntry(key);
			string text2 = ((entry2 != null) ? entry2.Value : null);
			if (original != text && original != text2)
			{
				return original;
			}
			string text3 = (chineseLabels ? text : text2);
			return string.IsNullOrEmpty(text3) ? original : text3;
		}
		catch
		{
			return original;
		}
	}

	internal static string ItemHeading(GameItem item)
	{
		if (item != null)
		{
			return SavedName("Item", "item_" + item.identifier + "_name", item.name);
		}
		return string.Empty;
	}

	internal static string WaterLabel(string original)
	{
		string[] array = new string[6] { "pure_water", "high_quality_water", "basewater", "ghostwater", "rustwater", "gutterflow" };
		foreach (string text in array)
		{
			string text2 = SavedName("Mechanic", "mech_condition_" + text, original);
			if (text2 != original)
			{
				return text2;
			}
		}
		return original;
	}

	public static string Number(double value, int decimals)
	{
		string text = value.ToString("F" + decimals, CultureInfo.InvariantCulture);
		return germanLabels ? text.Replace('.', ',') : text;
	}

	public static string FormatPercentShort(double percentage)
	{
		return Number(percentage, (percentage < 1.0) ? 2 : 1) + " %";
	}

	public static string FormatVolume(long amountUl)
	{
		amountUl = Math.Max(0L, amountUl);
		if (amountUl >= 1000000)
		{
			return ((double)amountUl / 1000000.0).ToString("0.00", CultureInfo.InvariantCulture) + " L";
		}
		if (amountUl >= 1000)
		{
			return ((double)amountUl / 1000.0).ToString("0.00", CultureInfo.InvariantCulture) + " mL";
		}
		return amountUl.ToString(CultureInfo.InvariantCulture) + " uL";
	}

	public static string FormatPercentage(double percentage)
	{
		if (double.IsNaN(percentage) || double.IsInfinity(percentage) || percentage <= 0.0)
		{
			return "0.00%";
		}
		if (percentage < 0.01)
		{
			return "<0.01%";
		}
		return Math.Min(100.0, percentage).ToString("0.00", CultureInfo.InvariantCulture) + "%";
	}
}
