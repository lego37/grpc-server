namespace Unity.VisualScripting;

[AddComponentMenu("Visual Scripting/State Machine")]
[DisableAnnotation]
[RequireComponent(typeof(Variables))]
public sealed class StateMachine : EventMachine<StateGraph, StateGraphAsset>
{

	public StateMachine() { }

	public virtual StateGraph DefaultGraph() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	protected virtual void OnInstantiateWhileEnabled() { }

	protected virtual void OnUninstantiateWhileEnabled() { }

	[ContextMenu("Show Data...")]
	protected virtual void ShowData() { }

}

