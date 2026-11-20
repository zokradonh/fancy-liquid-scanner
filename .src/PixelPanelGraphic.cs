using UnityEngine;
using UnityEngine.UI;

namespace BetterLiquidScanner;

internal sealed class PixelPanelGraphic : MaskableGraphic
{
	internal Color BorderColor;

	internal int CornerSteps;

	internal bool RoundBottomOnly;

	internal float RoundedRadius;

	protected override void OnPopulateMesh(VertexHelper mesh)
	{
		mesh.Clear();
		Rect pixelAdjustedRect = this.GetPixelAdjustedRect();
		if (RoundBottomOnly)
		{
			float num = Mathf.Min(new float[3]
			{
				60f,
				pixelAdjustedRect.width * 0.5f,
				pixelAdjustedRect.height
			});
			for (float num2 = 0f; num2 < num; num2 += 2f)
			{
				float num3 = num - Mathf.Min(num, num2 + 1f);
				float num4 = num - Mathf.Sqrt(Mathf.Max(0f, num * num - num3 * num3));
				num4 = Mathf.Round(num4 / 2f) * 2f;
				AddQuad(mesh, pixelAdjustedRect.xMin + num4, pixelAdjustedRect.yMin + num2, pixelAdjustedRect.xMax - num4, pixelAdjustedRect.yMin + Mathf.Min(num2 + 2f, num), ((Color32)(this.color)));
			}
			AddQuad(mesh, pixelAdjustedRect.xMin, pixelAdjustedRect.yMin + num, pixelAdjustedRect.xMax, pixelAdjustedRect.yMax, ((Color32)(this.color)));
		}
		else if (RoundedRadius > 0f)
		{
			DrawRoundedRect(mesh, pixelAdjustedRect, RoundedRadius, ((Color32)(BorderColor)));
			DrawRoundedRect(mesh, new Rect(pixelAdjustedRect.x + 2f, pixelAdjustedRect.y + 2f, pixelAdjustedRect.width - 4f, pixelAdjustedRect.height - 4f), RoundedRadius - 2f, ((Color32)(this.color)));
		}
		else
		{
			DrawSteppedRect(mesh, pixelAdjustedRect, ((Color32)(BorderColor)));
			DrawSteppedRect(mesh, new Rect(pixelAdjustedRect.x + 2f, pixelAdjustedRect.y + 2f, pixelAdjustedRect.width - 4f, pixelAdjustedRect.height - 4f), ((Color32)(this.color)));
		}
	}

	private static void DrawRoundedRect(VertexHelper mesh, Rect rect, float requestedRadius, Color32 tint)
	{
		float num = Mathf.Min(new float[3]
		{
			requestedRadius,
			rect.width * 0.5f,
			rect.height * 0.5f
		});
		for (float num2 = 0f; num2 < num; num2 += 2f)
		{
			float num3 = num - Mathf.Min(num, num2 + 1f);
			float num4 = Mathf.Round((num - Mathf.Sqrt(Mathf.Max(0f, num * num - num3 * num3))) / 2f) * 2f;
			float num5 = Mathf.Min(num2 + 2f, num);
			AddQuad(mesh, rect.xMin + num4, rect.yMin + num2, rect.xMax - num4, rect.yMin + num5, tint);
			AddQuad(mesh, rect.xMin + num4, rect.yMax - num5, rect.xMax - num4, rect.yMax - num2, tint);
		}
		AddQuad(mesh, rect.xMin, rect.yMin + num, rect.xMax, rect.yMax - num, tint);
	}

	private void DrawSteppedRect(VertexHelper mesh, Rect rect, Color32 tint)
	{
		int cornerSteps = CornerSteps;
		float num = 4f * (float)cornerSteps;
		for (int i = 0; i < cornerSteps; i++)
		{
			float num2 = (float)(cornerSteps - i) * 4f;
			AddQuad(mesh, rect.xMin + num2, rect.yMin + (float)i * 4f, rect.xMax - num2, rect.yMin + (float)(i + 1) * 4f, tint);
			AddQuad(mesh, rect.xMin + num2, rect.yMax - (float)(i + 1) * 4f, rect.xMax - num2, rect.yMax - (float)i * 4f, tint);
		}
		AddQuad(mesh, rect.xMin, rect.yMin + num, rect.xMax, rect.yMax - num, tint);
	}

	private static void AddQuad(VertexHelper mesh, float left, float bottom, float right, float top, Color32 tint)
	{
		int currentVertCount = mesh.currentVertCount;
		mesh.AddVert(new Vector3(left, bottom), tint, ((Vector4)(Vector2.zero)));
		mesh.AddVert(new Vector3(left, top), tint, ((Vector4)(Vector2.zero)));
		mesh.AddVert(new Vector3(right, top), tint, ((Vector4)(Vector2.zero)));
		mesh.AddVert(new Vector3(right, bottom), tint, ((Vector4)(Vector2.zero)));
		mesh.AddTriangle(currentVertCount, currentVertCount + 1, currentVertCount + 2);
		mesh.AddTriangle(currentVertCount + 2, currentVertCount + 3, currentVertCount);
	}

	public PixelPanelGraphic()
	{
		BorderColor = Color.white;
		CornerSteps = 5;
	}
}
