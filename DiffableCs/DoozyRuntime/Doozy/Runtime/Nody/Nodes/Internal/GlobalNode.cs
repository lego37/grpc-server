namespace Doozy.Runtime.Nody.Nodes.Internal;

public abstract class GlobalNode : FlowNode
{

	protected GlobalNode() { }

	public virtual void OnExit(bool goingBackwards) { }

}

