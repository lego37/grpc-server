namespace Uncapped.UI.Doozy.Runtime.Bindy.Transformers;

public abstract class EnumFlagsToValueArrayTransformer : EnumToValueTransformer<T>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c<T> <>9; //Field offset: 0x0
		public static Func<EnumKeyValuePair<T>, T> <>9__8_1; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal T <TransformHelper>b__8_1(EnumKeyValuePair<T> kvp) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_0
	{
		public int enumFlagsValue; //Field offset: 0x0

		public <>c__DisplayClass8_0() { }

		internal bool <TransformHelper>b__0(EnumKeyValuePair<T> kvp) { }

	}


	public virtual string description
	{
		 get { } //Length: 109
	}

	protected override bool HasValidDefaultValueSet
	{
		 get { } //Length: 49
	}

	protected virtual Type[] toTypes
	{
		 get { } //Length: 278
	}

	protected EnumFlagsToValueArrayTransformer`1() { }

	public virtual string get_description() { }

	protected override bool get_HasValidDefaultValueSet() { }

	protected virtual Type[] get_toTypes() { }

	public virtual object Transform(object source, object target) { }

	public virtual object TransformForBindingCompatability(object source, object target) { }

	private object TransformHelper(object source, bool isForBindingCompatability) { }

}

