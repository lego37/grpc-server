namespace Uncapped;

public class TransformLabel : IntegerElement<TransformLabel, TransformLabelTable>
{
	public string Name; //Field offset: 0x18

	public TransformLabel() { }

	public virtual string GetName() { }

}

