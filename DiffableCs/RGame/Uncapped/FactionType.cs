namespace Uncapped;

public class FactionType : IntegerElement<FactionType, FactionTable>
{
	public string Name; //Field offset: 0x18

	public FactionType() { }

	public virtual string GetName() { }

}

