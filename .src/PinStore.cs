using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEngine;

namespace FancyLiquidScanner;

/// <summary>
/// Pinned liquids, one list per scanner, kept in their own small file next to the mod's settings
/// (ModConfigs/&lt;mod id&gt;.pins.txt). They used to be string settings, which the game's mod menu showed
/// as editable text fields.
/// </summary>
internal static class PinStore
{
	internal const string Chemical = "chemical";

	internal const string Water = "water";

	private static Dictionary<string, List<string>> lists;

	private static string FilePath => Path.Combine(ModConfig.RootFolder, L10n.ModId + ".pins.txt");

	internal static List<string> Load(string scanner)
	{
		EnsureLoaded();
		return lists.TryGetValue(scanner, out var list) ? new List<string>(list) : new List<string>();
	}

	internal static void Save(string scanner, List<string> pins)
	{
		EnsureLoaded();
		lists[scanner] = new List<string>(pins);
		Write();
	}

	/// <summary>Once, before the settings are loaded: take the pins out of the old settings file.</summary>
	internal static void MigrateFrom(string settingsFile)
	{
		try
		{
			if (File.Exists(FilePath) || !File.Exists(settingsFile))
			{
				return;
			}
			string json = File.ReadAllText(settingsFile);
			lists = new Dictionary<string, List<string>>
			{
				[Chemical] = Parse(Find(json, "chemical_pins")),
				[Water] = Parse(Find(json, "water_pins"))
			};
			if (lists[Chemical].Count + lists[Water].Count > 0)
			{
				Write();
			}
		}
		catch (Exception exception)
		{
			Debug.LogWarning("[FancyLiquidScanner] Could not take over the old pins: " + exception.Message);
		}
	}

	private static string Find(string json, string key)
	{
		Match match = Regex.Match(json, "\"" + key + "\"\\s*:\\s*\"([^\"]*)\"");
		return match.Success ? match.Groups[1].Value : string.Empty;
	}

	private static void EnsureLoaded()
	{
		if (lists != null)
		{
			return;
		}
		lists = new Dictionary<string, List<string>>();
		try
		{
			if (!File.Exists(FilePath))
			{
				return;
			}
			foreach (string line in File.ReadAllLines(FilePath))
			{
				int eq = line.IndexOf('=');
				if (eq > 0)
				{
					lists[line.Substring(0, eq).Trim()] = Parse(line.Substring(eq + 1));
				}
			}
		}
		catch (Exception exception)
		{
			Debug.LogWarning("[FancyLiquidScanner] Could not read pins: " + exception.Message);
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

	private static void Write()
	{
		try
		{
			System.IO.Directory.CreateDirectory(ModConfig.RootFolder);
			List<string> lines = new List<string>();
			foreach (KeyValuePair<string, List<string>> pair in lists)
			{
				lines.Add(pair.Key + "=" + string.Join("|", pair.Value.ConvertAll(Uri.EscapeDataString)));
			}
			File.WriteAllLines(FilePath, lines);
		}
		catch (Exception exception)
		{
			Debug.LogWarning("[FancyLiquidScanner] Could not save pins: " + exception.Message);
		}
	}
}
