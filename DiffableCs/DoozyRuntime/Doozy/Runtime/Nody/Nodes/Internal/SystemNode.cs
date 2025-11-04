namespace Doozy.Runtime.Nody.Nodes.Internal;

public abstract class SystemNode : FlowNode
{
	[SerializeField]
	private SystemNodeType SystemNodeType; //Field offset: 0xB0

	public SystemNodeType systemNodeType
	{
		 get { } //Length: 7
	}

	protected SystemNode(SystemNodeType type) { }

	public SystemNodeType get_systemNodeType() { }

}

