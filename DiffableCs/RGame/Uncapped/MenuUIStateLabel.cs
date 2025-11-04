namespace Uncapped;

public class MenuUIStateLabel : IntegerElement<MenuUIStateLabel, MenuUIStateTable>
{
	public string Name; //Field offset: 0x18

	public MenuUIStateLabel() { }

	public virtual string GetName() { }

}

