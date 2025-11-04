namespace UltEvents;

public abstract class UltEventBase : IUltEventBase
{
	private static readonly List<Object> LinkedValueCache; //Field offset: 0x0
	private static int _ParameterOffset; //Field offset: 0x8
	private static int _ReturnValueOffset; //Field offset: 0xC
	[SerializeField]
	internal List<PersistentCall> _PersistentCalls; //Field offset: 0x10

	protected abstract Delegate DynamicCallsBase
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public bool HasCalls
	{
		 get { } //Length: 99
	}

	public abstract int ParameterCount
	{
		 get { } //Length: 0
	}

	public List<PersistentCall> PersistentCallsList
	{
		 get { } //Length: 5
	}

	internal static int ReturnedValueCount
	{
		internal get { } //Length: 116
	}

	private static UltEventBase() { }

	protected UltEventBase() { }

	public static PersistentCall AddPersistentCall(ref T e, Delegate method) { }

	public static PersistentCall AddPersistentCall(ref T e, Action method) { }

	public override PersistentCall AddPersistentCall(Delegate method) { }

	protected static void CacheParameter(object parameter) { }

	protected static void CacheParameters(Object[] parameters) { }

	public void Clear() { }

	public override void CopyFrom(UltEventBase target) { }

	public void DynamicInvoke(Object[] parameters) { }

	protected abstract Delegate get_DynamicCallsBase() { }

	public bool get_HasCalls() { }

	public abstract int get_ParameterCount() { }

	public List<PersistentCall> get_PersistentCallsList() { }

	internal static int get_ReturnedValueCount() { }

	internal static object GetParameterValue(int index) { }

	internal static object GetReturnedValue(int index) { }

	protected void InvokePersistentCalls() { }

	[Conditional("UNITY_EDITOR")]
	protected void OnDynamicCallsChanged() { }

	public static void RemovePersistentCall(ref UltEventBase e, Action method) { }

	public static void RemovePersistentCall(ref UltEventBase e, Delegate method) { }

	public override void RemovePersistentCall(Delegate method) { }

	protected abstract void set_DynamicCallsBase(Delegate value) { }

	public virtual string ToString() { }

	public void ToString(StringBuilder text) { }

	internal static void UpdateLinkedValueOffsets() { }

}

