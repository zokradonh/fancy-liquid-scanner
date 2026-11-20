using System;
using TMPro;
using UnityEngine;
using Object = UnityEngine.Object;

namespace BetterLiquidScanner;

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
			if (!((Object)(object)target == (Object)null))
			{
				originalRichText = ((TMP_Text)target).richText;
				originalOverrideColorTags = ((TMP_Text)target).overrideColorTags;
			}
		}

		internal void Apply(string hexColor, int fontSize, bool translateLabel = false)
		{
			if ((Object)(object)target == (Object)null)
			{
				return;
			}
			if (coloredText == null || ((TMP_Text)target).text != coloredText)
			{
				nativeText = StripGradeWrapper(((TMP_Text)target).text);
			}
			string text = nativeText ?? string.Empty;
			int num = text.IndexOf('\n');
			coloredText = null;
			if ((hexColor != null || fontSize > 0) && num >= 0 && num + 1 < text.Length)
			{
				string text2 = text.Substring(num + 1);
				if (translateLabel)
				{
					text2 = L10n.WaterLabel(text2);
				}
				if (hexColor != null)
				{
					text2 = "<color=#" + hexColor + ">" + text2 + "</color>";
				}
				if (fontSize > 0)
				{
					text2 = "<size=" + fontSize + ">" + text2 + "</size>";
				}
				coloredText = text.Substring(0, num + 1) + text2;
				((TMP_Text)target).richText = true;
				((TMP_Text)target).overrideColorTags = false;
				((TMP_Text)target).text = coloredText;
			}
			else
			{
				((TMP_Text)target).richText = originalRichText;
				((TMP_Text)target).overrideColorTags = originalOverrideColorTags;
				((TMP_Text)target).text = text;
			}
		}

		internal void Restore()
		{
			if (!((Object)(object)target == (Object)null))
			{
				((TMP_Text)target).text = ((coloredText != null && ((TMP_Text)target).text == coloredText) ? nativeText : StripGradeWrapper(((TMP_Text)target).text));
				((TMP_Text)target).richText = originalRichText;
				((TMP_Text)target).overrideColorTags = originalOverrideColorTags;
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

	internal void Refresh(GameItem item, bool waterMode, int fontSize)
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
		tested.Apply(hexColor, waterMode ? fontSize : 0);
		labeled.Apply(hexColor2, waterMode ? fontSize : 0, waterMode);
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
