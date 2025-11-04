namespace Uncapped;

public abstract class FSMState
{
	[CompilerGenerated]
	private FSMState<T> <NextState>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private T <Context>k__BackingField; //Field offset: 0x0

	public internal T Context
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 82
	}

	private string Name
	{
		private get { } //Length: 58
	}

	internal FSMState<T> NextState
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	protected FSMState`1() { }

	[CompilerGenerated]
	public T get_Context() { }

	private string get_Name() { }

	[CompilerGenerated]
	internal FSMState<T> get_NextState() { }

	[CompilerGenerated]
	internal void set_Context(T value) { }

	[CompilerGenerated]
	private void set_NextState(FSMState<T> value) { }

	public virtual string ToString() { }

	public override void TransitionIn() { }

	public override void TransitioningFrom(FSMState<T> previousState) { }

	public override void TransitionOut() { }

	protected FSMStatus TransitionTo(FSMState<T> nextState) { }

	public override FSMStatus Update() { }

}

