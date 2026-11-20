using UnityEngine;
using UnityEngine.UI;

namespace BetterLiquidScanner;

public sealed class ScannerPinGraphic : MaskableGraphic
{
	public bool Pinned;

	protected override void OnPopulateMesh(VertexHelper vh)
	{
		vh.Clear();
		Rect rect = this.rectTransform.rect;
		float x = rect.center.x;
		float y = rect.center.y;
		Quad(vh, x - 5f, y + 5f, 10f, 1f);
		Quad(vh, x - 1f, y + 2f, 2f, 1f);
		Quad(vh, x - 2f, y + 1f, 4f, 1f);
		Quad(vh, x - 3f, y, 6f, 1f);
		Quad(vh, x - 4f, y - 1f, 8f, 1f);
		Quad(vh, x - 1f, y - 6f, 2f, 5f);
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
