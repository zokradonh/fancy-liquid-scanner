using UnityEngine;
using UnityEngine.UI;

namespace BetterLiquidScanner;

internal sealed class SettingsCasingGraphic : MaskableGraphic
{
	internal const float CornerRadius = 38f;

	internal const float ScreenInset = 16f;

	internal Sprite Source;

	public override Texture mainTexture
	{
		get
		{
			if (!((Object)(object)Source != (Object)null))
			{
				return ((Graphic)this).mainTexture;
			}
			return (Texture)(object)Source.texture;
		}
	}

	protected override void OnPopulateMesh(VertexHelper mesh)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		mesh.Clear();
		if (!((Object)(object)Source == (Object)null))
		{
			Rect rect = ((Graphic)this).rectTransform.rect;
			Rect textureRect = Source.textureRect;
			float num = textureRect.width / 211f;
			float num2 = 22f * num;
			float num3 = textureRect.x + textureRect.width * 0.5f;
			float y = textureRect.y;
			Quad(mesh, rect.xMin + 38f, rect.yMin + 38f, rect.xMax - 38f, rect.yMax - 38f, num3, y + 7f * num, num3, y + 7f * num);
			Quad(mesh, rect.xMin, rect.yMin, rect.xMin + 38f, rect.yMin + 38f, textureRect.x, y, textureRect.x + num2, y + num2);
			Quad(mesh, rect.xMax - 38f, rect.yMin, rect.xMax, rect.yMin + 38f, textureRect.xMax - num2, y, textureRect.xMax, y + num2);
			Quad(mesh, rect.xMin, rect.yMax - 38f, rect.xMin + 38f, rect.yMax, textureRect.x, y + num2, textureRect.x + num2, y);
			Quad(mesh, rect.xMax - 38f, rect.yMax - 38f, rect.xMax, rect.yMax, textureRect.xMax - num2, y + num2, textureRect.xMax, y);
			Quad(mesh, rect.xMin + 38f, rect.yMin, rect.xMax - 38f, rect.yMin + 38f, num3, y, num3, y + num2);
			Quad(mesh, rect.xMin + 38f, rect.yMax - 38f, rect.xMax - 38f, rect.yMax, num3, y + num2, num3, y);
			Quad(mesh, rect.xMin, rect.yMin + 38f, rect.xMin + 38f, rect.yMax - 38f, textureRect.x, y + num2, textureRect.x + num2, y + num2);
			Quad(mesh, rect.xMax - 38f, rect.yMin + 38f, rect.xMax, rect.yMax - 38f, textureRect.xMax - num2, y + num2, textureRect.xMax, y + num2);
		}
	}

	private void Quad(VertexHelper m, float l, float b, float r, float t, float u0, float v0, float u1, float v1)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		float num = ((Texture)Source.texture).width;
		float num2 = ((Texture)Source.texture).height;
		int currentVertCount = m.currentVertCount;
		m.AddVert(new Vector3(l, b), ((Color32)(((Graphic)this).color)), ((Vector4)(new Vector2(u0 / num, v0 / num2))));
		m.AddVert(new Vector3(l, t), ((Color32)(((Graphic)this).color)), ((Vector4)(new Vector2(u0 / num, v1 / num2))));
		m.AddVert(new Vector3(r, t), ((Color32)(((Graphic)this).color)), ((Vector4)(new Vector2(u1 / num, v1 / num2))));
		m.AddVert(new Vector3(r, b), ((Color32)(((Graphic)this).color)), ((Vector4)(new Vector2(u1 / num, v0 / num2))));
		m.AddTriangle(currentVertCount, currentVertCount + 1, currentVertCount + 2);
		m.AddTriangle(currentVertCount, currentVertCount + 2, currentVertCount + 3);
	}
}
