namespace Uncapped;

public abstract class ManagedLifecyclePoolManager : PoolManager<T, TPool>
{
	[CompilerGenerated]
	private sealed class <ProcessPrewarmBatches>d__5 : IEnumerator<Single>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x0
		private float <>2__current; //Field offset: 0x0
		public ManagedLifecyclePoolManager<T, TKey, TPool> <>4__this; //Field offset: 0x0

		private override float System.Collections.Generic.IEnumerator<System.Single>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 6
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 76
		}

		[DebuggerHidden]
		public <ProcessPrewarmBatches>d__5(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override float System.Collections.Generic.IEnumerator<System.Single>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	internal class PrewarmInfo : IEquatable<PrewarmInfo<T, TKey, TPool>>
	{
		[CompilerGenerated]
		private TKey <Key>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private int <Count>k__BackingField; //Field offset: 0x0

		public int Count
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			 set { } //Length: 4
		}

		[CompilerGenerated]
		[Nullable(1)]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 168
		}

		public TKey Key
		{
			[CompilerGenerated]
			 get { } //Length: 112
			[CompilerGenerated]
			 set { } //Length: 876
		}

		[CompilerGenerated]
		protected PrewarmInfo(PrewarmInfo<T, TKey, TPool> original) { }

		public PrewarmInfo() { }

		[CompilerGenerated]
		public override PrewarmInfo<T, TKey, TPool> <Clone>$() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		public override bool Equals(PrewarmInfo<T, TKey, TPool> other) { }

		[CompilerGenerated]
		public int get_Count() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected override Type get_EqualityContract() { }

		[CompilerGenerated]
		public TKey get_Key() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		public static bool op_Equality(PrewarmInfo<T, TKey, TPool> left, PrewarmInfo<T, TKey, TPool> right) { }

		[CompilerGenerated]
		public static bool op_Inequality(PrewarmInfo<T, TKey, TPool> left, PrewarmInfo<T, TKey, TPool> right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected override bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Count(int value) { }

		[CompilerGenerated]
		public void set_Key(TKey value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	private CoroutineHandle _updateHandle; //Field offset: 0x0
	private Queue<PrewarmInfo<T, TKey, TPool>> _prewarmQueue; //Field offset: 0x0

	protected ManagedLifecyclePoolManager`3() { }

	public override void AbortPrewarm() { }

	public override void BeginPrewarm(PrewarmInfo<T, TKey, TPool> info) { }

	protected abstract TPool PoolByKey(TKey key) { }

	[IteratorStateMachine(typeof(<ProcessPrewarmBatches>d__5))]
	private IEnumerator<Single> ProcessPrewarmBatches() { }

}

