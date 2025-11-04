namespace Uncapped.UI;

public class SplitDamageModifierDisplay : IDamageModifierDisplay
{
	public SingleDamageModifierDisplay[] Displays; //Field offset: 0x10

	public SplitDamageModifierDisplay() { }

	private override IEnumerable<SingleDamageModifierDisplay> Uncapped.UI.IDamageModifierDisplay.GetDamageModifierDisplays() { }

}

