namespace Uncapped;

public class DirectionalSectorPriorityFilterType : IntegerElement<DirectionalSectorPriorityFilterType, DirectionalSectorPriorityFilterTable>
{
	public string Name; //Field offset: 0x18
	public LabelFilter Label; //Field offset: 0x20
	public PresentationLabelFilter Presentation; //Field offset: 0x28

	public DirectionalSectorPriorityFilterType() { }

	public virtual string GetName() { }

}

