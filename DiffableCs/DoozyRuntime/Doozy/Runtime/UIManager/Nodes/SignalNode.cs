namespace Doozy.Runtime.UIManager.Nodes;

[NodyMenuPath("UI Manager", "Signal")]
public sealed class SignalNode : SimpleNode
{
	public SignalPayload Payload; //Field offset: 0xB0

	public SignalNode() { }

	public virtual void OnEnter(FlowNode previousNode = null, FlowPort previousPort = null) { }

}

