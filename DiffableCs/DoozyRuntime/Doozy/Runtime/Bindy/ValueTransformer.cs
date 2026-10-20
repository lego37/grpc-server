namespace Doozy.Runtime.Bindy;

public abstract class ValueTransformer : ScriptableObject
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass17_0
	{
		public Type fromType; //Field offset: 0x10

		public <>c__DisplayClass17_0() { }

		internal bool <CanFormatFrom>b__0(Type type) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass18_0
	{
		public Type toType; //Field offset: 0x10

		public <>c__DisplayClass18_0() { }

		internal bool <CanFormatTo>b__0(Type type) { }

	}

	[SerializeField]
	private bool Enabled; //Field offset: 0x18

	public abstract string description
	{
		 get { } //Length: 0
	}

	public bool enabled
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	protected abstract Type[] fromTypes
	{
		 get { } //Length: 0
	}

	public IEnumerable<Type> FromTypes
	{
		 get { } //Length: 20
	}

	protected abstract Type[] toTypes
	{
		 get { } //Length: 0
	}

	public IEnumerable<Type> ToTypes
	{
		 get { } //Length: 20
	}

	protected ValueTransformer() { }

	public override bool CanFormat(Type fromType, Type toType) { }

	public bool CanFormat() { }

	public override bool CanFormatFrom(Type fromType) { }

	public bool CanFormatFrom() { }

	public override bool CanFormatTo(Type toType) { }

	public bool CanFormatTo() { }

	public abstract string get_description() { }

	public bool get_enabled() { }

	protected abstract Type[] get_fromTypes() { }

	public IEnumerable<Type> get_FromTypes() { }

	protected abstract Type[] get_toTypes() { }

	public IEnumerable<Type> get_ToTypes() { }

	public void set_enabled(bool value) { }

	public abstract object Transform(object source, object target) { }

	public override object TransformForBindingCompatability(object source, object target) { }

}

