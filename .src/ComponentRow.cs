namespace FancyLiquidScanner;

internal sealed class ComponentRow
{
	public string Identifier { get; }

	public string Name { get; }

	public long AmountUl { get; }

	public int RegistryIndex { get; }

	public double Fraction { get; }

	public double Percentage { get; }

	public ComponentKind Kind { get; }

	/// <summary>Game's own flag (Liquid.isEvaporative): the evaporator removes it and the chem finisher's
	/// dry check (WaterHelper.IsWet: sum of evaporative liquids > 100 uL) counts it.</summary>
	public bool Evaporative { get; }

	public string VolumeText => L10n.FormatVolume(AmountUl);

	public string PercentText => L10n.FormatPercentage(Percentage);

	internal ComponentRow(string identifier, string name, int amountUl, int registryIndex, long totalUl)
	{
		Identifier = identifier ?? string.Empty;
		Name = (string.IsNullOrWhiteSpace(name) ? Identifier : name);
		AmountUl = amountUl;
		RegistryIndex = registryIndex;
		Fraction = ((totalUl > 0) ? ((double)amountUl / (double)totalUl) : 0.0);
		Percentage = Fraction * 100.0;
		Evaporative = IsEvaporative(Identifier);
		Kind = Evaporative ? ComponentKind.Liquid : Classify(Identifier);
	}

	internal static bool IsEvaporative(string identifier)
	{
		return !string.IsNullOrEmpty(identifier) && Liquid.LiquidDict != null && Liquid.LiquidDict.TryGetValue(identifier, out var liquid) && liquid != null && liquid.isEvaporative;
	}

	internal static ComponentKind Classify(string identifier)
	{
		switch (identifier)
		{
		case "water":
		case "alcohol":
		case "lipobond_agent":
			return ComponentKind.Liquid;
		case "heavy_metal":
		case "organic_waste":
		case "microbe":
		case "chemical_contaminant":
		case "physical_contaminant":
		case "microplastic":
			return ComponentKind.Pollutant;
		case "fanta":
		case "coffee_mush":
		case "contraceptive":
		case "zyanide":
		case "livestock_immunity":
		case "nightmare_cap_mush":
		case "caffeine":
		case "methylol":
		case "dream_cap_extract":
		case "livestock_steroid":
		case "nightmare_extract":
		case "dream_cap_mush":
		case "nomore":
		case "synaprest":
		case "saltpeter":
		case "sulfur":
		case "char":
		case "black_powder":
		case "catalytic_culture":
			return ComponentKind.Ingredient;
		default:
			return ComponentKind.Other;
		}
	}
}
