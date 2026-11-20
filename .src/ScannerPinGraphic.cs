using UnityEngine;
using UnityEngine.UI;

namespace BetterLiquidScanner;

public sealed class ScannerPinGraphic : MaskableGraphic
{
	public bool Pinned;

	protected override void OnPopulateMesh(VertexHelper vh)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		vh.Clear();
		Rect rect = ((Graphic)this).rectTransform.rect;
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
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		int currentVertCount = vh.currentVertCount;
		vh.AddVert(new Vector3(x, y), ((Color32)(((Graphic)this).color)), ((Vector4)(Vector2.zero)));
		vh.AddVert(new Vector3(x, y + h), ((Color32)(((Graphic)this).color)), ((Vector4)(Vector2.zero)));
		vh.AddVert(new Vector3(x + w, y + h), ((Color32)(((Graphic)this).color)), ((Vector4)(Vector2.zero)));
		vh.AddVert(new Vector3(x + w, y), ((Color32)(((Graphic)this).color)), ((Vector4)(Vector2.zero)));
		vh.AddTriangle(currentVertCount, currentVertCount + 1, currentVertCount + 2);
		vh.AddTriangle(currentVertCount, currentVertCount + 2, currentVertCount + 3);
	}
}
