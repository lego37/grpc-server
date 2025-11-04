namespace Unity.VisualScripting;

[TypeIcon(typeof(StateGraph))]
[UnitCategory("Graphs/Graph Nodes")]
public sealed class HasStateGraph : HasGraph<StateGraph, StateGraphAsset, StateMachine>
{
	[CompilerGenerated]
	private StateGraphContainerType <containerType>k__BackingField; //Field offset: 0xB8

	[Inspectable]
	[Serialize]
	[UnitHeaderInspectable]
	[UsedImplicitly]
	public StateGraphContainerType containerType
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	protected virtual bool isGameObject
	{
		 get { } //Length: 11
	}

	public HasStateGraph() { }

	[CompilerGenerated]
	public StateGraphContainerType get_containerType() { }

	protected virtual bool get_isGameObject() { }

	[CompilerGenerated]
	public void set_containerType(StateGraphContainerType value) { }

}

