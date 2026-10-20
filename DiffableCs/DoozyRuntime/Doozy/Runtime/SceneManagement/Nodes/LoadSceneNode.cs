namespace Doozy.Runtime.SceneManagement.Nodes;

[NodyMenuPath("Scene Management", "Load Scene")]
public sealed class LoadSceneNode : SimpleNode
{
	public GetSceneBy GetSceneBy; //Field offset: 0xB0
	public LoadSceneMode LoadSceneMode; //Field offset: 0xB4
	public bool AllowSceneActivation; //Field offset: 0xB8
	public float SceneActivationDelay; //Field offset: 0xBC
	public int SceneBuildIndex; //Field offset: 0xC0
	public string SceneName; //Field offset: 0xC8
	public bool WaitForSceneToLoad; //Field offset: 0xD0
	public bool PreventLoadingSameScene; //Field offset: 0xD1
	public bool ConnectProgressor; //Field offset: 0xD2
	public ProgressorId ProgressorId; //Field offset: 0xD8

	public LoadSceneNode() { }

	[CompilerGenerated]
	private void <Run>b__12_0() { }

	[CompilerGenerated]
	private void <Run>b__12_1() { }

	[CompilerGenerated]
	private void <Run>b__12_2() { }

	[CompilerGenerated]
	private void <Run>b__12_3() { }

	public virtual void OnEnter(FlowNode previousNode = null, FlowPort previousPort = null) { }

	private void Run() { }

}

