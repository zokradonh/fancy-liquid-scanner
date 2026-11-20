using UnityEngine;
using UnityEngine.UI;

namespace BetterLiquidScanner;

public sealed class ScannerGearGraphic : MaskableGraphic
{
	private static readonly string[] Pixels = new string[32]
	{
		"..............####..............", "..............####..............", "......##....########....##......", "......##....########....##......", "....######..########..######....", "....######..########..######....", "..############################..", "..############################..", "....########################....", "....########################....",
		"......########....########......", "......########....########......", "..##########........##########..", "..##########........##########..", "##########............##########", "##########............##########", "##########............##########", "##########............##########", "..##########........##########..", "..##########........##########..",
		"......########....########......", "......########....########......", "....########################....", "....########################....", "..############################..", "..############################..", "....######..########..######....", "....######..########..######....", "......##....########....##......", "......##....########....##......",
		"..............####..............", "..............####.............."
	};

	protected override void OnPopulateMesh(VertexHelper mesh)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		mesh.Clear();
		Rect rect = ((Graphic)this).rectTransform.rect;
		Vector2 center = rect.center;
		for (int i = 0; i < Pixels.Length; i++)
		{
			for (int j = 0; j < Pixels[i].Length; j++)
			{
				if (Pixels[i][j] == '#')
				{
					float num = center.x + ((float)j - (float)Pixels[i].Length * 0.5f) * 0.625f;
					float num2 = center.y + ((float)Pixels.Length * 0.5f - 1f - (float)i) * 0.625f;
					int currentVertCount = mesh.currentVertCount;
					mesh.AddVert(new Vector3(num, num2), ((Color32)(((Graphic)this).color)), ((Vector4)(Vector2.zero)));
					mesh.AddVert(new Vector3(num, num2 + 0.625f), ((Color32)(((Graphic)this).color)), ((Vector4)(Vector2.zero)));
					mesh.AddVert(new Vector3(num + 0.625f, num2 + 0.625f), ((Color32)(((Graphic)this).color)), ((Vector4)(Vector2.zero)));
					mesh.AddVert(new Vector3(num + 0.625f, num2), ((Color32)(((Graphic)this).color)), ((Vector4)(Vector2.zero)));
					mesh.AddTriangle(currentVertCount, currentVertCount + 1, currentVertCount + 2);
					mesh.AddTriangle(currentVertCount, currentVertCount + 2, currentVertCount + 3);
				}
			}
		}
	}
}
