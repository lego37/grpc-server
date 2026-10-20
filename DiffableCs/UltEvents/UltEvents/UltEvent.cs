namespace UltEvents;

public sealed class UltEvent : UltEventBase, IUltEvent, IUltEventBase
{
	private Action _DynamicCalls; //Field offset: 0x18

	public override event Action DynamicCalls
	{
		 add { } //Length: 224
		 remove { } //Length: 224
	}

	public event Action PersistentCalls
	{
		 add { } //Length: 8
		 remove { } //Length: 8
	}

	protected virtual Delegate DynamicCallsBase
	{
		 get { } //Length: 5
		 set { } //Length: 156
	}

	public virtual int ParameterCount
	{
		 get { } //Length: 3
	}

	public UltEvent() { }

	public override void add_DynamicCalls(Action value) { }

	public void add_PersistentCalls(Action value) { }

	public static void AddDynamicCall(ref UltEvent e, Action method) { }

	protected virtual Delegate get_DynamicCallsBase() { }

	public virtual int get_ParameterCount() { }

	public void Invoke() { }

	public void InvokeSafe() { }

	public static UltEvent op_Addition(UltEvent e, Action method) { }

	public static UltEvent op_Implicit(Action method) { }

	public static UltEvent op_Subtraction(UltEvent e, Action method) { }

	public override void remove_DynamicCalls(Action value) { }

	public void remove_PersistentCalls(Action value) { }

	public static void RemoveDynamicCall(ref UltEvent e, Action method) { }

	protected virtual void set_DynamicCallsBase(Delegate value) { }

}

