namespace Uncapped;

public class PresentationLabel : IntegerElement<PresentationLabel, PresentationLabelTable>
{
	[SerializeField]
	private string _name; //Field offset: 0x18

	public PresentationLabel() { }

	public virtual string GetName() { }

}

