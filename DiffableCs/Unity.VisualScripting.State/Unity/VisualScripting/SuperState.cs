namespace Unity.VisualScripting;

[TypeIcon(typeof(StateGraph))]
public sealed class SuperState : NesterState<StateGraph, StateGraphAsset>, IGraphEventListener
{

	public SuperState() { }

	public SuperState(StateGraphAsset macro) { }

	public virtual StateGraph DefaultGraph() { }

	public override bool IsListening(GraphPointer pointer) { }

	protected virtual void OnEnterImplementation(Flow flow) { }

	protected virtual void OnExitImplementation(Flow flow) { }

	public override void StartListening(GraphStack stack) { }

	public override void StopListening(GraphStack stack) { }

	public static SuperState WithStart() { }

}

