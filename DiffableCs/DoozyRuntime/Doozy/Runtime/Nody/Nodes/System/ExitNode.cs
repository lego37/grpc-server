namespace Doozy.Runtime.Nody.Nodes.System;

public sealed class ExitNode : SystemNode
{

	public virtual int minNumberOfInputPorts
	{
		 get { } //Length: 6
	}

	public virtual int minNumberOfOutputPorts
	{
		 get { } //Length: 3
	}

	public ExitNode() { }

	public virtual FlowNode Clone() { }

	public virtual int get_minNumberOfInputPorts() { }

	public virtual int get_minNumberOfOutputPorts() { }

}

