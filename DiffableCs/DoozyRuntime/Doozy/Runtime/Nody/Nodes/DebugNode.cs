namespace Doozy.Runtime.Nody.Nodes;

[NodyMenuPath("Utils", "Debug")]
public sealed class DebugNode : SimpleNode
{
	[SerializeField]
	private string Message; //Field offset: 0xB0

	public string message
	{
		 get { } //Length: 8
		 set { } //Length: 82
	}

	public virtual int minNumberOfInputPorts
	{
		 get { } //Length: 6
	}

	public virtual int minNumberOfOutputPorts
	{
		 get { } //Length: 6
	}

	public DebugNode() { }

	public virtual FlowNode Clone() { }

	public string get_message() { }

	public virtual int get_minNumberOfInputPorts() { }

	public virtual int get_minNumberOfOutputPorts() { }

	public virtual void OnEnter(FlowNode previousNode = null, FlowPort previousPort = null) { }

	public void set_message(string value) { }

}

