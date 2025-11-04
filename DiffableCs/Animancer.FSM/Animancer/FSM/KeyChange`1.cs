namespace Animancer.FSM;

public struct KeyChange : IDisposable
{
	[ThreadStatic]
	private static KeyChange<TKey> _Current; //Field offset: 0xFFFFFFFF
	private IKeyedStateMachine<TKey> _StateMachine; //Field offset: 0x0
	private TKey _PreviousKey; //Field offset: 0x0
	private TKey _NextKey; //Field offset: 0x0

	public static bool IsActive
	{
		 get { } //Length: 135
	}

	public static TKey NextKey
	{
		 get { } //Length: 257
	}

	public static TKey PreviousKey
	{
		 get { } //Length: 257
	}

	public static IKeyedStateMachine<TKey> StateMachine
	{
		 get { } //Length: 131
	}

	internal KeyChange`1(IKeyedStateMachine<TKey> stateMachine, TKey previousKey, TKey nextKey) { }

	public static string CurrentToString() { }

	public override void Dispose() { }

	public static bool get_IsActive() { }

	public static TKey get_NextKey() { }

	public static TKey get_PreviousKey() { }

	public static IKeyedStateMachine<TKey> get_StateMachine() { }

	public virtual string ToString() { }

}

