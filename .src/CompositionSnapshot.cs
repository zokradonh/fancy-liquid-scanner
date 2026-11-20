using System;
using System.Collections.Generic;

namespace BetterLiquidScanner;

internal sealed class CompositionSnapshot
{
	private static readonly CompositionSnapshot EmptySnapshot = new CompositionSnapshot(Array.Empty<ComponentRow>(), 0L);

	public IReadOnlyList<ComponentRow> Rows { get; }

	public long TotalUl { get; }

	public string TotalVolumeText => L10n.FormatVolume(TotalUl);

	private CompositionSnapshot(IReadOnlyList<ComponentRow> rows, long totalUl)
	{
		Rows = rows;
		TotalUl = totalUl;
	}

	public static CompositionSnapshot Capture(GameItem item, bool descending = true)
	{
		object obj;
		if (item == null)
		{
			obj = null;
		}
		else
		{
			TagSystem modifiedState = item.modifiedState;
			obj = ((modifiedState != null) ? modifiedState.dict : null);
		}
		Dictionary<string, TagState> dictionary = (Dictionary<string, TagState>)obj;
		if (dictionary == null)
		{
			return EmptySnapshot;
		}
		List<Liquid> liquids = Liquid.Liquids;
		if (liquids == null || liquids.Count == 0)
		{
			return EmptySnapshot;
		}
		List<(string, string, int)> list = new List<(string, string, int)>(liquids.Count);
		for (int i = 0; i < liquids.Count; i++)
		{
			Liquid val = liquids[i];
			int num = 0;
			if (val != null && !string.IsNullOrEmpty(val.currentPart) && dictionary.TryGetValue(val.currentPart, out var value) && value != null)
			{
				num = value.valueInt;
			}
			list.Add((val?.identifier ?? string.Empty, (num > 0) ? L10n.LiquidName(val) : string.Empty, num));
		}
		return FromAmounts(list, descending);
	}

	public static CompositionSnapshot FromAmounts(IEnumerable<(string Identifier, string Name, int AmountUl)> amounts, bool descending = true)
	{
		if (amounts == null)
		{
			return EmptySnapshot;
		}
		List<(string, string, int, int)> list = new List<(string, string, int, int)>();
		long num = 0L;
		int num2 = 0;
		foreach (var amount in amounts)
		{
			if (amount.AmountUl > 0)
			{
				num += amount.AmountUl;
				list.Add((amount.Identifier, amount.Name, amount.AmountUl, num2));
			}
			num2++;
		}
		if (num == 0L)
		{
			return EmptySnapshot;
		}
		if (descending)
		{
			list.Sort(delegate((string Identifier, string Name, int AmountUl, int Index) left, (string Identifier, string Name, int AmountUl, int Index) right)
			{
				int num3 = right.AmountUl.CompareTo(left.AmountUl);
				return (num3 == 0) ? left.Index.CompareTo(right.Index) : num3;
			});
		}
		List<ComponentRow> list2 = new List<ComponentRow>(list.Count);
		foreach (var item in list)
		{
			list2.Add(new ComponentRow(item.Item1, item.Item2, item.Item3, item.Item4, num));
		}
		return new CompositionSnapshot(list2.AsReadOnly(), num);
	}
}
