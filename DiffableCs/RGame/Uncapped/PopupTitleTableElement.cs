namespace Uncapped;

public class PopupTitleTableElement : IntegerElement<PopupTitleTableElement, PopupTitleTable>
{
	public PopupType PopUpType; //Field offset: 0x18
	public LocalizedString Title; //Field offset: 0x20

	public PopupTitleTableElement() { }

	public virtual string GetName() { }

}

