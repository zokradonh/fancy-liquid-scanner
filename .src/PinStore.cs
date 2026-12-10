using System;
using System.Collections.Generic;
using UnityEngine;

namespace FancyLiquidScanner;

/// <summary>
/// Pinned liquids, one list per scanner, kept in Unity's PlayerPrefs under a key namespaced by the mod id
/// (&lt;mod id&gt;.pins.&lt;scanner&gt;). They used to be string settings, which the game's mod menu showed as
/// editable text fields, and in 1.4.0 a file of their own, which needed the "files" capability.
/// PlayerPrefs keeps them out of the mod menu without touching the file system.
/// </summary>
internal static class PinStore
{
	internal const string Chemical = "chemical";

	internal const string Water = "water";

	private static string Key(string scanner) => L10n.ModId + ".pins." + scanner;

	internal static List<string> Load(string scanner)
	{
		try
		{
			return Parse(PlayerPrefs.GetString(Key(scanner), string.Empty));
		}
		catch (Exception exception)
		{
			Debug.LogWarning("[FancyLiquidScanner] Could not read pins: " + exception.Message);
			return new List<string>();
		}
	}

	internal static void Save(string scanner, List<string> pins)
	{
		try
		{
			PlayerPrefs.SetString(Key(scanner), string.Join("|", pins.ConvertAll(Uri.EscapeDataString)));
			PlayerPrefs.Save();
		}
		catch (Exception exception)
		{
			Debug.LogWarning("[FancyLiquidScanner] Could not save pins: " + exception.Message);
		}
	}

	private static List<string> Parse(string value)
	{
		List<string> result = new List<string>();
		foreach (string part in (value ?? string.Empty).Split('|'))
		{
			if (part.Length > 0)
			{
				string id = Uri.UnescapeDataString(part);
				if (!result.Contains(id))
				{
					result.Add(id);
				}
			}
		}
		return result;
	}
}
