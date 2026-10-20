namespace Uncapped.UI.Doozy.Runtime.Bindy.Transformers;

public abstract class IntToValueTransformer : ValueTransformer
{
	internal struct IntConditionValuePair
	{
		public ComparisonNodeInt[] Conditions; //Field offset: 0x0
		public T Value; //Field offset: 0x0

	}

	[SerializeField]
	protected T _defaultValue; //Field offset: 0x0
	[CompilerGenerated]
	[SerializeField]
	private IntConditionValuePair<T>[] <Values>k__BackingField; //Field offset: 0x0

	public T DefaultValue
	{
		 get { } //Length: 5
	}

	public virtual string description
	{
		 get { } //Length: 246
	}

	protected virtual Type[] fromTypes
	{
		 get { } //Length: 284
	}

	protected virtual Type[] toTypes
	{
		 get { } //Length: 277
	}

	public private IntConditionValuePair<T>[] Values
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	protected IntToValueTransformer`1() { }

	public T get_DefaultValue() { }

	public virtual string get_description() { }

	protected virtual Type[] get_fromTypes() { }

	protected virtual Type[] get_toTypes() { }

	[CompilerGenerated]
	public IntConditionValuePair<T>[] get_Values() { }

	[CompilerGenerated]
	private void set_Values(IntConditionValuePair<T>[] value) { }

	public virtual object Transform(object source, object target) { }

}

