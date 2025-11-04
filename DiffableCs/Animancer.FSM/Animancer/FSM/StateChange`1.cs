namespace Animancer.FSM;

public struct StateChange : IDisposable
{
	[ThreadStatic]
	private static StateChange<TState> _Current; //Field offset: 0xFFFFFFFF
	private StateMachine<TState> _StateMachine; //Field offset: 0x0
	private TState _PreviousState; //Field offset: 0x0
	private TState _NextState; //Field offset: 0x0

	public static bool IsActive
	{
		 get { } //Length: 138
	}

	public static TState NextState
	{
		 get { } //Length: 135
	}

	public static TState PreviousState
	{
		 get { } //Length: 135
	}

	public static StateMachine<TState> StateMachine
	{
		 get { } //Length: 134
	}

	internal StateChange`1(StateMachine<TState> stateMachine, TState previousState, TState nextState) { }

	public static string CurrentToString() { }

	public override void Dispose() { }

	public static bool get_IsActive() { }

	public static TState get_NextState() { }

	public static TState get_PreviousState() { }

	public static StateMachine<TState> get_StateMachine() { }

	public virtual string ToString() { }

}

