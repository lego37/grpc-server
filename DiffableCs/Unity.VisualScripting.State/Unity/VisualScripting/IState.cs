namespace Unity.VisualScripting;

public interface IState : IGraphElementWithDebugData, IGraphElement, IGraphItem, INotifiedCollectionItem, IDisposable, IPrewarmable, IAotStubbable, IIdentifiable, IAnalyticsIdentifiable, IGraphElementWithData
{

	public bool canBeDestination
	{
		 get { } //Length: 0
	}

	public bool canBeSource
	{
		 get { } //Length: 0
	}

	public StateGraph graph
	{
		 get { } //Length: 0
	}

	public IEnumerable<IStateTransition> incomingTransitions
	{
		 get { } //Length: 0
	}

	public bool isStart
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public IEnumerable<IStateTransition> outgoingTransitions
	{
		 get { } //Length: 0
	}

	public Vector2 position
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public IEnumerable<IStateTransition> transitions
	{
		 get { } //Length: 0
	}

	public float width
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public bool get_canBeDestination() { }

	public bool get_canBeSource() { }

	public StateGraph get_graph() { }

	public IEnumerable<IStateTransition> get_incomingTransitions() { }

	public bool get_isStart() { }

	public IEnumerable<IStateTransition> get_outgoingTransitions() { }

	public Vector2 get_position() { }

	public IEnumerable<IStateTransition> get_transitions() { }

	public float get_width() { }

	public void OnBranchTo(Flow flow, IState destination) { }

	public void OnEnter(Flow flow, StateEnterReason reason) { }

	public void OnExit(Flow flow, StateExitReason reason) { }

	public void set_isStart(bool value) { }

	public void set_position(Vector2 value) { }

	public void set_width(float value) { }

}

