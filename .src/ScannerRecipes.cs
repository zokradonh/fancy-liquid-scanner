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
/// Patch it once all mods are loaded (for example from ModHook.OnGameLoadedInit): the load order of mod
/// DLLs is not fixed, so the type may not exist yet while your own mod initializes.
/// An exception in a postfix is caught and logged; it never breaks the scanner.
/// </summary>
public static class ScannerRecipes
{
	/// <summary>Bumped when the signature of <see cref="Collect"/> changes.</summary>
	public const int ApiVersion = 1;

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

	private static float nextWarning;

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
			if (Time.realtimeSinceStartup >= nextWarning)
			{
				nextWarning = Time.realtimeSinceStartup + 60f;
				Debug.LogWarning("[FancyLiquidScanner] A scanner recipe extension failed: " + ex);
			}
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

	internal static readonly RecipeResult Empty = new RecipeResult();

	internal readonly List<Reaction> Reactions = new List<Reaction>();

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
