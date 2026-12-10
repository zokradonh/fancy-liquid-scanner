using System;
using System.Collections.Generic;
using UnityEngine;

namespace FancyLiquidScanner;

/// <summary>
/// Live changes between two scans of the same container: "+12.00 mL/s" behind a row, fading out.
/// The game rescans an open scanner once per second (ChemScannerUIManager.CallFunctionWhileCondition),
/// so the rate is the difference to the previous scan divided by the game time in between.
/// </summary>
internal sealed class ChangeTracker
{
	internal struct Change
	{
		internal double RatePerSecond;

		internal float At;

		internal float Duration;
	}

	/// <summary>Slow fade: the change stays readable for a few scans.</summary>
	internal const float SlowFade = 4f;

	private GameItem item;

	private CompositionSnapshot lastSnapshot;

	private Dictionary<string, long> baseline = new Dictionary<string, long>();

	private float baselineTime;

	private readonly Dictionary<string, Change> changes = new Dictionary<string, Change>();

	internal IEnumerable<string> ActiveIds
	{
		get
		{
			float now = Time.time;
			foreach (KeyValuePair<string, Change> pair in changes)
			{
				if (Alpha(pair.Value, now) > 0f)
				{
					yield return pair.Key;
				}
			}
		}
	}

	internal void Sample(GameItem scanned, CompositionSnapshot snapshot, bool slowFade)
	{
		if (snapshot == null || snapshot == lastSnapshot)
		{
			// A re-render of the same scan (settings, pins): nothing new measured.
			return;
		}
		float now = Time.time;
		Dictionary<string, long> amounts = Amounts(snapshot);
		if (scanned != item || scanned == null)
		{
			item = scanned;
			lastSnapshot = snapshot;
			baseline = amounts;
			baselineTime = now;
			changes.Clear();
			return;
		}
		float dt = now - baselineTime;
		if (dt < 0.25f)
		{
			// Open() refreshes twice in the same frame; keep the older baseline.
			return;
		}
		lastSnapshot = snapshot;
		HashSet<string> ids = new HashSet<string>(baseline.Keys);
		ids.UnionWith(amounts.Keys);
		foreach (string id in ids)
		{
			baseline.TryGetValue(id, out long before);
			amounts.TryGetValue(id, out long after);
			if (after != before)
			{
				changes[id] = new Change
				{
					RatePerSecond = (after - before) / (double)dt,
					At = now,
					Duration = slowFade ? SlowFade : Mathf.Clamp(dt, 0.5f, 3f)
				};
			}
		}
		baseline = amounts;
		baselineTime = now;
	}

	internal bool TryGet(string id, out Change change, out float alpha)
	{
		alpha = 0f;
		if (!changes.TryGetValue(id, out change))
		{
			return false;
		}
		alpha = Alpha(change, Time.time);
		return alpha > 0f;
	}

	/// <summary>Full strength for the first third, then a linear fade.</summary>
	internal static float Alpha(Change change, float now)
	{
		float t = (now - change.At) / Mathf.Max(0.1f, change.Duration);
		if (t < 0f)
		{
			return 1f;
		}
		if (t >= 1f)
		{
			return 0f;
		}
		return (t < 0.33f) ? 1f : (1f - (t - 0.33f) / 0.67f);
	}

	internal static Dictionary<string, long> Amounts(CompositionSnapshot snapshot)
	{
		Dictionary<string, long> amounts = new Dictionary<string, long>();
		if (snapshot != null)
		{
			foreach (ComponentRow row in snapshot.Rows)
			{
				if (row.AmountUl > 0)
				{
					amounts[row.Identifier] = row.AmountUl;
				}
			}
		}
		return amounts;
	}
}

/// <summary>
/// Calculator-style memory, shared by both scanners: MS stores the current composition, MR toggles the
/// comparison of whatever is scanned now against it, MC clears it.
/// </summary>
internal static class ScannerMemory
{
	private static Dictionary<string, long> amounts;

	internal static bool HasValue => amounts != null;

	internal static bool Compare { get; private set; }

	internal static string Label { get; private set; } = string.Empty;

	internal static long TotalUl { get; private set; }

	internal static IReadOnlyDictionary<string, long> Amounts => amounts;

	internal static event Action Changed;

	internal static void Store(CompositionSnapshot snapshot, string label)
	{
		if (snapshot == null)
		{
			return;
		}
		amounts = ChangeTracker.Amounts(snapshot);
		TotalUl = snapshot.TotalUl;
		Label = label ?? string.Empty;
		Compare = true;
		Changed?.Invoke();
	}

	internal static void ToggleCompare()
	{
		if (HasValue)
		{
			Compare = !Compare;
			Changed?.Invoke();
		}
	}

	internal static void Clear()
	{
		amounts = null;
		TotalUl = 0;
		Label = string.Empty;
		Compare = false;
		Changed?.Invoke();
	}

	internal static long Amount(string id)
	{
		return (amounts != null && amounts.TryGetValue(id, out long value)) ? value : 0;
	}

	/// <summary>Stored share in percent of the stored total, for the spectrum ghost marks.</summary>
	internal static Dictionary<string, double> Percentages()
	{
		Dictionary<string, double> result = new Dictionary<string, double>();
		if (amounts == null || TotalUl <= 0)
		{
			return result;
		}
		foreach (KeyValuePair<string, long> pair in amounts)
		{
			result[pair.Key] = pair.Value * 100.0 / TotalUl;
		}
		return result;
	}
}

/// <summary>Per-frame callback for the fading change labels (the scan itself only runs once a second).</summary>
public sealed class ScannerTicker : MonoBehaviour
{
	internal Action Tick;

	private void Update()
	{
		Tick?.Invoke();
	}
}
