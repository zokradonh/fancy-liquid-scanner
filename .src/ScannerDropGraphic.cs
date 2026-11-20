using UnityEngine;
using UnityEngine.UI;

namespace BetterLiquidScanner;

/// <summary>
/// Small pixel-art droplet marking an evaporative liquid (Liquid.isEvaporative) in a scanner row.
/// Drawn as quads like ScannerPinGraphic so it needs no sprite asset.
/// </summary>
public sealed class ScannerDropGraphic : MaskableGraphic
{
	// Row widths from top to bottom (odd widths keep the droplet centred on a pixel column).
	private static readonly int[] Widths = { 1, 1, 3, 3, 5, 5, 7, 7, 7, 5, 3 };

	protected override void OnPopulateMesh(VertexHelper vh)
	{
		vh.Clear();
		Rect rect = rectTransform.rect;
		float cx = Mathf.Floor(rect.center.x) + 0.5f;
		float top = Mathf.Round(rect.center.y + Widths.Length * 0.5f);
		Color32 body = color;
		Color32 shine = Color.Lerp(color, Color.white, 0.65f);
		for (int i = 0; i < Widths.Length; i++)
		{
			float w = Widths[i];
			Quad(vh, cx - w * 0.5f, top - i - 1f, w, 1f, body);
		}
		// Highlight on the left flank.
		Quad(vh, cx - 2.5f, top - 7f, 1f, 2f, shine);
	}

	private static void Quad(VertexHelper vh, float x, float y, float w, float h, Color32 c)
	{
		int n = vh.currentVertCount;
		vh.AddVert(new Vector3(x, y), c, Vector4.zero);
		vh.AddVert(new Vector3(x, y + h), c, Vector4.zero);
		vh.AddVert(new Vector3(x + w, y + h), c, Vector4.zero);
		vh.AddVert(new Vector3(x + w, y), c, Vector4.zero);
		vh.AddTriangle(n, n + 1, n + 2);
		vh.AddTriangle(n, n + 2, n + 3);
	}
}
