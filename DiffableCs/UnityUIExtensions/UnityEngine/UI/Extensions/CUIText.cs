namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Effects/Extensions/Curly UI Text")]
[RequireComponent(typeof(TMP_Text))]
[RequireComponent(typeof(RectTransform))]
public class CUIText : CUIGraphic
{

	public CUIText() { }

	public virtual void ReportSet() { }

}

