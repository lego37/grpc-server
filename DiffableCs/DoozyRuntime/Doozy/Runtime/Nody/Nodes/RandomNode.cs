namespace Doozy.Runtime.Nody.Nodes;

[NodyMenuPath("Utils", "Random")]
public sealed class RandomNode : SimpleNode
{
	private readonly List<Int32> m_SelectChances; //Field offset: 0xB0
	[CompilerGenerated]
	private int <maxChance>k__BackingField; //Field offset: 0xB8

	public private int maxChance
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public virtual bool showClearGraphHistoryInEditor
	{
		 get { } //Length: 3
	}

	public RandomNode() { }

	public virtual FlowPort AddOutputPort(PortCapacity capacity = 0) { }

	[CompilerGenerated]
	public int get_maxChance() { }

	public virtual bool get_showClearGraphHistoryInEditor() { }

	public virtual void OnEnter(FlowNode previousNode = null, FlowPort previousPort = null) { }

	private void SelectRandomOutput() { }

	[CompilerGenerated]
	private void set_maxChance(int value) { }

	public void UpdateMaxChance() { }

}

