using System;
using TMPro;
using UnityEngine;
using Object = UnityEngine.Object;

namespace FancyLiquidScanner;

internal sealed class WaterQualityText : IDisposable
{
	private sealed class ResultText
	{
		private readonly TextMeshProUGUI target;

		private readonly bool originalRichText;

		private readonly bool originalOverrideColorTags;

		private string nativeText;

		private string coloredText;

		internal ResultText(TextMeshProUGUI text)
		{
			target = text;
			if (!(target == null))
			{
				originalRichText = target.richText;
				originalOverrideColorTags = target.overrideColorTags;
			}
		}

		/// <summary>
		/// Writes the vanilla "[TESTED]\n9.32%\nUnknown water" as one compact line
		/// ("[TESTED] 9.32% · Unknown water"); the column wraps it to a second line only when it must.
		/// The value part keeps the purity grade color in water mode.
		/// </summary>
		internal void Apply(string hexColor, bool translateLabel, string separator)
		{
			if (target == null)
			{
				return;
			}
			if (coloredText == null || target.text != coloredText)
			{
				nativeText = StripGradeWrapper(target.text);
			}
			string text = nativeText ?? string.Empty;
			int num = text.IndexOf('\n');
			coloredText = null;
			if (num >= 0 && num + 1 < text.Length)
			{
				string text2 = text.Substring(num + 1).Trim();
				if (translateLabel)
				{
					text2 = L10n.WaterLabel(text2);
				}
				text2 = string.Join(separator, text2.Split(new char[1] { '\n' }, StringSplitOptions.RemoveEmptyEntries));
				if (hexColor != null)
				{
					text2 = "<color=#" + hexColor + ">" + text2 + "</color>";
				}
				coloredText = text.Substring(0, num).Trim() + " " + text2;
				target.richText = true;
				target.overrideColorTags = false;
				target.text = coloredText;
			}
			else
			{
				target.richText = originalRichText;
				target.overrideColorTags = originalOverrideColorTags;
				target.text = text;
			}
		}

		internal void Restore()
		{
			if (!(target == null))
			{
				target.text = ((coloredText != null && target.text == coloredText) ? nativeText : StripGradeWrapper(target.text));
				target.richText = originalRichText;
				target.overrideColorTags = originalOverrideColorTags;
				coloredText = null;
			}
		}

		private static string StripGradeWrapper(string value)
		{
			if (string.IsNullOrEmpty(value))
			{
				return value;
			}
			int num = value.IndexOf('\n') + 1;
			if (num == 0)
			{
				return value;
			}
			if (value.IndexOf("<size=", num, StringComparison.Ordinal) == num && value.EndsWith("</size>", StringComparison.Ordinal))
			{
				int num2 = value.IndexOf('>', num);
				if (num2 >= 0 && int.TryParse(value.Substring(num + 6, num2 - num - 6), out var result) && result >= 10 && result <= 18)
				{
					value = value.Substring(0, num) + value.Substring(num2 + 1, value.Length - num2 - 8);
				}
			}
			if (!value.EndsWith("</color>", StringComparison.Ordinal))
			{
				return value;
			}
			string[] gradeColors = GradeColors;
			foreach (string text in gradeColors)
			{
				string text2 = "<color=#" + text + ">";
				if (value.IndexOf(text2, num, StringComparison.Ordinal) == num)
				{
					return value.Substring(0, num) + value.Substring(num + text2.Length, value.Length - num - text2.Length - 8);
				}
			}
			return value;
		}
	}

	private static readonly string[] GradeColors = new string[6] { "3D823F", "7AB053", "CCB987", "BA8953", "9B4A3D", "CE8090" };

	private readonly ResultText tested;

	private readonly ResultText labeled;

	internal WaterQualityText(TextMeshProUGUI testedText, TextMeshProUGUI labeledText)
	{
		tested = new ResultText(testedText);
		labeled = new ResultText(labeledText);
	}

	/// <param name="twoLines">The column wraps: break between the values instead of leaving a " ·" at the line end.</param>
	internal void Refresh(GameItem item, bool waterMode, bool twoLines = false)
	{
		string hexColor = null;
		string hexColor2 = null;
		if (waterMode && item != null && !WaterHelper.IsEmpty(item))
		{
			hexColor = ColorForPurity(WaterHelper.GetWaterPurity(item));
			if (item.IsTag("WINE_CONTAINER_TAG"))
			{
				hexColor2 = ColorForPurity(9800);
			}
			else
			{
				ItemFeature obj = item.FindItemFeatureByCategory("CATEGORY_WATER_PURITY");
				ItemCondition val = ((obj != null) ? obj.GetCurrentItemCondition() : null);
				if (val != null)
				{
					hexColor2 = ColorForPurity(val.customValue);
				}
			}
		}
		string separator = twoLines ? "\n" : " · ";
		tested.Apply(hexColor, false, separator);
		labeled.Apply(hexColor2, waterMode, separator);
	}

	private static string ColorForPurity(int purity)
	{
		if (purity < 3500)
		{
			return null;
		}
		int purityArrayIndex = WaterFeatureHelper.GetPurityArrayIndex(purity);
		if (purityArrayIndex < 0 || purityArrayIndex >= GradeColors.Length)
		{
			return null;
		}
		return GradeColors[purityArrayIndex];
	}

	public void Dispose()
	{
		tested.Restore();
		labeled.Restore();
	}
}
