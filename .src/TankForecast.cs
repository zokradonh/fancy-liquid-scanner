using System.Collections.Generic;

namespace BetterLiquidScanner;

/// <summary>
/// Forecast of tonight's fish cleaning for a RAS water tank, mirroring AquacultureHelper.TickTank:
/// fish waste is converted out of the WATER first (AddWaste), then each fish removes
/// weight/100 * remediationMlPer100gPerNight of heavy metal, chemical and physical contaminant
/// (RunRemediation), but only while water is left and never below a floor of
/// water * baseMaxPurityFromMachine / 10000 (WaterHelper.RemoveContaminantFromContainer).
/// </summary>
internal sealed class TankForecast
{
	/// <summary>Contaminant identifier -> µL the fish remove tonight.</summary>
	public readonly Dictionary<string, long> RemovedUl = new Dictionary<string, long>();

	/// <summary>Contaminant identifier -> residual floor (µL) at tonight's water level.</summary>
	public readonly Dictionary<string, long> FloorUl = new Dictionary<string, long>();

	public int FishCount { get; private set; }

	public long WaterUl { get; private set; }

	public long WasteUl { get; private set; }

	public long CleanUl { get; private set; }

	/// <summary>Water needed so that any water is left after the waste: cleaning happens at all.</summary>
	public long MinWaterUl => WasteUl + 1;

	/// <summary>Largest water amount at which the floor does not cap tonight's cleaning; 0 = no cap possible.</summary>
	public long MaxWaterUl { get; private set; }

	public bool Starved => WaterUl < MinWaterUl;

	public static TankForecast For(GameItem tank)
	{
		if (tank == null || !tank.IsTag("RAS_WATER_TANK_TAG"))
		{
			return null;
		}
		GameItem ras = tank.parentInventory?.GetParentItem();
		if (ras == null || !ras.IsTag("RAS_TAG") || MachineRAS.GetWaterSlot(ras)?.childItem != tank)
		{
			return null;
		}
		GameGridInventory grid = MachineRAS.GetTankGrid(ras);
		if (grid?.childItems == null)
		{
			return null;
		}
		float wasteMl = 0f;
		float cleanMl = 0f;
		int fish = 0;
		foreach (GameItem item in grid.childItems)
		{
			if (item == null || !(AquacultureHelper.IsFish(item) || AquacultureHelper.IsGroup(item)))
			{
				continue;
			}
			FishSpecies species = AquacultureHelper.GetSpecies(item);
			if (species == null)
			{
				continue;
			}
			float hundredGrams = AquacultureHelper.GetWeightGrams(item) / 100f;
			wasteMl += hundredGrams * species.wasteMlPer100gPerNight;
			if (AquacultureHelper.IsFish(item) && !AquacultureHelper.IsDead(item) && species.remediationMlPer100gPerNight > 0f)
			{
				cleanMl += hundredGrams * species.remediationMlPer100gPerNight;
				fish++;
			}
		}
		TankForecast forecast = new TankForecast
		{
			FishCount = fish,
			WaterUl = Amount(tank, "water"),
			WasteUl = System.Math.Max(0, (long)System.Math.Round(wasteMl * 1000f)),
			CleanUl = System.Math.Max(0, (long)System.Math.Round(cleanMl * 1000f))
		};
		forecast.Simulate(tank);
		return forecast;
	}

	private void Simulate(GameItem tank)
	{
		long waterAfterWaste = System.Math.Max(0L, WaterUl - WasteUl);
		long maxWaterAfterWaste = long.MaxValue;
		bool anyCap = false;
		foreach (string id in AquacultureHelper.REMEDIATED_LIQUIDS)
		{
			Liquid liquid = Liquid.GetLiquidFromId(id);
			if (liquid == null || !liquid.canBeRemovedByPurifier)
			{
				continue;
			}
			long amount = Amount(tank, id);
			int pct = liquid.GetMaxPurityFromMachine(1.0);
			long floor = waterAfterWaste * pct / 10000;
			FloorUl[id] = floor;
			if (amount <= 0)
			{
				continue;
			}
			long removed = 0;
			if (waterAfterWaste > 0 && CleanUl > 0)
			{
				long effectiveFloor = System.Math.Min(floor, amount);
				removed = System.Math.Min(CleanUl, amount - effectiveFloor);
			}
			RemovedUl[id] = removed;
			// Floor must stay at or below (amount - clean) for the full CleanUl to come out tonight.
			long keep = amount - CleanUl;
			if (keep > 0 && pct > 0)
			{
				anyCap = true;
				// water * pct / 10000 (truncated) <= keep  <=>  water <= ((keep + 1) * 10000 - 1) / pct
				maxWaterAfterWaste = System.Math.Min(maxWaterAfterWaste, ((keep + 1) * 10000 - 1) / pct);
			}
		}
		MaxWaterUl = (anyCap && maxWaterAfterWaste != long.MaxValue) ? maxWaterAfterWaste + WasteUl : 0;
	}

	private static long Amount(GameItem item, string id)
	{
		string part = Liquid.GetCurrentPartFromId(id);
		return string.IsNullOrEmpty(part) ? 0 : item.GetTagReadonly(part).GetInt();
	}
}
