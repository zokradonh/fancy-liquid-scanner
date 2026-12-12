using System.Collections.Generic;

namespace FancyLiquidScanner;

/// <summary>
/// How much mush the alcohol in a container can take at full extraction yield (ChemicalHelper):
/// - Dream cap / nightmare cap mush (HandleDreamCapMushReaction): ratio = alcohol / mush IN THE CONTAINER,
///   full 50 % yield at ratio >= 5  ->  mush <= alcohol / 5.
/// - Coffee mush with alcohol (HandleCoffeeBeanExtractionSolvent): ratio = alcohol / (15 % of the mush;
///   20 % is processed per second since game 1.0), full 75 % yield at ratio >= 5  ->  mush <= alcohol / 0.75.
/// Alcohol is not used up, and processed mush is gone, so pouring mush in bit by bit is fine as long as
/// the mush currently in the container stays below the limit.
/// </summary>
internal static class ExtractionLimit
{
	internal static readonly string[] CapMushes = { "dream_cap_mush", "nightmare_cap_mush" };

	internal const string CoffeeMush = "coffee_mush";

	internal static bool IsMush(string id)
	{
		return id == CoffeeMush || id == CapMushes[0] || id == CapMushes[1];
	}

	/// <summary>Largest amount of this mush (µL) that still gets the full yield with the given alcohol.</summary>
	internal static long MaxMushUl(string mushId, long alcoholUl)
	{
		if (alcoholUl <= 0)
		{
			return 0;
		}
		if (mushId == CoffeeMush)
		{
			// Need alcohol >= 5 * max(1, round(mush * 0.15)): step down from the estimate until it holds.
			long m = (long)(alcoholUl / 0.75);
			while (m > 0 && 5L * System.Math.Max(1L, (long)System.Math.Round(m * 0.15)) > alcoholUl)
			{
				m--;
			}
			return m;
		}
		return alcoholUl / 5;
	}

	internal static long Amount(IReadOnlyList<ComponentRow> rows, string id)
	{
		foreach (ComponentRow row in rows)
		{
			if (row.Identifier == id)
			{
				return row.AmountUl;
			}
		}
		return 0;
	}
}
