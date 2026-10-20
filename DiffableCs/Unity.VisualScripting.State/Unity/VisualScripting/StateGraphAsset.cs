namespace Unity.VisualScripting;

[CreateAssetMenu(menuName = "Visual Scripting/State Graph", fileName = "New State Graph", order = 81)]
[HelpURL("https://docs.unity3d.com/Packages/com.unity.visualscripting@latest/index.html?subfolder=/manual/vs-state-graphs-intro.html")]
[TypeIcon(typeof(StateGraph))]
public sealed class StateGraphAsset : Macro<StateGraph>
{

	public StateGraphAsset() { }

	public virtual StateGraph DefaultGraph() { }

	[ContextMenu("Show Data...")]
	protected virtual void ShowData() { }

}

