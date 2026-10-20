namespace UltEvents;

public class UltEvent : UltEventBase, IUltEvent<T0>, IUltEventBase
{
	private Action<T0> _DynamicCalls; //Field offset: 0x0

	public override event Action<T0> DynamicCalls
	{
		 add { } //Length: 269
		 remove { } //Length: 269
	}

	public event Action<T0> PersistentCalls
	{
		 add { } //Length: 26
		 remove { } //Length: 26
	}

	protected virtual Delegate DynamicCallsBase
	{
		 get { } //Length: 5
		 set { } //Length: 193
	}

	public virtual int ParameterCount
	{
		 get { } //Length: 6
	}

	public UltEvent`1() { }

	public override void add_DynamicCalls(Action<T0> value) { }

	public void add_PersistentCalls(Action<T0> value) { }

	public static void AddDynamicCall(ref UltEvent<T0>& e, Action<T0> method) { }

	protected virtual Delegate get_DynamicCallsBase() { }

	public virtual int get_ParameterCount() { }

	public override void Invoke(T0 parameter0) { }

	public override void InvokeSafe(T0 parameter0) { }

	public static UltEvent<T0> op_Addition(UltEvent<T0> e, Action<T0> method) { }

	public static UltEvent<T0> op_Implicit(Action<T0> method) { }

	public static UltEvent<T0> op_Subtraction(UltEvent<T0> e, Action<T0> method) { }

	public override void remove_DynamicCalls(Action<T0> value) { }

	public void remove_PersistentCalls(Action<T0> value) { }

	public static void RemoveDynamicCall(ref UltEvent<T0>& e, Action<T0> method) { }

	protected virtual void set_DynamicCallsBase(Delegate value) { }

}

