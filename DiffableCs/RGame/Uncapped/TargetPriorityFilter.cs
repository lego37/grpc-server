namespace Uncapped;

public struct TargetPriorityFilter
{
	[SerializeField]
	public LabelFilter Filter; //Field offset: 0x0
	[SerializeField]
	public bool LowThreat; //Field offset: 0x8

	public void FromProto(TargetPriorityFilter proto) { }

	public TargetPriorityFilter ToProto() { }

}

