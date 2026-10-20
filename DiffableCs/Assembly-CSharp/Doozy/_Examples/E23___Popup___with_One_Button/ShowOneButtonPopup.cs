namespace Doozy._Examples.E23___Popup___with_One_Button;

public class ShowOneButtonPopup : MonoBehaviour
{
	[Header("Prefab Name")]
	public string PopupName; //Field offset: 0x20
	[Header("Labels")]
	public string Title; //Field offset: 0x28
	public string Message; //Field offset: 0x30
	[Space(5)]
	public string ButtonLabel; //Field offset: 0x38
	public UnityEvent OnClick; //Field offset: 0x40

	public ShowOneButtonPopup() { }

	public void Show() { }

}

