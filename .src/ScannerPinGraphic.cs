using UnityEngine;
using UnityEngine.UI;

namespace FancyLiquidScanner;

public sealed class ScannerPinGraphic : MaskableGraphic
{
	public bool Pinned;

	protected override void OnPopulateMesh(VertexHelper vh)
	{
		vh.Clear();
		Rect rect = this.rectTransform.rect;
		// Drawn in screen pixels: on a pixel-perfect canvas scaled below 1 (0.75 at 1440x810) a 1-unit
		// stroke is 0.75 px and both of its edges can snap to the same pixel row, so the bar vanished.
		Canvas root = canvas;
		float u = (root != null && root.scaleFactor > 0f) ? Mathf.Max(1f, 1f / root.scaleFactor) : 1f;
		float x = rect.center.x;
		float y = rect.center.y;
		Quad(vh, x - 5f * u, y + 5f * u, 10f * u, u);
		Quad(vh, x - u, y + 2f * u, 2f * u, u);
		Quad(vh, x - 2f * u, y + u, 4f * u, u);
		Quad(vh, x - 3f * u, y, 6f * u, u);
		Quad(vh, x - 4f * u, y - u, 8f * u, u);
		Quad(vh, x - u, y - 6f * u, 2f * u, 5f * u);
	}

	private void Quad(VertexHelper vh, float x, float y, float w, float h)
	{
		int currentVertCount = vh.currentVertCount;
		vh.AddVert(new Vector3(x, y), ((Color32)(this.color)), ((Vector4)(Vector2.zero)));
		vh.AddVert(new Vector3(x, y + h), ((Color32)(this.color)), ((Vector4)(Vector2.zero)));
		vh.AddVert(new Vector3(x + w, y + h), ((Color32)(this.color)), ((Vector4)(Vector2.zero)));
		vh.AddVert(new Vector3(x + w, y), ((Color32)(this.color)), ((Vector4)(Vector2.zero)));
		vh.AddTriangle(currentVertCount, currentVertCount + 1, currentVertCount + 2);
		vh.AddTriangle(currentVertCount, currentVertCount + 2, currentVertCount + 3);
	}
}
