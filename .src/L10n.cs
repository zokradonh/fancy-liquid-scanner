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
		["rx_char"] = "炭化：{0}（需干燥）",
		["temp_ash"] = "{0} 燃烧 -> 矿物质",
		["rx_any_temp"] = "任何温度",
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
		["ex_tt"] = "完全产出需要足够的酒精（酒精不会被消耗）：\n梦帽菇糊/梦魇帽菇糊：最多为容器内酒精的 1/5，40-49 °C\n咖啡豆糊：酒精 >= 糊量 15 % 的 5 倍（每秒处理 20 %），即最多为酒精的 4/3，50 °C 起\n已处理的糊会消失，因此可以陆续倒入更多"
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
		["rx_char"] = "Charring: {0} (dry only)",
		["temp_ash"] = "{0} burns -> mineral",
		["rx_any_temp"] = "any temperature",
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
		["ex_tt"] = "Full yield needs enough alcohol (it is not used up):\nDream/nightmare cap mush: at most 1/5 of the alcohol in the container, 40-49 °C\nCoffee mush: alcohol >= 5x 15 % of the mush (20 % is processed per second), so at most 4/3 of the alcohol, from 50 °C\nProcessed mush is gone, so you can pour in more over time"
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
		["rx_char"] = "Verkohlen: {0} (nur trocken)",
		["temp_ash"] = "{0} verascht -> Mineral",
		["rx_any_temp"] = "jede Temperatur",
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
		["ex_tt"] = "Voller Ertrag braucht genug Alkohol (wird nicht verbraucht):\nTraum-/Albtraumkappenbrei: höchstens 1/5 des Alkohols im Behälter, 40-49 °C\nKaffeebrei: Alkohol >= 5x 15 % des Breis (pro Sekunde werden 20 % verarbeitet), also höchstens 4/3 des Alkohols, ab 50 °C\nVerarbeiteter Brei ist weg, du kannst also nach und nach nachkippen"
	};

	// Game terms follow the game's own string tables (Mechanic/Item/UI) for each language.
	private static readonly Dictionary<string, string> FrenchLabels = new Dictionary<string, string>
	{
		["empty"] = "Aucun composant",
		["legend_water"] = "Liquide",
		["legend_ingredient"] = "Ingrédients actifs",
		["legend_other"] = "Autres",
		["legend_pollutant"] = "Polluants",
		["total_volume"] = "Volume total : {0}",
		["scroll_hint"] = "Faites défiler pour voir plus",
		["component_tooltip"] = "{0}\n{1} ({2})",
		["amount_exact"] = "{0} µL",
		["pin"] = "Épingler",
		["unpin"] = "Désépingler",
		["settings_title"] = "Réglages",
		["font_size"] = "Taille du texte",
		["row_spacing"] = "Interligne",
		["fixed_height"] = "Hauteur fixe du boîtier",
		["shell_height"] = "Hauteur du boîtier",
		["mode_fixed"] = "Mode : fixe",
		["mode_auto"] = "Mode : auto",
		["evap_tooltip"] = "{0} : liquide évaporable\nÉvaporateur : l'évapore\nPoste de finition : bloqué si les liquides évaporables du récipient dépassent 0,1 mL au total\nTotal actuel : {1} → {2}",
		["evap_blocks"] = "BLOQUÉ",
		["evap_ok"] = "non bloqué",
		["evap_row_hint"] = "Évaporable / liquide",
		["temp_title"] = "Température",
		["temp_boil"] = "{0} bout",
		["temp_microbe_slow"] = "{0} : -20 %/s",
		["temp_kill"] = "{0} : disparaît aussitôt",
		["temp_waste"] = "{0} -> poll. phys.",
		["temp_decay"] = "{0} se dégrade",
		["temp_plant"] = "{0} -> mat. végétale",
		["rx_extract"] = "Extraction : {0}",
		["rx_extract_alcohol"] = "Extraction : {0} (alcool)",
		["rx_extract_water"] = "Extraction : {0} (eau)",
		["rx_reaction"] = "Réaction : {0}",
		["rx_done"] = "fini dans {0}",
		["rx_long"] = "dure > 1 h",
		["rx_full"] = "rendement complet",
		["rx_yield"] = "rendement {0} sur {1}",
		["rx_decay"] = "{0} se dégrade",
		["rx_char"] = "Carbonisation : {0} (à sec)",
		["temp_ash"] = "{0} brûle -> minéral",
		["rx_any_temp"] = "toute température",
		["rx_tt_columns"] = "Colonnes : variation dans la seconde à venir · variation jusqu'à la fin de la réaction",
		["rx_tt_solvent"] = "Nécessite (non consommé) : {0} {1}",
		["rx_tt_constant"] = "Calcul exact, seconde par seconde, avec les formules du jeu, tant que la température ne change pas. Refroidir ou chauffer change le résultat.",
		["thr_chlorine_over"] = "Le chlore le réduit jusqu'à 0,7 % (reste {0})",
		["thr_chlorine_under"] = "Sous 0,7 % : le chlore ne le réduit plus",
		["thr_fish"] = "Le tilapia le nettoie jusqu'à {0}",
		["temp_line"] = "{0} : {1}",
		["pin_click"] = "Clic : épingler / désépingler",
		["tank_water_min"] = "(il faut > {0})",
		["tank_tt_fish"] = "Bassin : {0} poissons nettoyeurs\nDéchets par nuit : {1} (pris d'abord sur l'eau)\nNettoyage par nuit : {2} de chaque (métaux lourds, polluants chim. et phys.)",
		["tank_tt_ok"] = "Il reste de l'eau après les déchets : nettoyage cette nuit",
		["tank_tt_starved"] = "Pas assez d'eau : les déchets ({0}) l'utilisent toute, AUCUN nettoyage cette nuit",
		["tank_tt_max"] = "Au-delà de {0} d'eau, le seuil résiduel ralentit le nettoyage de cette nuit",
		["tank_tt_floor"] = "Moins d'eau = seuil plus bas (métaux lourds 0,25 %, chim. 0,16 %, phys. 0,07 % de l'eau)",
		["tank_tt_removed"] = "Les poissons retirent cette nuit : {0}\nSeuil à ce niveau d'eau : {1}",
		["ex_alcohol_max"] = "(max : amanite {0} · café {1})",
		["ex_free"] = "encore {0} de bouillie",
		["ex_over"] = "{0} de bouillie en trop",
		["ex_mush_max"] = "(max {0})",
		["show_changes"] = "Afficher les variations",
		["show_changes_tt"] = "Derrière chaque ligne : sa variation depuis le dernier scan, par seconde (le scanner mesure une fois par seconde)",
		["slow_change_fade"] = "Fondu lent",
		["slow_change_fade_tt"] = "Activé : une variation reste lisible 4 s\nDésactivé : elle s'estompe jusqu'au prochain scan",
		["change_rate"] = "{0}/s",
		["change_tt"] = "Dernier scan : {0}/s",
		["mem_delta"] = "M {0}",
		["mem_row_tt"] = "Mémoire : {0} (actuel {1})",
		["mem_store_tt"] = "MS : mémoriser cette composition\n(comparaison activée aussitôt)",
		["mem_clear_tt"] = "MC : effacer la mémoire",
		["mem_empty_tt"] = "MR : mémoire vide, mémorisez d'abord un scan avec MS",
		["mem_recall_off_tt"] = "MR : comparer avec la mémoire\nMémoire : {0}, {1}",
		["mem_recall_on_tt"] = "MR : comparaison ACTIVÉE (clic pour désactiver)\nLes lignes montrent actuel moins mémoire, le spectre marque la part mémorisée en violet\nMémoire : {0}, {1}",
		["ex_tt"] = "Le rendement complet exige assez d'alcool (il n'est pas consommé) :\nBouillie onirique/cauchemardesque : au plus 1/5 de l'alcool du récipient, 40-49 °C\nBouillie de grains de café : alcool >= 5x 15 % de la bouillie (20 % traités par seconde), donc au plus 4/3 de l'alcool, dès 50 °C\nLa bouillie traitée disparaît, vous pouvez donc en verser plus au fur et à mesure"
	};

	private static readonly Dictionary<string, string> SpanishLabels = new Dictionary<string, string>
	{
		["empty"] = "Sin componentes",
		["legend_water"] = "Líquido",
		["legend_ingredient"] = "Principios activos",
		["legend_other"] = "Otros",
		["legend_pollutant"] = "Contaminantes",
		["total_volume"] = "Volumen total: {0}",
		["scroll_hint"] = "Desplázate para ver más",
		["component_tooltip"] = "{0}\n{1} ({2})",
		["amount_exact"] = "{0} µL",
		["pin"] = "Fijar",
		["unpin"] = "Desfijar",
		["settings_title"] = "Ajustes",
		["font_size"] = "Tamaño de letra",
		["row_spacing"] = "Espaciado de filas",
		["fixed_height"] = "Altura fija de la carcasa",
		["shell_height"] = "Altura de la carcasa",
		["mode_fixed"] = "Modo: fijo",
		["mode_auto"] = "Modo: auto",
		["evap_tooltip"] = "{0}: líquido evaporable\nVaporizador: lo evapora\nEstación de acabado: bloqueada si los líquidos evaporables del recipiente suman > 0,1 mL\nTotal actual: {1} → {2}",
		["evap_blocks"] = "BLOQUEADO",
		["evap_ok"] = "no bloqueado",
		["evap_row_hint"] = "Evaporable / líquido",
		["temp_title"] = "Temperatura",
		["temp_boil"] = "{0} hierve",
		["temp_microbe_slow"] = "{0}: -20 %/s",
		["temp_kill"] = "{0}: desaparece al instante",
		["temp_waste"] = "{0} -> cont. físico",
		["temp_decay"] = "{0} se degrada",
		["temp_plant"] = "{0} -> materia vegetal",
		["rx_extract"] = "Extracción: {0}",
		["rx_extract_alcohol"] = "Extracción: {0} (alcohol)",
		["rx_extract_water"] = "Extracción: {0} (agua)",
		["rx_reaction"] = "Reacción: {0}",
		["rx_done"] = "listo en {0}",
		["rx_long"] = "dura > 1 h",
		["rx_full"] = "rendimiento completo",
		["rx_yield"] = "rendimiento {0} de {1}",
		["rx_decay"] = "{0} se degrada",
		["rx_char"] = "Carbonización: {0} (solo en seco)",
		["temp_ash"] = "{0} se quema -> mineral",
		["rx_any_temp"] = "cualquier temperatura",
		["rx_tt_columns"] = "Columnas: cambio en el próximo segundo · cambio hasta que termine la reacción",
		["rx_tt_solvent"] = "Necesita (no se consume): {0} {1}",
		["rx_tt_constant"] = "Exacto, segundo a segundo con las fórmulas del juego, mientras la temperatura no cambie. Enfriar o calentar cambia el resultado.",
		["thr_chlorine_over"] = "El cloro lo elimina hasta el 0,7 % (quedan {0})",
		["thr_chlorine_under"] = "Por debajo del 0,7 %: el cloro ya no lo elimina",
		["thr_fish"] = "La tilapia lo limpia hasta {0}",
		["temp_line"] = "{0}: {1}",
		["pin_click"] = "Clic: fijar / desfijar",
		["tank_water_min"] = "(necesita > {0})",
		["tank_tt_fish"] = "Tanque: {0} peces limpiadores\nResiduos por noche: {1} (se restan primero del agua)\nLimpieza por noche: {2} de cada uno (metales pesados, contaminantes químicos y físicos)",
		["tank_tt_ok"] = "Queda agua tras los residuos: esta noche hay limpieza",
		["tank_tt_starved"] = "No hay agua suficiente: los residuos ({0}) la gastan toda, esta noche NO hay limpieza",
		["tank_tt_max"] = "Con más de {0} de agua, el mínimo residual frena la limpieza de esta noche",
		["tank_tt_floor"] = "Menos agua = mínimo más bajo (metales pesados 0,25 %, quím. 0,16 %, fís. 0,07 % del agua)",
		["tank_tt_removed"] = "Los peces eliminan esta noche: {0}\nMínimo con esta cantidad de agua: {1}",
		["ex_alcohol_max"] = "(máx.: amanita {0} · café {1})",
		["ex_free"] = "caben {0} más de pasta",
		["ex_over"] = "{0} de pasta de más",
		["ex_mush_max"] = "(máx. {0})",
		["show_changes"] = "Mostrar cambios",
		["show_changes_tt"] = "Tras cada fila: cuánto cambió desde el último escaneo, por segundo (el escáner mide una vez por segundo)",
		["slow_change_fade"] = "Desvanecer lento",
		["slow_change_fade_tt"] = "Sí: un cambio se puede leer durante 4 s\nNo: se desvanece hasta el próximo escaneo",
		["change_rate"] = "{0}/s",
		["change_tt"] = "Último escaneo: {0}/s",
		["mem_delta"] = "M {0}",
		["mem_row_tt"] = "Memoria: {0} (ahora {1})",
		["mem_store_tt"] = "MS: guardar esta composición en la memoria\n(la comparación se activa al momento)",
		["mem_clear_tt"] = "MC: borrar la memoria",
		["mem_empty_tt"] = "MR: memoria vacía, guarda primero un escaneo con MS",
		["mem_recall_off_tt"] = "MR: comparar con la memoria\nMemoria: {0}, {1}",
		["mem_recall_on_tt"] = "MR: comparación ACTIVADA (clic para desactivar)\nLas filas muestran ahora menos memoria, el espectro marca en morado la parte guardada\nMemoria: {0}, {1}",
		["ex_tt"] = "El rendimiento completo necesita suficiente alcohol (no se consume):\nPasta de amanita onírica/sombría: como mucho 1/5 del alcohol del recipiente, 40-49 °C\nPasta de granos de café: alcohol >= 5 veces el 15 % de la pasta (se procesa el 20 % por segundo), o sea como mucho 4/3 del alcohol, desde 50 °C\nLa pasta procesada desaparece, así que puedes ir añadiendo más"
	};

	private static readonly Dictionary<string, string> PolishLabels = new Dictionary<string, string>
	{
		["empty"] = "Brak składników",
		["legend_water"] = "Ciecz",
		["legend_ingredient"] = "Aktywne składniki",
		["legend_other"] = "Inne",
		["legend_pollutant"] = "Zanieczyszczenia",
		["total_volume"] = "Łączna ilość: {0}",
		["scroll_hint"] = "Przewiń, by zobaczyć więcej",
		["component_tooltip"] = "{0}\n{1} ({2})",
		["amount_exact"] = "{0} µL",
		["pin"] = "Przypnij",
		["unpin"] = "Odepnij",
		["settings_title"] = "Ustawienia",
		["font_size"] = "Rozmiar czcionki",
		["row_spacing"] = "Odstęp wierszy",
		["fixed_height"] = "Stała wysokość obudowy",
		["shell_height"] = "Wysokość obudowy",
		["mode_fixed"] = "Tryb: stały",
		["mode_auto"] = "Tryb: auto",
		["evap_tooltip"] = "{0}: ciecz lotna\nParownik: odparowuje ją\nWykańczacz chemiczny: zablokowany, gdy ciecze lotne w pojemniku łącznie > 0,1 mL\nObecnie łącznie: {1} → {2}",
		["evap_blocks"] = "ZABLOKOWANY",
		["evap_ok"] = "nie zablokowany",
		["evap_row_hint"] = "Lotne / ciecz",
		["temp_title"] = "Temperatura",
		["temp_boil"] = "{0} wrze",
		["temp_microbe_slow"] = "{0}: -20 %/s",
		["temp_kill"] = "{0}: znika od razu",
		["temp_waste"] = "{0} -> zan. fizyczne",
		["temp_decay"] = "{0} rozkłada się",
		["temp_plant"] = "{0} -> materia roślinna",
		["rx_extract"] = "Ekstrakcja: {0}",
		["rx_extract_alcohol"] = "Ekstrakcja: {0} (alkohol)",
		["rx_extract_water"] = "Ekstrakcja: {0} (woda)",
		["rx_reaction"] = "Reakcja: {0}",
		["rx_done"] = "gotowe za {0}",
		["rx_long"] = "trwa > 1 h",
		["rx_full"] = "pełna wydajność",
		["rx_yield"] = "wydajność {0} z {1}",
		["rx_decay"] = "{0} rozkłada się",
		["rx_char"] = "Zwęglanie: {0} (tylko na sucho)",
		["temp_ash"] = "{0} spala się -> minerał",
		["rx_any_temp"] = "dowolna temperatura",
		["rx_tt_columns"] = "Kolumny: zmiana w najbliższej sekundzie · zmiana do końca reakcji",
		["rx_tt_solvent"] = "Wymaga (nie zużywa się): {0} {1}",
		["rx_tt_constant"] = "Dokładnie, sekunda po sekundzie według wzorów z gry, o ile temperatura się nie zmieni. Chłodzenie lub grzanie zmienia wynik.",
		["thr_chlorine_over"] = "Chlor usuwa to do 0,7 % (zostaje {0})",
		["thr_chlorine_under"] = "Poniżej 0,7 %: chlor już tego nie usuwa",
		["thr_fish"] = "Tilapia oczyszcza to do {0}",
		["temp_line"] = "{0}: {1}",
		["pin_click"] = "Kliknij: przypnij / odepnij",
		["tank_water_min"] = "(wymaga > {0})",
		["tank_tt_fish"] = "Akwarium: {0} ryb oczyszczających\nOdpady na noc: {1} (najpierw z wody)\nOczyszczanie na noc: po {2} metali ciężkich, zanieczyszczeń chem. i fiz.",
		["tank_tt_ok"] = "Po odpadach zostaje woda: oczyszczanie dziś w nocy",
		["tank_tt_starved"] = "Za mało wody: odpady ({0}) zużywają całą, dziś w nocy BRAK oczyszczania",
		["tank_tt_max"] = "Powyżej {0} wody próg resztkowy spowalnia dzisiejsze oczyszczanie",
		["tank_tt_floor"] = "Mniej wody = niższy próg (metale ciężkie 0,25 %, chem. 0,16 %, fiz. 0,07 % wody)",
		["tank_tt_removed"] = "Ryby usuną dziś w nocy: {0}\nPróg przy tej ilości wody: {1}",
		["ex_alcohol_max"] = "(maks.: grzyb {0} · kawa {1})",
		["ex_free"] = "jeszcze {0} papki",
		["ex_over"] = "{0} papki za dużo",
		["ex_mush_max"] = "(maks. {0})",
		["show_changes"] = "Pokaż zmiany",
		["show_changes_tt"] = "Za każdym wierszem: o ile zmienił się od ostatniego skanu, na sekundę (skaner mierzy raz na sekundę)",
		["slow_change_fade"] = "Powolne wygaszanie",
		["slow_change_fade_tt"] = "Wł.: zmiana jest czytelna przez 4 s\nWył.: gaśnie do następnego skanu",
		["change_rate"] = "{0}/s",
		["change_tt"] = "Ostatni skan: {0}/s",
		["mem_delta"] = "M {0}",
		["mem_row_tt"] = "Pamięć: {0} (teraz {1})",
		["mem_store_tt"] = "MS: zapisz ten skład w pamięci\n(porównanie włącza się od razu)",
		["mem_clear_tt"] = "MC: wyczyść pamięć",
		["mem_empty_tt"] = "MR: pamięć pusta, najpierw zapisz skan przez MS",
		["mem_recall_off_tt"] = "MR: porównaj z pamięcią\nPamięć: {0}, {1}",
		["mem_recall_on_tt"] = "MR: porównanie WŁĄCZONE (kliknij, by wyłączyć)\nWiersze pokazują teraz minus pamięć, widmo zaznacza zapisaną część na fioletowo\nPamięć: {0}, {1}",
		["ex_tt"] = "Pełna wydajność wymaga dość alkoholu (nie zużywa się):\nPapka ze snówki/koszmarówki: najwyżej 1/5 alkoholu w pojemniku, 40-49 °C\nPapka z ziaren kawy: alkohol >= 5x 15 % papki (na sekundę przetwarzane jest 20 %), czyli najwyżej 4/3 alkoholu, od 50 °C\nPrzetworzona papka znika, więc można stopniowo dolewać"
	};

	private static readonly Dictionary<string, string> RussianLabels = new Dictionary<string, string>
	{
		["empty"] = "Нет компонентов",
		["legend_water"] = "Жидкость",
		["legend_ingredient"] = "Активные вещества",
		["legend_other"] = "Прочее",
		["legend_pollutant"] = "Загрязнения",
		["total_volume"] = "Общий объём: {0}",
		["scroll_hint"] = "Прокрутите, чтобы увидеть больше",
		["component_tooltip"] = "{0}\n{1} ({2})",
		["amount_exact"] = "{0} µL",
		["pin"] = "Закрепить",
		["unpin"] = "Открепить",
		["settings_title"] = "Настройки",
		["font_size"] = "Размер шрифта",
		["row_spacing"] = "Интервал строк",
		["fixed_height"] = "Фиксированная высота корпуса",
		["shell_height"] = "Высота корпуса",
		["mode_fixed"] = "Режим: фикс.",
		["mode_auto"] = "Режим: авто",
		["evap_tooltip"] = "{0}: летучая жидкость\nИспаритель: выпаривает её\nУпаковщик химической продукции: заблокирован, если летучих жидкостей в контейнере в сумме > 0,1 mL\nСейчас всего: {1} → {2}",
		["evap_blocks"] = "ЗАБЛОКИРОВАН",
		["evap_ok"] = "не заблокирован",
		["evap_row_hint"] = "Летучее / жидкость",
		["temp_title"] = "Температура",
		["temp_boil"] = "{0} кипит",
		["temp_microbe_slow"] = "{0}: -20 %/s",
		["temp_kill"] = "{0}: сразу исчезает",
		["temp_waste"] = "{0} -> физ. загрязн.",
		["temp_decay"] = "{0} разлагается",
		["temp_plant"] = "{0} -> раст. масса",
		["rx_extract"] = "Экстракция: {0}",
		["rx_extract_alcohol"] = "Экстракция: {0} (алкоголь)",
		["rx_extract_water"] = "Экстракция: {0} (вода)",
		["rx_reaction"] = "Реакция: {0}",
		["rx_done"] = "готово через {0}",
		["rx_long"] = "идёт > 1 ч",
		["rx_full"] = "полный выход",
		["rx_yield"] = "выход {0} из {1}",
		["rx_decay"] = "{0} разлагается",
		["rx_char"] = "Обугливание: {0} (только сухое)",
		["temp_ash"] = "{0} сгорает -> минерал",
		["rx_any_temp"] = "любая температура",
		["rx_tt_columns"] = "Столбцы: изменение за следующую секунду · изменение до конца реакции",
		["rx_tt_solvent"] = "Нужно (не расходуется): {0} {1}",
		["rx_tt_constant"] = "Точный расчёт секунда за секундой по формулам игры, пока температура не меняется. Охлаждение или нагрев меняют результат.",
		["thr_chlorine_over"] = "Хлор удаляет это до 0,7 % (осталось {0})",
		["thr_chlorine_under"] = "Ниже 0,7 %: хлор это больше не удаляет",
		["thr_fish"] = "Тиляпия очищает до {0}",
		["temp_line"] = "{0}: {1}",
		["pin_click"] = "Щелчок: закрепить / открепить",
		["tank_water_min"] = "(нужно > {0})",
		["tank_tt_fish"] = "Бак: рыб-чистильщиков: {0}\nОтходы за ночь: {1} (сначала за счёт воды)\nОчистка за ночь: по {2} тяжёлых металлов, хим. и физ. загрязнений",
		["tank_tt_ok"] = "После отходов вода остаётся: этой ночью будет очистка",
		["tank_tt_starved"] = "Мало воды: отходы ({0}) расходуют её всю, этой ночью очистки НЕ будет",
		["tank_tt_max"] = "Больше {0} воды: остаточный порог замедляет очистку этой ночью",
		["tank_tt_floor"] = "Меньше воды = ниже порог (тяжёлые металлы 0,25 %, хим. 0,16 %, физ. 0,07 % от воды)",
		["tank_tt_removed"] = "Рыбы уберут этой ночью: {0}\nПорог при этом объёме воды: {1}",
		["ex_alcohol_max"] = "(макс.: гриб {0} · кофе {1})",
		["ex_free"] = "ещё {0} пасты",
		["ex_over"] = "лишней пасты: {0}",
		["ex_mush_max"] = "(макс. {0})",
		["show_changes"] = "Показывать изменения",
		["show_changes_tt"] = "За каждой строкой: насколько она изменилась с прошлого скана, в секунду (сканер измеряет раз в секунду)",
		["slow_change_fade"] = "Медленное затухание",
		["slow_change_fade_tt"] = "Вкл.: изменение видно 4 с\nВыкл.: оно гаснет до следующего скана",
		["change_rate"] = "{0}/s",
		["change_tt"] = "Прошлый скан: {0}/s",
		["mem_delta"] = "M {0}",
		["mem_row_tt"] = "Память: {0} (сейчас {1})",
		["mem_store_tt"] = "MS: сохранить этот состав в память\n(сравнение включится сразу)",
		["mem_clear_tt"] = "MC: очистить память",
		["mem_empty_tt"] = "MR: память пуста, сначала сохраните скан через MS",
		["mem_recall_off_tt"] = "MR: сравнить с памятью\nПамять: {0}, {1}",
		["mem_recall_on_tt"] = "MR: сравнение ВКЛЮЧЕНО (щелчок выключает)\nСтроки показывают «сейчас минус память», спектр отмечает сохранённую часть фиолетовым\nПамять: {0}, {1}",
		["ex_tt"] = "Для полного выхода нужно достаточно алкоголя (он не расходуется):\nПаста из сонников/кошмарников: не больше 1/5 алкоголя в контейнере, 40-49 °C\nПаста из кофейных зёрен: алкоголь >= 5x от 15 % пасты (в секунду перерабатывается 20 %), то есть не больше 4/3 алкоголя, от 50 °C\nПереработанная паста исчезает, так что можно постепенно подливать ещё"
	};

	private static readonly Dictionary<string, string> JapaneseLabels = new Dictionary<string, string>
	{
		["empty"] = "成分なし",
		["legend_water"] = "液体",
		["legend_ingredient"] = "有効成分",
		["legend_other"] = "その他の成分",
		["legend_pollutant"] = "汚染物質",
		["total_volume"] = "合計の量：{0}",
		["scroll_hint"] = "スクロールで他の成分を表示",
		["component_tooltip"] = "{0}\n{1}（{2}）",
		["amount_exact"] = "{0} uL",
		["pin"] = "固定",
		["unpin"] = "固定解除",
		["settings_title"] = "設定",
		["font_size"] = "成分の文字サイズ",
		["row_spacing"] = "行間",
		["fixed_height"] = "本体の高さを固定",
		["shell_height"] = "本体の高さ",
		["mode_fixed"] = "モード：固定",
		["mode_auto"] = "モード：自動",
		["evap_tooltip"] = "{0}：蒸発する液体\nエバポレーター：蒸発させる\n化学フィニッシャー：容器内の蒸発する液体が合計 0.1 mL を超えると使えない\n現在の合計：{1} → {2}",
		["evap_blocks"] = "使用不可",
		["evap_ok"] = "使用可",
		["evap_row_hint"] = "蒸発する / 液体",
		["temp_title"] = "温度",
		["temp_boil"] = "{0} 沸騰",
		["temp_microbe_slow"] = "{0}：-20 %/s",
		["temp_kill"] = "{0}：即座に消滅",
		["temp_waste"] = "{0} -> 物理汚染",
		["temp_decay"] = "{0} 劣化",
		["temp_plant"] = "{0} -> 植物性物質",
		["rx_extract"] = "抽出：{0}",
		["rx_extract_alcohol"] = "抽出：{0}（アルコール）",
		["rx_extract_water"] = "抽出：{0}（水）",
		["rx_reaction"] = "反応：{0}",
		["rx_done"] = "あと {0} で完了",
		["rx_long"] = "1 時間超",
		["rx_full"] = "最大収量",
		["rx_yield"] = "収量 {0}（最大 {1}）",
		["rx_decay"] = "{0} 分解",
		["rx_char"] = "炭化：{0}（乾燥時のみ）",
		["temp_ash"] = "{0} 燃焼 -> ミネラル",
		["rx_any_temp"] = "温度を問わない",
		["rx_tt_columns"] = "列：次の 1 秒の変化 · 反応終了までの変化",
		["rx_tt_solvent"] = "必要（消費されない）：{0} {1}",
		["rx_tt_constant"] = "温度が変わらない限り、ゲームの計算式で 1 秒ごとに正確に計算。冷却や加熱で結果が変わる。",
		["thr_chlorine_over"] = "塩素で 0.7 % まで除去（残り {0}）",
		["thr_chlorine_under"] = "0.7 % 未満：塩素ではもう除去されない",
		["thr_fish"] = "ティラピアが {0} まで浄化",
		["temp_line"] = "{0}：{1}",
		["pin_click"] = "クリック：固定 / 固定解除",
		["tank_water_min"] = "（{0} 超が必要）",
		["tank_tt_fish"] = "水槽：浄化する魚 {0} 匹\n1 晩の排泄物：{1}（まず水から差し引かれる）\n1 晩の浄化：重金属・化学汚染・物理汚染をそれぞれ {2}",
		["tank_tt_ok"] = "排泄物の後も水が残る：今夜は浄化される",
		["tank_tt_starved"] = "水が足りない：排泄物（{0}）で水がすべてなくなり、今夜は浄化されない",
		["tank_tt_max"] = "水が {0} を超えると、残留下限が今夜の浄化を遅くする",
		["tank_tt_floor"] = "水が少ない = 下限が低い（水に対して重金属 0.25 %、化学 0.16 %、物理 0.07 %）",
		["tank_tt_removed"] = "今夜魚が除去する量：{0}\nこの水量での下限：{1}",
		["ex_alcohol_max"] = "（上限：キノコ {0} · コーヒー豆 {1}）",
		["ex_free"] = "あと {0} 投入可",
		["ex_over"] = "{0} 入れすぎ",
		["ex_mush_max"] = "（上限 {0}）",
		["show_changes"] = "変化を表示",
		["show_changes_tt"] = "各行の後ろ：前回のスキャンからの 1 秒あたりの変化量（スキャナーは 1 秒に 1 回測定）",
		["slow_change_fade"] = "ゆっくり消す",
		["slow_change_fade_tt"] = "オン：変化が 4 秒間読める\nオフ：次のスキャンまでに消える",
		["change_rate"] = "{0}/s",
		["change_tt"] = "前回のスキャン：{0}/s",
		["mem_delta"] = "M {0}",
		["mem_row_tt"] = "メモリー：{0}（現在 {1}）",
		["mem_store_tt"] = "MS：この組成をメモリーに保存\n（すぐに比較がオンになる）",
		["mem_clear_tt"] = "MC：メモリーを消去",
		["mem_empty_tt"] = "MR：メモリーが空です。先に MS でスキャンを保存してください",
		["mem_recall_off_tt"] = "MR：メモリーと比較\nメモリー：{0}、{1}",
		["mem_recall_on_tt"] = "MR：比較オン（クリックでオフ）\n各行は現在からメモリーを引いた値、スペクトルは保存分を紫で表示\nメモリー：{0}、{1}",
		["ex_tt"] = "最大収量には十分なアルコールが必要（消費されない）：\nつぶしたドリーム/ナイトメアキノコ：容器内のアルコールの 1/5 まで、40-49 °C\nつぶしたコーヒー豆：アルコール >= つぶした豆の 15 % の 5 倍（1 秒に 20 % を処理）、つまりアルコールの 4/3 まで、50 °C 以上\n処理された分は消えるので、少しずつ追加できる"
	};

	private static readonly Dictionary<string, Dictionary<string, string>> LabelsByLanguage = new Dictionary<string, Dictionary<string, string>>
	{
		["zh"] = Labels,
		["en"] = EnglishLabels,
		["de"] = GermanLabels,
		["fr"] = FrenchLabels,
		["es"] = SpanishLabels,
		["pl"] = PolishLabels,
		["ru"] = RussianLabels,
		["ja"] = JapaneseLabels
	};

	/// <summary>Languages that write 0,5 instead of 0.5.</summary>
	private static readonly HashSet<string> DecimalCommaLanguages = new HashSet<string> { "de", "fr", "es", "pl", "ru" };

	/// <summary>Base language of the game's locale ("zh-Hans" -> "zh"); "zh" until the game reports its locale.</summary>
	private static string labelLanguage = "zh";

	private static Dictionary<string, string> CurrentLabels => LabelsByLanguage.TryGetValue(labelLanguage, out var labels) ? labels : EnglishLabels;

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
			int cut = code.IndexOfAny(new[] { '-', '_' });
			labelLanguage = (cut > 0 ? code.Substring(0, cut) : code).ToLowerInvariant();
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
		if (!CurrentLabels.TryGetValue(key, out var value) && !EnglishLabels.TryGetValue(key, out value))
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
			// A saved name is replaced only while it is still the game's default name (as stored in Chinese or
			// English); a name the player typed stays as it is.
			string chinese = TableEntry(tableName, key, "zh");
			string english = TableEntry(tableName, key, "en");
			if (original != chinese && original != english)
			{
				return original;
			}
			Locale selected = LocalizationSettings.SelectedLocale;
			string current = (selected != null) ? TableEntry(tableName, key, selected.Identifier.Code) : null;
			string text = string.IsNullOrEmpty(current) ? english : current;
			return string.IsNullOrEmpty(text) ? original : text;
		}
		catch
		{
			return original;
		}
	}

	/// <summary>One entry of a string table in the given locale; null while the table is not loaded.</summary>
	private static string TableEntry(string tableName, string key, string localeCode)
	{
		Locale locale = LocalizationSettings.AvailableLocales.GetLocale((LocaleIdentifier)localeCode);
		if (locale == null)
		{
			return null;
		}
		AsyncOperationHandle<StringTable> table = LocalizationSettings.StringDatabase.GetTableAsync((TableReference)tableName, locale);
		if (!table.IsDone || table.Result == null)
		{
			return null;
		}
		return table.Result.GetEntry(key)?.Value;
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
		return DecimalCommaLanguages.Contains(labelLanguage) ? text.Replace('.', ',') : text;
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
