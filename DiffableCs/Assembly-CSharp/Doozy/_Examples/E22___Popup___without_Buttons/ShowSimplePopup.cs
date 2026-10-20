namespace Doozy._Examples.E22___Popup___without_Buttons;

public class ShowSimplePopup : MonoBehaviour
{
	[Header("Prefab Name")]
	public string PopupName; //Field offset: 0x20
	[Header("Labels")]
	public string Title; //Field offset: 0x28
	public string Message; //Field offset: 0x30

	public ShowSimplePopup() { }

	public void Show() { }

}

