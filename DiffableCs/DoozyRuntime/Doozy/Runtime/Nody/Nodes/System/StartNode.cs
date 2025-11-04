namespace Doozy.Runtime.Nody.Nodes.System;

public sealed class StartNode : SystemNode
{

	public virtual int minNumberOfInputPorts
	{
		 get { } //Length: 3
	}

	public virtual int minNumberOfOutputPorts
	{
		 get { } //Length: 6
	}

	public StartNode() { }

	public virtual FlowNode Clone() { }

	public virtual int get_minNumberOfInputPorts() { }

	public virtual int get_minNumberOfOutputPorts() { }

	public virtual void OnEnter(FlowNode previousNode = null, FlowPort previousPort = null) { }

}

