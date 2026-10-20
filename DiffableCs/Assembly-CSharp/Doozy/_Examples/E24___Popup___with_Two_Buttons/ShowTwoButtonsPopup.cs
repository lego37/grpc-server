namespace Doozy._Examples.E24___Popup___with_Two_Buttons;

public class ShowTwoButtonsPopup : MonoBehaviour
{
	[Header("Prefab Name")]
	public string PopupName; //Field offset: 0x20
	[Header("Labels")]
	public string Title; //Field offset: 0x28
	public string Message; //Field offset: 0x30
	[Space(5)]
	public string LeftButtonLabel; //Field offset: 0x38
	public UnityEvent OnClickLeftButton; //Field offset: 0x40
	[Space(5)]
	public string RightButtonLabel; //Field offset: 0x48
	public UnityEvent OnClickRightButton; //Field offset: 0x50

	public ShowTwoButtonsPopup() { }

	public void Show() { }

}

