namespace Doozy.Runtime.SceneManagement.Nodes;

[NodyMenuPath("Scene Management", "Unload Scene")]
public sealed class UnloadSceneNode : SimpleNode
{
	public GetSceneBy GetSceneBy; //Field offset: 0xB0
	public int SceneBuildIndex; //Field offset: 0xB4
	public string SceneName; //Field offset: 0xB8
	public bool WaitForSceneToUnload; //Field offset: 0xC0

	public UnloadSceneNode() { }

	public virtual void OnEnter(FlowNode previousNode = null, FlowPort previousPort = null) { }

	private void Run() { }

	private void SceneUnloaded(Scene unloadedScene) { }

}

