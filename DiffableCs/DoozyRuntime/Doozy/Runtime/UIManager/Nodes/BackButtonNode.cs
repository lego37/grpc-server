namespace Doozy.Runtime.UIManager.Nodes;

[NodyMenuPath("UI Manager", "Back Button")]
public sealed class BackButtonNode : SimpleNode
{
	internal enum Command
	{
		Disable = 0,
		Enable = 1,
		EnableByForce = 2,
	}

	public Command NodeCommand; //Field offset: 0xB0

	public BackButtonNode() { }

	public virtual void OnEnter(FlowNode previousNode = null, FlowPort previousPort = null) { }

}

