namespace Uncapped;

public class TargetPriorityFilterType : IntegerElement<TargetPriorityFilterType, TargetPriorityFilterTable>
{
	public string Name; //Field offset: 0x18
	public TargetPriorityFilter[] TargetFilters; //Field offset: 0x20

	public TargetPriorityFilterType() { }

	public virtual string GetName() { }

}

