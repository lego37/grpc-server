namespace Uncapped.UI;

public class SimpleDialogModel
{
	public LocalizedString Title; //Field offset: 0x10
	public LocalizedString BodyText; //Field offset: 0x18
	public SimpleDialogButtonFlags ButtonFlags; //Field offset: 0x20
	public LocalizedString Button1Text; //Field offset: 0x28
	public LocalizedString Button2Text; //Field offset: 0x30
	public LocalizedString Button3Text; //Field offset: 0x38
	public Action OnButton1Click; //Field offset: 0x40
	public Action OnButton2Click; //Field offset: 0x48
	public Action OnButton3Click; //Field offset: 0x50

	public SimpleDialogModel() { }

}

