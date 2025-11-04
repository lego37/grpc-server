namespace Doozy.Runtime.Nody.Nodes;

[NodyMenuPath("Utils", "Pivot")]
public sealed class PivotNode : SimpleNode
{
	internal enum Orientation
	{
		Horizontal = 0,
		HorizontalReversed = 1,
		Vertical = 2,
		VerticalReversed = 3,
	}

	[SerializeField]
	private Orientation PivotOrientation; //Field offset: 0xB0
	[CompilerGenerated]
	private UnityAction<Orientation> <onOrientationChanged>k__BackingField; //Field offset: 0xB8

	public UnityAction<Orientation> onOrientationChanged
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public Orientation pivotOrientation
	{
		 get { } //Length: 7
		 set { } //Length: 31
	}

	public PivotNode() { }

	[CompilerGenerated]
	public UnityAction<Orientation> get_onOrientationChanged() { }

	public Orientation get_pivotOrientation() { }

	public virtual void OnEnter(FlowNode previousNode = null, FlowPort previousPort = null) { }

	[CompilerGenerated]
	public void set_onOrientationChanged(UnityAction<Orientation> value) { }

	public void set_pivotOrientation(Orientation value) { }

}

