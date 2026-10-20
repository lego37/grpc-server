namespace UltEvents;

public sealed class PersistentCall
{
	private static readonly PersistentArgument[] NoArguments; //Field offset: 0x0
	[SerializeField]
	private object _Target; //Field offset: 0x10
	[SerializeField]
	private string _MethodName; //Field offset: 0x18
	[SerializeField]
	internal PersistentArgument[] _PersistentArguments; //Field offset: 0x20
	internal MethodBase _Method; //Field offset: 0x28

	public MethodBase Method
	{
		 get { } //Length: 1387
	}

	public string MethodName
	{
		 get { } //Length: 5
	}

	public PersistentArgument[] PersistentArguments
	{
		 get { } //Length: 5
	}

	public object Target
	{
		 get { } //Length: 5
	}

	private static PersistentCall() { }

	public PersistentCall() { }

	public PersistentCall(MethodInfo method, object target) { }

	public PersistentCall(Delegate method) { }

	public PersistentCall(Action method) { }

	public void CopyFrom(PersistentCall target) { }

	public MethodBase get_Method() { }

	public string get_MethodName() { }

	public PersistentArgument[] get_PersistentArguments() { }

	public object get_Target() { }

	internal void GetMethodDetails(out Type declaringType, out string methodName) { }

	internal static void GetMethodDetails(string serializedMethodName, object target, out Type declaringType, out string methodName) { }

	internal MethodBase GetMethodSafe() { }

	public object Invoke() { }

	public static bool IsSupportedNative(Type type) { }

	public static bool IsSupportedNative(ParameterInfo[] parameters) { }

	private static PersistentArgument[] NewArgumentArray(int length) { }

	public void SetArguments(object argument0) { }

	public void SetArguments(object argument0, object argument1) { }

	public void SetArguments(object argument0, object argument1, object argument2) { }

	public void SetArguments(object argument0, object argument1, object argument2, object argument3) { }

	public void SetMethod(Delegate method) { }

	public void SetMethod(Action method) { }

	public void SetMethod(MethodBase method, object target) { }

	public void ToString(StringBuilder text) { }

	public virtual string ToString() { }

}

