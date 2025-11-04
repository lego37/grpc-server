namespace Uncapped;

public class CosmeticSlotLabel : IntegerElement<CosmeticSlotLabel, CosmeticSlotLabelTable>
{
	public string Name; //Field offset: 0x18

	public CosmeticSlotLabel() { }

	public virtual string GetName() { }

}

