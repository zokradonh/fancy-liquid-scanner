using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace FancyLiquidScanner;

/// <summary>
/// Extension point for other mods: add your own reactions ("recipes") and row hints to the scanner.
///
/// Postfix <see cref="Collect"/> with Harmony. The signature only uses BCL types, so your mod needs
/// NO reference to this DLL and keeps working when the scanner mod is not installed:
/// <code>
///   MethodInfo target = AccessTools.Method("FancyLiquidScanner.ScannerRecipes:Collect");
///   if (target != null)
///       new Harmony("my.mod.scanner").Patch(target, postfix: new HarmonyMethod(typeof(MyHook), nameof(MyHook.Postfix)));
///
///   static void Postfix(IReadOnlyDictionary&lt;string, long&gt; amountsUl, double temperatureC,
///                       Action&lt;string, float, float, string&gt; addReaction,
///                       Action&lt;string, string, string, bool&gt; addHint)
///   {
///       if (!amountsUl.TryGetValue("metal_powder", out long powder)) return;
///       addReaction("metal_powder", 60f, 80f, "Reaction: reducing agent");
///       addHint("acid", "(10 mL too much)", "Extra acid turns powder into heavy metal", true);
///   }
/// </code>
///
/// Since API 2 a mod can also give its reaction an exact forecast card, like the game's own reactions:
/// postfix <see cref="CollectForecasts"/> and pass a step function that mirrors one second of your reaction.
/// The scanner runs it in the same per-second loop, after the game's reactions (as a postfix on
/// ChemicalHelper.HandleTemperatureReaction runs), so mixed containers are forecast correctly too.
/// While the card is shown, the strip ranges you added for the same subject are replaced by it.
///
/// Patch it once all mods are loaded (for example from ModHook.OnGameLoadedInit): the load order of mod
/// DLLs is not fixed, so the type may not exist yet while your own mod initializes.
/// An exception in a postfix is caught and logged; it never breaks the scanner.
/// </summary>
public static class ScannerRecipes
{
	/// <summary>Bumped when the signature of <see cref="Collect"/> changes.</summary>
	public const int ApiVersion = 2;

	/// <summary>
	/// Called on every scan (about once per second) while a scanner is open. Empty on purpose: postfix it.
	/// </summary>
	/// <param name="amountsUl">Liquid identifier -> µL in the scanned container (only entries above 0).</param>
	/// <param name="temperatureC">Container temperature in °C, NaN when the container has none.</param>
	/// <param name="addReaction">(subjectId, fromC, toC, text): an entry on the temperature strip.
	/// toC &gt; fromC draws a reaction range, toC == fromC a single tick. The subject's spectrum column
	/// lists it in its tooltip.</param>
	/// <param name="addHint">(liquidId, suffix, tooltip, warn): short suffix behind the row's volume
	/// (green, red when warn) plus extra tooltip lines for that row. suffix or tooltip may be null.</param>
	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void Collect(IReadOnlyDictionary<string, long> amountsUl, double temperatureC, Action<string, float, float, string> addReaction, Action<string, string, string, bool> addHint)
	{
	}

	/// <summary>
	/// API 2. Called on every scan before the forecast. Empty on purpose: postfix it and call
	/// <paramref name="addForecast"/> once per reaction of your mod.
	/// </summary>
	/// <param name="addForecast">(key, subjectId, productId, title, tooltip, fromC, toC, step):
	/// key is a stable id of your reaction (e.g. "mymod.powder"); subject is the processed liquid, product
	/// the main output (listed first). title may be null ("Reaction: product"), tooltip null or extra lines.
	/// fromC..toC is the temperature range shown in the card's tooltip.
	/// step(amountsUl, temperatureC, deltaUl): one second of the reaction on the given amounts (do not
	/// change them); write the signed changes in µL into deltaUl and return true, or return false when
	/// nothing happens. The scanner applies the changes and calls the step again for the next second.
	/// The step is a pure calculation, called up to 3600 times per scan: it must not touch the game
	/// (no items, tags, money, sounds, random numbers). Share the arithmetic with your real reaction
	/// instead of calling the reaction itself.</param>
	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void CollectForecasts(Action<string, string, string, string, string, float, float, Func<IReadOnlyDictionary<string, long>, double, IDictionary<string, long>, bool>> addForecast)
	{
	}

	private static float nextWarning;

	/// <summary>Rate-limited warning for failing extensions (postfixes or forecast steps).</summary>
	internal static void Warn(Exception ex)
	{
		if (Time.realtimeSinceStartup >= nextWarning)
		{
			nextWarning = Time.realtimeSinceStartup + 60f;
			Debug.LogWarning("[FancyLiquidScanner] A scanner recipe extension failed: " + ex);
		}
	}

	internal static RecipeResult Run(IReadOnlyList<ComponentRow> rows, double? temperature)
	{
		RecipeResult result = new RecipeResult();
		Dictionary<string, long> amounts = new Dictionary<string, long>();
		foreach (ComponentRow row in rows)
		{
			if (row.AmountUl > 0)
			{
				amounts[row.Identifier] = row.AmountUl;
			}
		}
		try
		{
			Collect(amounts, temperature ?? double.NaN, result.AddReaction, result.AddHint);
		}
		catch (Exception ex)
		{
			Warn(ex);
		}
		try
		{
			CollectForecasts(result.AddForecast);
		}
		catch (Exception ex)
		{
			Warn(ex);
		}
		return result;
	}
}

/// <summary>What the <see cref="ScannerRecipes.Collect"/> postfixes added during one scan.</summary>
internal sealed class RecipeResult
{
	internal struct Reaction
	{
		internal string Subject;

		internal float From;

		internal float To;

		internal string Text;
	}

	internal struct Hint
	{
		internal string Suffix;

		internal string Tooltip;

		internal bool Warn;
	}

	/// <summary>A reaction model added through <see cref="ScannerRecipes.CollectForecasts"/>.</summary>
	internal sealed class Forecast
	{
		internal string Key;

		internal string Subject;

		internal string Product;

		internal string Title;

		internal string Tooltip;

		internal float From;

		internal float To;

		internal Func<IReadOnlyDictionary<string, long>, double, IDictionary<string, long>, bool> Step;
	}

	internal static readonly RecipeResult Empty = new RecipeResult();

	internal readonly List<Reaction> Reactions = new List<Reaction>();

	internal readonly List<Forecast> Forecasts = new List<Forecast>();

	internal void AddForecast(string key, string subject, string product, string title, string tooltip, float fromC, float toC, Func<IReadOnlyDictionary<string, long>, double, IDictionary<string, long>, bool> step)
	{
		if (string.IsNullOrEmpty(key) || string.IsNullOrEmpty(subject) || step == null || Forecasts.Exists((Forecast f) => f.Key == key))
		{
			return;
		}
		Forecasts.Add(new Forecast
		{
			Key = key,
			Subject = subject,
			Product = product,
			Title = title,
			Tooltip = tooltip,
			From = fromC,
			To = (float.IsNaN(toC) || toC < fromC) ? fromC : toC,
			Step = step
		});
	}

	/// <summary>Key of a mod forecast for this subject, null when there is none.</summary>
	internal string ForecastKey(string subject)
	{
		Forecast forecast = Forecasts.Find((Forecast f) => f.Subject == subject);
		return forecast?.Key;
	}

	private readonly Dictionary<string, List<Hint>> hints = new Dictionary<string, List<Hint>>();

	internal void AddReaction(string subject, float fromC, float toC, string text)
	{
		if (string.IsNullOrEmpty(subject) || string.IsNullOrEmpty(text) || float.IsNaN(fromC))
		{
			return;
		}
		Reactions.Add(new Reaction
		{
			Subject = subject,
			From = fromC,
			To = (float.IsNaN(toC) || toC < fromC) ? fromC : toC,
			Text = text
		});
	}

	internal void AddHint(string liquidId, string suffix, string tooltip, bool warn)
	{
		if (string.IsNullOrEmpty(liquidId) || (string.IsNullOrEmpty(suffix) && string.IsNullOrEmpty(tooltip)))
		{
			return;
		}
		if (!hints.TryGetValue(liquidId, out var list))
		{
			list = hints[liquidId] = new List<Hint>();
		}
		list.Add(new Hint { Suffix = suffix, Tooltip = tooltip, Warn = warn });
	}

	/// <summary>Rich-text suffix for the row, empty when nothing was added.</summary>
	internal string Suffix(string id, string okColor, string warnColor)
	{
		if (!hints.TryGetValue(id, out var list))
		{
			return string.Empty;
		}
		string text = string.Empty;
		foreach (Hint hint in list)
		{
			if (!string.IsNullOrEmpty(hint.Suffix))
			{
				text += " <color=#" + (hint.Warn ? warnColor : okColor) + ">" + hint.Suffix + "</color>";
			}
		}
		return text;
	}

	internal string Tooltip(string id)
	{
		if (!hints.TryGetValue(id, out var list))
		{
			return string.Empty;
		}
		string text = string.Empty;
		foreach (Hint hint in list)
		{
			if (!string.IsNullOrEmpty(hint.Tooltip))
			{
				text += "\n\n" + hint.Tooltip;
			}
		}
		return text;
	}
}
