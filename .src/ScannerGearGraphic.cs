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
		mesh.Clear();
		Rect rect = this.rectTransform.rect;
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
					mesh.AddVert(new Vector3(num, num2), ((Color32)(this.color)), ((Vector4)(Vector2.zero)));
					mesh.AddVert(new Vector3(num, num2 + 0.625f), ((Color32)(this.color)), ((Vector4)(Vector2.zero)));
					mesh.AddVert(new Vector3(num + 0.625f, num2 + 0.625f), ((Color32)(this.color)), ((Vector4)(Vector2.zero)));
					mesh.AddVert(new Vector3(num + 0.625f, num2), ((Color32)(this.color)), ((Vector4)(Vector2.zero)));
					mesh.AddTriangle(currentVertCount, currentVertCount + 1, currentVertCount + 2);
					mesh.AddTriangle(currentVertCount, currentVertCount + 2, currentVertCount + 3);
				}
			}
		}
	}
}
