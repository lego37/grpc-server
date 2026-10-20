namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/ResetSelectableHighlight", 31)]
[RequireComponent(typeof(Selectable))]
public class ResetSelectableHighlight : MonoBehaviour, IPointerExitHandler, IEventSystemHandler
{
	[SerializeField]
	private Selectable attachedSelectable; //Field offset: 0x20

	public ResetSelectableHighlight() { }

	private void Awake() { }

	public override void OnPointerExit(PointerEventData eventData) { }

}

