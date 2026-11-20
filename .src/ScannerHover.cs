using UnityEngine;
using UnityEngine.EventSystems;

namespace BetterLiquidScanner;

public sealed class ScannerHover : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	public bool IsHovered { get; private set; }

	public void OnPointerEnter(PointerEventData data)
	{
		IsHovered = true;
	}

	public void OnPointerExit(PointerEventData data)
	{
		IsHovered = false;
	}

	private void OnDisable()
	{
		IsHovered = false;
	}
}
