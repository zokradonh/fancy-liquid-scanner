namespace FancyLiquidScanner;

internal enum ComponentKind
{
	Other,
	/// <summary>Evaporative liquids (have a boiling point): water, alcohol, lipobond.</summary>
	Liquid,
	Pollutant,
	Ingredient
}
