namespace Doozy.Runtime.Nody.Nodes;

[NodyMenuPath("System", "Application Quit")]
public sealed class ApplicationQuitNode : SimpleNode
{

	public ApplicationQuitNode() { }

	public virtual void OnEnter(FlowNode previousNode = null, FlowPort previousPort = null) { }

}

