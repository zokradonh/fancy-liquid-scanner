using System;
using System.Collections.Generic;

namespace FancyLiquidScanner;

/// <summary>
/// Exact forecast of the running reactions: replays the game's per-second reaction formulas
/// (ChemicalHelper.HandleTemperatureReaction, same order, same integer rounding) on a copy of the
/// container's amounts at the current temperature until nothing productive happens any more.
/// The temperature is held constant; cooling down or heating changes the outcome.
/// </summary>
internal sealed class ReactionForecast
{
	internal sealed class Flow
	{
		internal string Id;

		/// <summary>Change in the coming second (µL, signed).</summary>
		internal long FirstTick;

		/// <summary>Change until the reaction stops (µL, signed).</summary>
		internal long Total;
	}

	/// <summary>Stable key, e.g. "dream_cap".</summary>
	internal string Key;

	/// <summary>The liquid that is processed (mush, extract, methylol); its range event is replaced by the card.</summary>
	internal string Subject;

	/// <summary>Not used up, but needed: alcohol / water for extractions, lipobond agent for nomore.</summary>
	internal string Solvent;

	internal string TitleKey;

	/// <summary>Mod reactions: their own title (null = TitleKey with the product) and extra tooltip lines.</summary>
	internal string Title;

	internal string Note;

	internal string Product;

	internal float From;

	internal float To;

	internal readonly List<Flow> Inputs = new List<Flow>();

	internal readonly List<Flow> Outputs = new List<Flow>();

	/// <summary>Losses beside the reaction at this temperature (mush or extract decaying), per second and in total.</summary>
	internal readonly List<Flow> Losses = new List<Flow>();

	/// <summary>Seconds until the reaction stops; <see cref="Limit"/> or more means "longer than the forecast".</summary>
	internal int Seconds;

	/// <summary>Extractions: the subject in the container and the most that still gets the full yield (0 = no bar).</summary>
	internal long SubjectUl;

	internal long SubjectMaxUl;

	/// <summary>Extract share of the processed mush in the coming second, and the best possible share.</summary>
	internal double Yield;

	internal double MaxYield;

	internal const int Limit = 3600;

	internal IEnumerable<string> Ids
	{
		get
		{
			yield return Subject;
			if (Solvent != null)
			{
				yield return Solvent;
			}
			foreach (Flow flow in Inputs)
			{
				yield return flow.Id;
			}
			foreach (Flow flow in Outputs)
			{
				yield return flow.Id;
			}
		}
	}

	private delegate bool Step(Dictionary<string, long> a, double temp, Dictionary<string, long> delta);

	private sealed class Model
	{
		internal string Key;

		internal string Subject;

		internal string Solvent;

		internal string TitleKey;

		internal string Product;

		internal float From;

		internal float To;

		internal bool Productive;

		internal string Title;

		internal string Note;

		/// <summary>For decay models: the productive model whose card shows the loss.</summary>
		internal string LossOf;

		internal Step Step;
	}

	private static long Get(Dictionary<string, long> a, string id)
	{
		return a.TryGetValue(id, out long v) ? v : 0;
	}

	private static void Add(Dictionary<string, long> a, Dictionary<string, long> delta, string id, long amount)
	{
		if (amount == 0)
		{
			return;
		}
		a[id] = Get(a, id) + amount;
		delta[id] = Get(delta, id) + amount;
	}

	private static Step CapExtraction(string mush, string extract)
	{
		return delegate(Dictionary<string, long> a, double temp, Dictionary<string, long> d)
		{
			long mushPart = Get(a, mush);
			long alcohol = Get(a, "alcohol");
			if (temp < 40.0 || mushPart <= 0 || alcohol <= 0)
			{
				return false;
			}
			long process = Math.Min(Math.Max(2000L, (long)Math.Round(mushPart * 0.1)), mushPart);
			double ratio = alcohol / (double)mushPart;
			double share = (ratio >= 5.0) ? 0.5 : Math.Max(0.0, 0.5 * (ratio / 5.0));
			long extractAmount = (long)Math.Round(process * share);
			Add(a, d, mush, -process);
			Add(a, d, extract, extractAmount);
			Add(a, d, "plant_matter", process - extractAmount);
			return true;
		};
	}

	/// <summary>Coffee extraction: <paramref name="processShare"/> of the mush is processed per second (0.2 since
	/// game 1.0), the yield compares the solvent with a smaller slice of the mush (<paramref name="ratioShare"/>).</summary>
	private static Step CoffeeExtraction(string solvent, double minTemp, double processShare, double ratioShare, double maxYield)
	{
		return delegate(Dictionary<string, long> a, double temp, Dictionary<string, long> d)
		{
			long mushPart = Get(a, "coffee_mush");
			long solventPart = Get(a, solvent);
			if (temp < minTemp || mushPart <= 0 || solventPart <= 0)
			{
				return false;
			}
			long process = Math.Max(1L, (long)Math.Round(mushPart * processShare));
			double ratio = solventPart / (double)Math.Max(1L, (long)Math.Round(mushPart * ratioShare));
			double share = (ratio < 5.0) ? Math.Max(0.0, maxYield * (ratio / 5.0)) : maxYield;
			long extractAmount = (long)Math.Round(process * share);
			Add(a, d, "coffee_mush", -process);
			Add(a, d, "caffeine", extractAmount);
			Add(a, d, "plant_matter", process - extractAmount);
			return true;
		};
	}

	private static bool Nomore(Dictionary<string, long> a, double temp, Dictionary<string, long> d)
	{
		if (temp < 45.0 || temp > 55.0)
		{
			return false;
		}
		long extract = Get(a, "dream_cap_extract");
		long reducing = Get(a, "reducing_agent");
		long lipobond = Get(a, "lipobond_agent");
		long alcohol = Get(a, "alcohol");
		if (extract <= 0 || reducing <= 0 || lipobond <= 0)
		{
			return false;
		}
		long total = 0;
		foreach (long v in a.Values)
		{
			total += Math.Max(0L, v);
		}
		if (alcohol * 10L > total)
		{
			return false;
		}
		double speed = (temp >= 50.0) ? 0.1 : 0.05;
		double lipo = Math.Min(1.0, lipobond * 4.0 / extract);
		long limit = Math.Min(extract, reducing);
		long react = (long)Math.Round(limit * speed * lipo);
		react = Math.Min(Math.Max(react, Math.Min(limit, 100L)), limit);
		long nomore = (long)Math.Round(react * 0.6);
		Add(a, d, "dream_cap_extract", -react);
		Add(a, d, "reducing_agent", -react);
		Add(a, d, "nomore", nomore);
		Add(a, d, "debris", react - nomore);
		return true;
	}

	private static bool Methylol(Dictionary<string, long> a, double temp, Dictionary<string, long> d)
	{
		long methylol = Get(a, "methylol");
		long reducing = Get(a, "reducing_agent");
		long stabilizer = Get(a, "stabilizing_agent");
		if (methylol <= 0 || methylol <= stabilizer)
		{
			return false;
		}
		double speed;
		if (temp >= 110.0 && temp < 120.0)
		{
			speed = 0.025;
		}
		else if (temp >= 120.0 && temp < 130.0)
		{
			speed = 0.15;
		}
		else
		{
			return false;
		}
		long limit = Math.Min(methylol - stabilizer, reducing);
		long react = Math.Min(limit, Math.Max(1000L, (long)(limit * speed)));
		if (react <= 0)
		{
			return false;
		}
		Add(a, d, "methylol", -react);
		Add(a, d, "reducing_agent", -Math.Min(reducing, (long)Math.Round(react * 0.75)));
		Add(a, d, "fanta", (long)Math.Round(react * 0.1));
		return true;
	}

	private static readonly string[] Charrable = { "plant_matter", "starch", "sugar" };

	/// <summary>WaterHelper.IsWet: the evaporative liquids (water, alcohol, lipobond) together above 100 uL.</summary>
	private static bool IsWet(Dictionary<string, long> a)
	{
		long sum = 0;
		foreach (KeyValuePair<string, long> pair in a)
		{
			if (pair.Value > 0 && ComponentRow.IsEvaporative(pair.Key))
			{
				sum += pair.Value;
			}
		}
		return sum > 100;
	}

	/// <summary>HandleCharringReaction: plant matter, starch and sugar char at >= 130 °C in a dry container,
	/// 20 % per second each (at least 0.1 mL); half of it becomes char, the rest is gone.</summary>
	private static bool Charring(Dictionary<string, long> a, double temp, Dictionary<string, long> d)
	{
		if (temp < 130.0 || IsWet(a))
		{
			return false;
		}
		bool any = false;
		long charProduced = 0;
		foreach (string id in Charrable)
		{
			long part = Get(a, id);
			if (part <= 0)
			{
				continue;
			}
			any = true;
			long burn = (long)Math.Round(part * 0.2);
			burn = Math.Min(Math.Max(burn, Math.Min(part, 100L)), part);
			charProduced += (long)Math.Round(burn * 0.5);
			Add(a, d, id, -burn);
		}
		if (!any)
		{
			return false;
		}
		Add(a, d, "char", charProduced);
		return true;
	}

	/// <summary>HandleCharAshing: above 150 °C (dry) char burns, 0.5 %/s at 160 °C, a quarter becomes mineral.</summary>
	private static bool CharAshing(Dictionary<string, long> a, double temp, Dictionary<string, long> d)
	{
		long charPart = Get(a, "char");
		if (temp <= 150.0 || charPart <= 0 || IsWet(a))
		{
			return false;
		}
		double factor = Math.Min(1.0, (temp - 150.0) / 10.0);
		long burn = (long)Math.Round(charPart * 0.005 * factor);
		if (burn <= 0)
		{
			return false;
		}
		Add(a, d, "char", -burn);
		Add(a, d, "mineral", (long)Math.Round(burn * 0.25));
		return true;
	}

	/// <summary>HandleSaltpeterReaction: 20-40 °C, organic waste + mineral with catalytic culture (not used up).
	/// 4 waste + 0.1 mineral -> 1 saltpeter + 3 debris; full speed (20 %/s) at culture >= 1/20 of the waste.</summary>
	private static bool Saltpeter(Dictionary<string, long> a, double temp, Dictionary<string, long> d)
	{
		long culture = Get(a, "catalytic_culture");
		long waste = Get(a, "organic_waste");
		long mineral = Get(a, "mineral");
		if (culture <= 0 || temp < 20.0 || temp > 40.0 || waste <= 0 || mineral <= 0)
		{
			return false;
		}
		double speed = Math.Min(1.0, culture * 20.0 / waste);
		long react = (long)Math.Round(waste * 0.2 * speed);
		react = Math.Max(react, Math.Min(waste, (long)(10.0 * speed)));
		long byMineral = (long)Math.Floor(mineral * 10 / 0.25);
		react = Math.Min(react, Math.Min(waste, byMineral));
		if (react <= 0)
		{
			return false;
		}
		long saltpeter = (long)Math.Round(react * 0.25);
		long mineralUsed = Math.Min(mineral, (long)Math.Round(saltpeter / 10.0, MidpointRounding.AwayFromZero));
		Add(a, d, "organic_waste", -react);
		Add(a, d, "mineral", -mineralUsed);
		Add(a, d, "saltpeter", saltpeter);
		Add(a, d, "debris", react - saltpeter);
		return true;
	}

	/// <summary>HandleBlackPowderReaction: saltpeter, char and sulfur 15 : 3 : 2 at any temperature,
	/// 20 % of the possible batches per second (at least 50 batches = 1 mL); the volume stays the same.</summary>
	private static bool BlackPowder(Dictionary<string, long> a, double temp, Dictionary<string, long> d)
	{
		long saltpeter = Get(a, "saltpeter");
		long charPart = Get(a, "char");
		long sulfur = Get(a, "sulfur");
		if (saltpeter <= 0 || charPart <= 0 || sulfur <= 0)
		{
			return false;
		}
		long batches = Math.Min(saltpeter / 15, Math.Min(charPart / 3, sulfur / 2));
		if (batches <= 0)
		{
			return false;
		}
		long react = (long)Math.Round(batches * 0.2);
		react = Math.Min(Math.Max(react, Math.Min(batches, 50L)), batches);
		Add(a, d, "saltpeter", -react * 15);
		Add(a, d, "char", -react * 3);
		Add(a, d, "sulfur", -react * 2);
		Add(a, d, "black_powder", react * 20);
		return true;
	}

	/// <summary>Heat decay of mush and extracts: 50/60 °C up to 70 °C slowly, then steeply.</summary>
	private static Step Decay(string id, double start, double slowSpan, bool toPlantMatter)
	{
		return delegate(Dictionary<string, long> a, double temp, Dictionary<string, long> d)
		{
			long amount = Get(a, id);
			if (amount <= 0 || temp < start)
			{
				return false;
			}
			double share;
			if (temp < 70.0)
			{
				share = 0.1 * ((temp - start) / slowSpan);
			}
			else if (temp < 100.0)
			{
				share = 0.1 + 0.8 * ((temp - 70.0) / 30.0);
			}
			else
			{
				share = 0.9 + 0.1 * Math.Min((temp - 100.0) / 20.0, 1.0);
			}
			long lost = (long)(amount * share);
			if (lost <= 0)
			{
				return false;
			}
			Add(a, d, id, -lost);
			if (toPlantMatter)
			{
				Add(a, d, "plant_matter", lost);
			}
			return true;
		};
	}

	/// <summary>Game order of HandleTemperatureReaction (only the parts that matter here).</summary>
	private static readonly Model[] Models =
	{
		new Model { Key = "dream_cap", Subject = "dream_cap_mush", Solvent = "alcohol", TitleKey = "rx_extract", Product = "dream_cap_extract", From = 40f, To = 49f, Productive = true, Step = CapExtraction("dream_cap_mush", "dream_cap_extract") },
		new Model { Key = "nightmare_cap", Subject = "nightmare_cap_mush", Solvent = "alcohol", TitleKey = "rx_extract", Product = "nightmare_extract", From = 40f, To = 49f, Productive = true, Step = CapExtraction("nightmare_cap_mush", "nightmare_extract") },
		new Model { Key = "coffee_alcohol", Subject = "coffee_mush", Solvent = "alcohol", TitleKey = "rx_extract_alcohol", Product = "caffeine", From = 50f, To = 78f, Productive = true, Step = CoffeeExtraction("alcohol", 50.0, 0.2, 0.15, 0.75) },
		new Model { Key = "coffee_water", Subject = "coffee_mush", Solvent = "water", TitleKey = "rx_extract_water", Product = "caffeine", From = 80f, To = 100f, Productive = true, Step = CoffeeExtraction("water", 80.0, 0.2, 0.05, 0.125) },
		new Model { Key = "nomore", Subject = "dream_cap_extract", Solvent = "lipobond_agent", TitleKey = "rx_reaction", Product = "nomore", From = 45f, To = 55f, Productive = true, Step = Nomore },
		new Model { Key = "dream_extract_decay", LossOf = "dream_cap|nomore", Step = Decay("dream_cap_extract", 60.0, 10.0, false) },
		new Model { Key = "dream_mush_decay", LossOf = "dream_cap", Step = Decay("dream_cap_mush", 50.0, 10.0, true) },
		new Model { Key = "nightmare_extract_decay", LossOf = "nightmare_cap", Step = Decay("nightmare_extract", 50.0, 2.0, false) },
		new Model { Key = "nightmare_mush_decay", LossOf = "nightmare_cap", Step = Decay("nightmare_cap_mush", 50.0, 10.0, true) },
		new Model { Key = "char", Subject = "plant_matter", Solvent = null, TitleKey = "rx_char", Product = "char", From = 130f, To = 150f, Productive = true, Step = Charring },
		new Model { Key = "char_ash", LossOf = "char", Step = CharAshing },
		new Model { Key = "saltpeter", Subject = "organic_waste", Solvent = "catalytic_culture", TitleKey = "rx_reaction", Product = "saltpeter", From = 20f, To = 40f, Productive = true, Step = Saltpeter },
		new Model { Key = "black_powder", Subject = "saltpeter", Solvent = null, TitleKey = "rx_reaction", Product = "black_powder", From = float.NaN, To = float.NaN, Productive = true, Step = BlackPowder },
		new Model { Key = "methylol", Subject = "methylol", Solvent = null, TitleKey = "rx_reaction", Product = "fanta", From = 110f, To = 130f, Productive = true, Step = Methylol }
	};

	/// <summary>A reaction of another mod (<see cref="ScannerRecipes.CollectForecasts"/>) as a model.</summary>
	private static Model FromMod(RecipeResult.Forecast mod)
	{
		Dictionary<string, long> changes = new Dictionary<string, long>();
		bool failed = false;
		return new Model
		{
			Key = mod.Key,
			Subject = mod.Subject,
			TitleKey = "rx_reaction",
			Title = mod.Title,
			Note = mod.Tooltip,
			Product = mod.Product,
			From = mod.From,
			To = mod.To,
			Productive = true,
			Step = delegate(Dictionary<string, long> a, double temp, Dictionary<string, long> d)
			{
				if (failed)
				{
					return false;
				}
				changes.Clear();
				try
				{
					if (!mod.Step(a, temp, changes))
					{
						return false;
					}
				}
				catch (Exception ex)
				{
					// One broken step must not stall the scanner: drop it for this forecast.
					failed = true;
					ScannerRecipes.Warn(ex);
					return false;
				}
				foreach (KeyValuePair<string, long> pair in changes)
				{
					// Never below zero, like the game's tags.
					Add(a, d, pair.Key, Math.Max(pair.Value, -Get(a, pair.Key)));
				}
				return d.Count > 0;
			}
		};
	}

	/// <summary>Cards for every productive reaction that runs in the coming second.</summary>
	internal static List<ReactionForecast> Predict(IReadOnlyList<ComponentRow> rows, double temperature, RecipeResult recipes)
	{
		List<Model> models = new List<Model>(Models);
		if (recipes != null)
		{
			// Mod reactions run in postfixes of HandleTemperatureReaction: after the game's.
			foreach (RecipeResult.Forecast mod in recipes.Forecasts)
			{
				models.Add(FromMod(mod));
			}
		}
		List<ReactionForecast> result = new List<ReactionForecast>();
		Dictionary<string, long> amounts = new Dictionary<string, long>();
		foreach (ComponentRow row in rows)
		{
			if (row.AmountUl > 0)
			{
				amounts[row.Identifier] = row.AmountUl;
			}
		}
		Dictionary<string, long> start = new Dictionary<string, long>(amounts);
		int n = models.Count;
		Dictionary<string, long>[] first = new Dictionary<string, long>[n];
		Dictionary<string, long>[] total = new Dictionary<string, long>[n];
		int[] lastTick = new int[n];
		for (int m = 0; m < n; m++)
		{
			total[m] = new Dictionary<string, long>();
			lastTick[m] = -1;
		}
		// This second's changes per model; added to the totals only when a reaction still ran in it,
		// so decay in the second after the last reaction is not counted as a loss of that reaction.
		Dictionary<string, long>[] tickDelta = new Dictionary<string, long>[n];
		for (int m = 0; m < n; m++)
		{
			tickDelta[m] = new Dictionary<string, long>();
		}
		bool[] stepped = new bool[n];
		for (int tick = 0; tick < Limit; tick++)
		{
			bool productive = false;
			for (int m = 0; m < n; m++)
			{
				Dictionary<string, long> delta = (tick == 0) ? new Dictionary<string, long>() : tickDelta[m];
				delta.Clear();
				// Decay keeps going on its own; it only counts while a reaction it spoils is running.
				stepped[m] = models[m].Step(amounts, temperature, delta);
				if (!stepped[m])
				{
					continue;
				}
				if (tick == 0)
				{
					first[m] = delta;
				}
				if (models[m].Productive)
				{
					productive = true;
					lastTick[m] = tick;
				}
			}
			if (!productive)
			{
				break;
			}
			for (int m = 0; m < n; m++)
			{
				if (!stepped[m])
				{
					continue;
				}
				foreach (KeyValuePair<string, long> pair in (tick == 0) ? first[m] : tickDelta[m])
				{
					total[m][pair.Key] = Get(total[m], pair.Key) + pair.Value;
				}
			}
		}
		for (int m = 0; m < n; m++)
		{
			Model model = models[m];
			if (!model.Productive || first[m] == null)
			{
				continue;
			}
			ReactionForecast card = new ReactionForecast
			{
				Key = model.Key,
				Subject = model.Subject,
				Solvent = model.Solvent,
				TitleKey = model.TitleKey,
				Product = model.Product,
				From = model.From,
				To = model.To,
				Title = model.Title,
				Note = model.Note,
				Seconds = lastTick[m] + 1
			};
			foreach (KeyValuePair<string, long> pair in total[m])
			{
				Flow flow = new Flow { Id = pair.Key, FirstTick = Get(first[m], pair.Key), Total = pair.Value };
				(pair.Value < 0 ? card.Inputs : card.Outputs).Add(flow);
			}
			for (int k = 0; k < n; k++)
			{
				if (models[k].LossOf == null || first[k] == null || Array.IndexOf(models[k].LossOf.Split('|'), model.Key) < 0)
				{
					continue;
				}
				foreach (KeyValuePair<string, long> pair in total[k])
				{
					if (pair.Value < 0)
					{
						card.Losses.Add(new Flow { Id = pair.Key, FirstTick = Get(first[k], pair.Key), Total = pair.Value });
					}
				}
			}
			// The subject first, then by amount.
			card.Inputs.Sort((Flow x, Flow y) => (x.Id == card.Subject ? 0 : 1).CompareTo(y.Id == card.Subject ? 0 : 1));
			card.Outputs.Sort((Flow x, Flow y) => (x.Id == card.Product ? 0 : 1).CompareTo(y.Id == card.Product ? 0 : 1));
			Capacity(card, model, start, first[m]);
			result.Add(card);
		}
		return result;
	}

	/// <summary>Extractions: how much mush still gets the full yield, and the yield of the coming second.</summary>
	private static void Capacity(ReactionForecast card, Model model, Dictionary<string, long> start, Dictionary<string, long> first)
	{
		long mush = Get(start, model.Subject);
		long solvent = model.Solvent != null ? Get(start, model.Solvent) : 0;
		switch (model.Key)
		{
		case "dream_cap":
		case "nightmare_cap":
			card.MaxYield = 0.5;
			card.SubjectMaxUl = ExtractionLimit.MaxMushUl(model.Subject, solvent);
			break;
		case "coffee_alcohol":
			card.MaxYield = 0.75;
			card.SubjectMaxUl = ExtractionLimit.MaxMushUl(ExtractionLimit.CoffeeMush, solvent);
			break;
		case "coffee_water":
		{
			card.MaxYield = 0.125;
			// Need water >= 5 * max(1, round(mush * 0.05)).
			long m = solvent * 4;
			while (m > 0 && 5L * Math.Max(1L, (long)Math.Round(m * 0.05)) > solvent)
			{
				m--;
			}
			card.SubjectMaxUl = m;
			break;
		}
		default:
			return;
		}
		card.SubjectUl = mush;
		// The share from the game's formula, not extract / processed: those are rounded to whole µL
		// (2338.5 -> 2338) and would read as "49.99 %" at full yield.
		long basis = model.Key switch
		{
			// The yield compares with a slice of the mush, not with the 20 % processed per second.
			"coffee_alcohol" => Math.Max(1L, (long)Math.Round(mush * 0.15)),
			"coffee_water" => Math.Max(1L, (long)Math.Round(mush * 0.05)),
			_ => mush
		};
		double ratio = basis > 0 ? solvent / (double)basis : 0.0;
		card.Yield = (ratio >= 5.0) ? card.MaxYield : Math.Max(0.0, card.MaxYield * ratio / 5.0);
	}
}
