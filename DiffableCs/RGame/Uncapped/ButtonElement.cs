namespace Uncapped;

public class ButtonElement : IntegerElement<ButtonElement, ButtonTable>
{
	public string Name; //Field offset: 0x18
	public Sprite Base; //Field offset: 0x20
	public Sprite Pressed; //Field offset: 0x28
	public Sprite Highlighted; //Field offset: 0x30
	public Sprite Disabled; //Field offset: 0x38
	public Sprite Selected; //Field offset: 0x40
	[Tooltip("Alpha value for hotkey when it's interactable")]
	public Color HotKeyAlphaInteractable; //Field offset: 0x48
	[Tooltip("Alpha value for hotkey when it's NOT interactable")]
	public Color HotKeyAlphaNonInteractable; //Field offset: 0x58

	public ButtonElement() { }

	public virtual string GetName() { }

}

