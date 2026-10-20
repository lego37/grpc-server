namespace Uncapped.UI.Doozy.Runtime.Bindy.Transformers;

public abstract class BooleanToValueTransformer : ValueTransformer
{
	[SerializeField]
	protected T _trueValue; //Field offset: 0x0
	[SerializeField]
	protected T _falseValue; //Field offset: 0x0

	public virtual string description
	{
		 get { } //Length: 49
	}

	public T FalseValue
	{
		 get { } //Length: 4
	}

	protected virtual Type[] fromTypes
	{
		 get { } //Length: 284
	}

	protected virtual Type[] toTypes
	{
		 get { } //Length: 277
	}

	public T TrueValue
	{
		 get { } //Length: 4
	}

	protected BooleanToValueTransformer`1() { }

	public virtual string get_description() { }

	public T get_FalseValue() { }

	protected virtual Type[] get_fromTypes() { }

	protected virtual Type[] get_toTypes() { }

	public T get_TrueValue() { }

	public virtual object Transform(object source, object target) { }

}

