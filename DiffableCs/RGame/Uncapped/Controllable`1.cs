namespace Uncapped;

public abstract class Controllable : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c<T> <>9; //Field offset: 0x0
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"controller", "priority"}])]
		public static Comparison<ValueTuple`2<IController`1<T>, Int32>> <>9__2_0; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal int <AddController>b__2_0(ValueTuple<IController`1<T>, Int32> a, ValueTuple<IController`1<T>, Int32> b) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		public IController<T> controller; //Field offset: 0x0

		public <>c__DisplayClass3_0() { }

		internal bool <RemoveController>b__0(ValueTuple<IController`1<T>, Int32> x) { }

	}

	private IController<T> _previousController; //Field offset: 0x0
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"controller", "priority"}])]
	private List<ValueTuple`2<IController`1<T>, Int32>> _controllerPriority; //Field offset: 0x0

	protected Controllable`1() { }

	public void AddController(IController<T> controller, int priority) { }

	protected abstract void RefreshContext(T context) { }

	private void RefreshContextInternal() { }

	public void RemoveController(IController<T> controller) { }

}

