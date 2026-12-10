using System.Collections.Generic;
using HarmonyLib;

namespace FancyLiquidScanner;

/// <summary>
/// What the chemistry itself changed in a scanned container. Every container runs
/// ChemicalHelper.HandleTemperatureReaction once per second (all reactions, degradation and boiling
/// go through it), so the amounts before and after that call are exactly the reaction's share;
/// pouring, pipetting and machines filling or draining happen outside it and are not counted.
/// Only containers an open scanner is watching are measured.
/// </summary>
internal static class ReactionLog
{
	private static readonly Dictionary<GameItem, Dictionary<string, long>> pending = new Dictionary<GameItem, Dictionary<string, long>>();

	internal static void Watch(GameItem item)
	{
		if (item != null)
		{
			pending[item] = new Dictionary<string, long>();
		}
	}

	internal static void Unwatch(GameItem item)
	{
		if (item != null)
		{
			pending.Remove(item);
		}
	}

	/// <summary>The reaction deltas (µL per liquid) since the last call, then starts counting anew.</summary>
	internal static Dictionary<string, long> Take(GameItem item)
	{
		if (item == null || !pending.TryGetValue(item, out Dictionary<string, long> deltas))
		{
			return new Dictionary<string, long>();
		}
		pending[item] = new Dictionary<string, long>();
		return deltas;
	}

	internal static bool IsWatched(GameItem item)
	{
		return item != null && pending.ContainsKey(item);
	}

	internal static void Record(GameItem item, Dictionary<string, long> before, Dictionary<string, long> after)
	{
		if (!pending.TryGetValue(item, out Dictionary<string, long> deltas))
		{
			return;
		}
		HashSet<string> ids = new HashSet<string>(before.Keys);
		ids.UnionWith(after.Keys);
		foreach (string id in ids)
		{
			before.TryGetValue(id, out long was);
			after.TryGetValue(id, out long now);
			if (now != was)
			{
				deltas.TryGetValue(id, out long sum);
				deltas[id] = sum + (now - was);
			}
		}
	}
}

[HarmonyPatch(typeof(ChemicalHelper), "HandleTemperatureReaction")]
internal static class ReactionPatch
{
	[HarmonyPrepare]
	private static bool Prepare()
	{
		return ModEntry.PatchesReady;
	}

	[HarmonyPrefix]
	private static void Prefix(GameItem container, out Dictionary<string, long> __state)
	{
		__state = ReactionLog.IsWatched(container) ? ChangeTracker.Amounts(CompositionSnapshot.Capture(container)) : null;
	}

	[HarmonyPostfix]
	private static void Postfix(GameItem container, Dictionary<string, long> __state)
	{
		if (__state != null)
		{
			ReactionLog.Record(container, __state, ChangeTracker.Amounts(CompositionSnapshot.Capture(container)));
		}
	}
}
