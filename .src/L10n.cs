using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using Object = UnityEngine.Object;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace FancyLiquidScanner;

internal static class L10n
{
	public const string ModId = "zokradonh.fancy-liquid-scanner";

	private static readonly Dictionary<string, string> Labels = new Dictionary<string, string>
	{
		["empty"] = "无成分数据",
		["legend_water"] = "液体",
		["legend_ingredient"] = "有效成分",
		["legend_other"] = "其他成分",
		["legend_pollutant"] = "污染物",
		["total_volume"] = "总体积：{0}",
		["scroll_hint"] = "滚动查看更多成分",
		["component_tooltip"] = "{0}\n{1}（{2}）",
		["amount_exact"] = "{0} uL",
		["pin"] = "固定",
		["unpin"] = "取消固定",
		["settings_title"] = "设置",
		["font_size"] = "成分字号",
		["row_spacing"] = "成分行距",
		["fixed_height"] = "固定外壳高度",
		["shell_height"] = "外壳高度",
		["mode_fixed"] = "模式：固定",
		["mode_auto"] = "模式：自适应",
		["evap_tooltip"] = "{0}：可蒸发液体\n蒸发器：会蒸发\n化学制剂成型机：容器内可蒸发液体总量 > 0.1 mL 时阻止\n当前总量：{1} → {2}",
		["evap_blocks"] = "阻止",
		["evap_ok"] = "不阻止",
		["evap_row_hint"] = "可蒸发 / 液体",
		["temp_title"] = "温度",
		["temp_boil"] = "{0} 沸腾",
		["temp_microbe_slow"] = "{0}：-20 %/s",
		["temp_kill"] = "{0}：立即消失",
		["temp_waste"] = "{0} -> 物理污染物",
		["temp_decay"] = "{0} 变质",
		["temp_plant"] = "{0} -> 植物质",
		["rx_extract"] = "萃取：{0}",
		["rx_extract_alcohol"] = "萃取：{0}（酒精）",
		["rx_extract_water"] = "萃取：{0}（水）",
		["rx_reaction"] = "反应：{0}",
		["rx_done"] = "{0} 后完成",
		["rx_long"] = "超过 1 小时",
		["rx_full"] = "完全产出",
		["rx_yield"] = "产出 {0}（最高 {1}）",
		["rx_decay"] = "{0} 分解",
		["rx_tt_columns"] = "列：接下来 1 秒的变化 · 反应结束前的总变化",
		["rx_tt_solvent"] = "需要（不消耗）：{0} {1}",
		["rx_tt_constant"] = "按游戏公式逐秒精确计算，前提是温度保持不变。冷却或加热会改变结果。",
		["thr_chlorine_over"] = "氯会将其去除至 0.7 %（剩余 {0}）",
		["thr_chlorine_under"] = "低于 0.7 %：氯不再去除它",
		["thr_fish"] = "罗非鱼会将其净化至 {0}",
		["temp_line"] = "{0}：{1}",
		["pin_click"] = "点击：固定 / 取消固定",
		["tank_water_min"] = "（需要 > {0}）",
		["tank_tt_fish"] = "鱼缸：{0} 条清洁鱼\n每晚废物：{1}（优先从水中扣除）\n每晚净化：重金属、化学污染物、物理污染物各 {2}",
		["tank_tt_ok"] = "扣除废物后仍有剩余水量：今晚会进行净化",
		["tank_tt_starved"] = "水量不足：废物（{0}）耗尽了全部水量，今晚不会净化",
		["tank_tt_max"] = "水量超过 {0} 时，残留下限会减缓今晚的净化",
		["tank_tt_floor"] = "水越少 = 下限越低（重金属 0.25 %、化学污染物 0.16 %、物理污染物 0.07 %，按水量计）",
		["tank_tt_removed"] = "今晚鱼会去除：{0}\n当前水量下的下限：{1}",
		["ex_alcohol_max"] = "（上限：帽菇 {0} · 咖啡豆 {1}）",
		["ex_free"] = "还可加 {0} 糊",
		["ex_over"] = "糊多了 {0}",
		["ex_mush_max"] = "（上限 {0}）",
		["show_changes"] = "显示变化",
		["show_changes_tt"] = "每行后方：自上次扫描以来每秒的变化量（扫描仪每秒扫描一次）",
		["slow_change_fade"] = "缓慢淡出",
		["slow_change_fade_tt"] = "开：变化保持可读 4 秒\n关：在下次扫描前逐渐淡出",
		["change_rate"] = "{0}/s",
		["change_tt"] = "上次扫描：{0}/s",
		["mem_delta"] = "M {0}",
		["mem_row_tt"] = "记忆：{0}（当前 {1}）",
		["mem_store_tt"] = "MS：将此成分存入记忆\n（立即开启对比）",
		["mem_clear_tt"] = "MC：清除记忆",
		["mem_empty_tt"] = "MR：记忆为空，请先用 MS 存储一次扫描",
		["mem_recall_off_tt"] = "MR：与记忆对比\n记忆：{0}，{1}",
		["mem_recall_on_tt"] = "MR：对比已开启（点击关闭）\n各行显示当前减去记忆，光谱以紫色标出已存储的部分\n记忆：{0}，{1}",
		["ex_tt"] = "完全产出需要足够的酒精（酒精不会被消耗）：\n梦帽菇糊/梦魇帽菇糊：最多为容器内酒精的 1/5，40-49 °C\n咖啡豆糊：酒精 >= 每秒处理的 15 % 的 5 倍，即最多为酒精的 4/3，50 °C 起\n已处理的糊会消失，因此可以陆续倒入更多"
	};

	private static readonly Dictionary<string, string> EnglishLabels = new Dictionary<string, string>
	{
		["empty"] = "No ingredients",
		["legend_water"] = "Liquid",
		["legend_ingredient"] = "Active ingredients",
		["legend_other"] = "Other ingredients",
		["legend_pollutant"] = "Pollutants",
		["total_volume"] = "Total volume: {0}",
		["scroll_hint"] = "Scroll for more ingredients",
		["component_tooltip"] = "{0}\n{1} ({2})",
		["amount_exact"] = "{0} uL",
		["pin"] = "Pin",
		["unpin"] = "Unpin",
		["settings_title"] = "Settings",
		["font_size"] = "Ingredient font size",
		["row_spacing"] = "Row spacing",
		["fixed_height"] = "Fixed shell height",
		["shell_height"] = "Shell height",
		["mode_fixed"] = "Mode: Fixed",
		["mode_auto"] = "Mode: Auto",
		["evap_tooltip"] = "{0}: evaporative liquid\nEvaporator: evaporates it\nChem finisher: blocked when evaporative liquids in the container total > 0.1 mL\nCurrent total: {1} → {2}",
		["evap_blocks"] = "BLOCKED",
		["evap_ok"] = "not blocked",
		["evap_row_hint"] = "Evaporative / liquid",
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
		["rx_done"] = "done in {0}",
		["rx_long"] = "runs > 1 h",
		["rx_full"] = "full yield",
		["rx_yield"] = "yield {0} of {1}",
		["rx_decay"] = "{0} decays",
		["rx_tt_columns"] = "Columns: change in the coming second · change until the reaction stops",
		["rx_tt_solvent"] = "Needs (not used up): {0} {1}",
		["rx_tt_constant"] = "Exact, second by second with the game's formulas, as long as the temperature stays where it is. Cooling down or heating changes the result.",
		["thr_chlorine_over"] = "Chlorine removes it down to 0.7 % ({0} left)",
		["thr_chlorine_under"] = "Below 0.7 %: chlorine no longer removes it",
		["thr_fish"] = "Tilapia cleans it down to {0}",
		["temp_line"] = "{0}: {1}",
		["pin_click"] = "Click: pin / unpin",
		["tank_water_min"] = "(need > {0})",
				["tank_tt_fish"] = "Fish tank: {0} cleaning fish\nWaste per night: {1} (taken from the water first)\nCleaning per night: {2} each of heavy metal, chem. and phys. contaminant",
		["tank_tt_ok"] = "Water left after the waste: cleaning runs tonight",
		["tank_tt_starved"] = "Not enough water: the waste ({0}) uses it all up, NO cleaning tonight",
		["tank_tt_max"] = "Above {0} water the residual floor slows tonight's cleaning",
		["tank_tt_floor"] = "Less water = lower floor (heavy metal 0.25 %, chem. 0.16 %, phys. 0.07 % of the water)",
		["tank_tt_removed"] = "Fish remove tonight: {0}\nFloor at this water level: {1}",
		["ex_alcohol_max"] = "(max: cap {0} · coffee {1})",
		["ex_free"] = "{0} mush left",
		["ex_over"] = "{0} mush too much",
		["ex_mush_max"] = "(max {0})",
		["show_changes"] = "Show changes",
		["show_changes_tt"] = "Behind each row: how much it changed since the last scan, per second (the scanner rescans once a second)",
		["slow_change_fade"] = "Fade slowly",
		["slow_change_fade_tt"] = "On: a change stays readable for 4 s\nOff: it fades out until the next scan",
		["change_rate"] = "{0}/s",
		["change_tt"] = "Last scan: {0}/s",
		["mem_delta"] = "M {0}",
		["mem_row_tt"] = "Memory: {0} (now {1})",
		["mem_store_tt"] = "MS: store this composition in the memory\n(compare on at once)",
		["mem_clear_tt"] = "MC: clear the memory",
		["mem_empty_tt"] = "MR: memory is empty, store a scan with MS first",
		["mem_recall_off_tt"] = "MR: compare with the memory\nMemory: {0}, {1}",
		["mem_recall_on_tt"] = "MR: comparison is ON (click to turn off)\nRows show now minus memory, the spectrum marks the stored share in purple\nMemory: {0}, {1}",
		["ex_tt"] = "Full yield needs enough alcohol (it is not used up):\nDream/nightmare cap mush: at most 1/5 of the alcohol in the container, 40-49 °C\nCoffee mush: alcohol >= 5x the 15 % processed per second, so at most 4/3 of the alcohol, from 50 °C\nProcessed mush is gone, so you can pour in more over time"
	};


	private static readonly Dictionary<string, string> GermanLabels = new Dictionary<string, string>
	{
		["empty"] = "Keine Bestandteile",
		["legend_water"] = "Flüssigkeit",
		["legend_ingredient"] = "Wirkstoffe",
		["legend_other"] = "Sonstige",
		["legend_pollutant"] = "Schadstoffe",
		["total_volume"] = "Gesamtvolumen: {0}",
		["scroll_hint"] = "Scrollen für weitere Bestandteile",
		["component_tooltip"] = "{0}\n{1} ({2})",
		["amount_exact"] = "{0} µL",
		["pin"] = "Anheften",
		["unpin"] = "Lösen",
		["settings_title"] = "Einstellungen",
		["font_size"] = "Schriftgröße Bestandteile",
		["row_spacing"] = "Zeilenabstand",
		["fixed_height"] = "Feste Gehäusehöhe",
		["shell_height"] = "Gehäusehöhe",
		["mode_fixed"] = "Modus: Fest",
		["mode_auto"] = "Modus: Auto",
		["evap_tooltip"] = "{0}: verdampfbare Flüssigkeit\nVerdampfer: wird verdampft\nKonfektion: blockiert, wenn verdampfbare Flüssigkeiten im Behälter zusammen > 0,1 mL sind\nAktuell gesamt: {1} → {2}",
		["evap_blocks"] = "BLOCKIERT",
		["evap_ok"] = "nicht blockiert",
		["evap_row_hint"] = "Verdampfbar / Flüssigkeit",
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
		["rx_done"] = "fertig in {0}",
		["rx_long"] = "läuft > 1 h",
		["rx_full"] = "voller Ertrag",
		["rx_yield"] = "Ertrag {0} von {1}",
		["rx_decay"] = "{0} zerfällt",
		["rx_tt_columns"] = "Spalten: Änderung in der nächsten Sekunde · Änderung bis die Reaktion endet",
		["rx_tt_solvent"] = "Braucht (wird nicht verbraucht): {0} {1}",
		["rx_tt_constant"] = "Exakt Sekunde für Sekunde mit den Formeln des Spiels gerechnet, solange die Temperatur bleibt. Abkühlen oder Erhitzen ändert das Ergebnis.",
		["thr_chlorine_over"] = "Chlor baut ab bis 0,7 % (noch {0})",
		["thr_chlorine_under"] = "Unter 0,7 %: Chlor baut nichts mehr ab",
		["thr_fish"] = "Tilapia reinigt bis {0}",
		["temp_line"] = "{0}: {1}",
		["pin_click"] = "Klick: anheften / lösen",
		["tank_water_min"] = "(nötig > {0})",
				["tank_tt_fish"] = "Fischtank: {0} reinigende Fische\nAbfall pro Nacht: {1} (wird zuerst aus dem Wasser gemacht)\nReinigung pro Nacht: je {2} Schwermetall, chem. und phys. Verunreinigung",
		["tank_tt_ok"] = "Nach dem Abfall bleibt Wasser übrig: Reinigung läuft heute Nacht",
		["tank_tt_starved"] = "Zu wenig Wasser: Der Abfall ({0}) verbraucht alles, heute Nacht KEINE Reinigung",
		["tank_tt_max"] = "Über {0} Wasser bremst der Restwert die Reinigung heute Nacht",
		["tank_tt_floor"] = "Weniger Wasser = niedrigerer Restwert (Schwermetall 0,25 %, chem. 0,16 %, phys. 0,07 % des Wassers)",
		["tank_tt_removed"] = "Fische entfernen heute Nacht: {0}\nRestwert bei dieser Wassermenge: {1}",
		["ex_alcohol_max"] = "(max: Kappe {0} · Kaffee {1})",
		["ex_free"] = "noch {0} Brei",
		["ex_over"] = "{0} Brei zu viel",
		["ex_mush_max"] = "(max {0})",
		["show_changes"] = "Änderungen zeigen",
		["show_changes_tt"] = "Hinter jeder Zeile: wie viel sich seit dem letzten Scan geändert hat, pro Sekunde (der Scanner misst einmal pro Sekunde)",
		["slow_change_fade"] = "Langsam ausblenden",
		["slow_change_fade_tt"] = "An: eine Änderung bleibt 4 s lesbar\nAus: sie blendet bis zum nächsten Scan aus",
		["change_rate"] = "{0}/s",
		["change_tt"] = "Letzter Scan: {0}/s",
		["mem_delta"] = "M {0}",
		["mem_row_tt"] = "Speicher: {0} (jetzt {1})",
		["mem_store_tt"] = "MS: diese Zusammensetzung speichern\n(Vergleich wird gleich eingeschaltet)",
		["mem_clear_tt"] = "MC: Speicher löschen",
		["mem_empty_tt"] = "MR: Speicher leer, erst mit MS einen Scan speichern",
		["mem_recall_off_tt"] = "MR: mit dem Speicher vergleichen\nSpeicher: {0}, {1}",
		["mem_recall_on_tt"] = "MR: Vergleich ist AN (Klick schaltet aus)\nZeilen zeigen jetzt minus Speicher, das Spektrum markiert den gespeicherten Anteil lila\nSpeicher: {0}, {1}",
		["ex_tt"] = "Voller Ertrag braucht genug Alkohol (wird nicht verbraucht):\nTraum-/Albtraumkappenbrei: höchstens 1/5 des Alkohols im Behälter, 40-49 °C\nKaffeebrei: Alkohol >= 5x die 15 %, die pro Sekunde verarbeitet werden, also höchstens 4/3 des Alkohols, ab 50 °C\nVerarbeiteter Brei ist weg, du kannst also nach und nach nachkippen"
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
		if (locale != null)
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
			if (!selectedLocaleAsync.IsDone || (int)selectedLocaleAsync.Status != 1 || selectedLocaleAsync.Result == null)
			{
				return result;
			}
			Locale result2 = selectedLocaleAsync.Result;
			LocaleIdentifier identifier = result2.Identifier;
			locale = identifier.Code;
			if (cachedLocale != result2)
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
			if ((int)tableAsync.Status != 1 || tableAsync.Result == null)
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
			Debug.LogWarning((object)("[FancyLiquidScanner] " + typeof(L10n).Assembly.GetName().Version?.ToString() + " translation deferred; locale=" + locale + "; " + reason));
		}
	}

	internal static string SavedName(string tableName, string key, string original)
	{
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
			if (locale == null || locale2 == null)
			{
				return original;
			}
			LocalizedStringDatabase stringDatabase = LocalizationSettings.StringDatabase;
			AsyncOperationHandle<StringTable> tableAsync = ((LocalizedDatabase<StringTable, StringTableEntry>)(object)stringDatabase).GetTableAsync(((TableReference)(tableName)), locale);
			AsyncOperationHandle<StringTable> tableAsync2 = ((LocalizedDatabase<StringTable, StringTableEntry>)(object)stringDatabase).GetTableAsync(((TableReference)(tableName)), locale2);
			if (!tableAsync.IsDone || !tableAsync2.IsDone || tableAsync.Result == null || tableAsync2.Result == null)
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

	/// <summary>Heading of the scanned container: the name the blue labeler gave it, else the item name.</summary>
	internal static string DisplayName(GameItem item)
	{
		if (item == null)
		{
			return string.Empty;
		}
		string custom = GeneralHelper.GetCustomName(item);
		return string.IsNullOrWhiteSpace(custom) ? ItemHeading(item) : custom;
	}

	/// <summary>Fill level like "53.65 / 100 mL" or "1.2 / 2 L"; the unit follows the capacity.</summary>
	public static string FormatFill(long amountUl, long capacityUl)
	{
		amountUl = Math.Max(0L, amountUl);
		if (capacityUl <= 0)
		{
			return FormatVolume(amountUl);
		}
		double divisor = (capacityUl >= 1000000) ? 1000000.0 : ((capacityUl >= 1000) ? 1000.0 : 1.0);
		string unit = (capacityUl >= 1000000) ? " L" : ((capacityUl >= 1000) ? " mL" : " uL");
		string capacity = ((double)capacityUl / divisor).ToString("0.##", CultureInfo.InvariantCulture);
		double amount = (double)amountUl / divisor;
		if (amountUl > 0 && amount < 0.005)
		{
			// A trace would read "0 / 2 L": show it in its own unit.
			return FormatVolume(amountUl) + " / " + capacity + unit;
		}
		return amount.ToString("0.##", CultureInfo.InvariantCulture) + " / " + capacity + unit;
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
		if (percentage >= 99.995)
		{
			// "100.00%" does not fit the percent column; a full container needs no decimals.
			return "100%";
		}
		return percentage.ToString("0.00", CultureInfo.InvariantCulture) + "%";
	}
}
