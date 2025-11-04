namespace Uncapped.UI;

public class LoadingTooltip
{
	public LocalizedString Text; //Field offset: 0x10
	public List<InputActionReference> HotkeyReferences; //Field offset: 0x18
	public bool ShowInProvingGround; //Field offset: 0x20

	public LoadingTooltip() { }

	public string GetLocalizedTooltipString() { }

}

