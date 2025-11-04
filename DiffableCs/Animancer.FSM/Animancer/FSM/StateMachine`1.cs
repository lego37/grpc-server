namespace Animancer.FSM;

[HelpURL("https://kybernetik.com.au/animancer/api/Animancer.FSM/StateMachine_1")]
public class StateMachine : IStateMachine
{
	internal class InputBuffer : InputBuffer<TState, StateMachine`1<TState>>
	{

		public InputBuffer() { }

		public InputBuffer(StateMachine<TState> stateMachine) { }

	}

	internal class InputBuffer
	{
		private TStateMachine _StateMachine; //Field offset: 0x0
		[CompilerGenerated]
		private TState <State>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private float <TimeOut>k__BackingField; //Field offset: 0x0

		public bool IsActive
		{
			 get { } //Length: 9
		}

		public TState State
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 82
		}

		public TStateMachine StateMachine
		{
			 get { } //Length: 5
			 set { } //Length: 101
		}

		public float TimeOut
		{
			[CompilerGenerated]
			 get { } //Length: 6
			[CompilerGenerated]
			 set { } //Length: 6
		}

		public InputBuffer`1() { }

		public InputBuffer`1(TStateMachine stateMachine) { }

		public void Buffer(TState state, float timeOut) { }

		public override void Clear() { }

		public bool get_IsActive() { }

		[CompilerGenerated]
		public TState get_State() { }

		public TStateMachine get_StateMachine() { }

		[CompilerGenerated]
		public float get_TimeOut() { }

		[CompilerGenerated]
		public void set_State(TState value) { }

		public void set_StateMachine(TStateMachine value) { }

		[CompilerGenerated]
		public void set_TimeOut(float value) { }

		protected override bool TryEnterState() { }

		public bool Update() { }

		public bool Update(float deltaTime) { }

	}

	internal class StateSelector : SortedList<Single, TState>
	{

		public StateSelector() { }

		public void Add(TPrioritizable state) { }

	}

	internal class WithDefault : StateMachine<TState>
	{
		[SerializeField]
		private TState _DefaultState; //Field offset: 0x0
		public readonly Action ForceSetDefaultState; //Field offset: 0x0

		public TState DefaultState
		{
			 get { } //Length: 5
			 set { } //Length: 120
		}

		public WithDefault() { }

		public WithDefault(TState defaultState) { }

		[CompilerGenerated]
		private void <.ctor>b__5_0() { }

		public TState get_DefaultState() { }

		public virtual void InitializeAfterDeserialize() { }

		public void set_DefaultState(TState value) { }

		public bool TryResetDefaultState() { }

		public bool TrySetDefaultState() { }

	}

	[SerializeField]
	private TState _CurrentState; //Field offset: 0x0

	private override object Animancer.FSM.IStateMachine.CurrentState
	{
		private get { } //Length: 5
	}

	private override object Animancer.FSM.IStateMachine.NextState
	{
		private get { } //Length: 38
	}

	private override object Animancer.FSM.IStateMachine.PreviousState
	{
		private get { } //Length: 38
	}

	public TState CurrentState
	{
		 get { } //Length: 5
	}

	public TState NextState
	{
		 get { } //Length: 20
	}

	public TState PreviousState
	{
		 get { } //Length: 20
	}

	public StateMachine`1() { }

	public StateMachine`1(TState state) { }

	private override bool Animancer.FSM.IStateMachine.CanSetState(object state) { }

	private override object Animancer.FSM.IStateMachine.CanSetState(IList states) { }

	private override void Animancer.FSM.IStateMachine.ForceSetState(object state) { }

	private override object Animancer.FSM.IStateMachine.get_CurrentState() { }

	private override object Animancer.FSM.IStateMachine.get_NextState() { }

	private override object Animancer.FSM.IStateMachine.get_PreviousState() { }

	private override void Animancer.FSM.IStateMachine.SetAllowNullStates(bool allow) { }

	private override bool Animancer.FSM.IStateMachine.TryResetState(object state) { }

	private override bool Animancer.FSM.IStateMachine.TryResetState(IList states) { }

	private override bool Animancer.FSM.IStateMachine.TrySetState(IList states) { }

	private override bool Animancer.FSM.IStateMachine.TrySetState(object state) { }

	public bool CanSetState(TState state) { }

	public TState CanSetState(IList<TState> states) { }

	public void ForceSetState(TState state) { }

	public TState get_CurrentState() { }

	public TState get_NextState() { }

	public TState get_PreviousState() { }

	public override void InitializeAfterDeserialize() { }

	[Conditional("UNITY_ASSERTIONS")]
	public void SetAllowNullStates(bool allow = true) { }

	public virtual string ToString() { }

	public bool TryResetState(IList<TState> states) { }

	public bool TryResetState(TState state) { }

	public bool TrySetState(IList<TState> states) { }

	public bool TrySetState(TState state) { }

}

