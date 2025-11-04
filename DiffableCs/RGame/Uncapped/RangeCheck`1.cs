namespace Uncapped;

public abstract class RangeCheck
{
	public T StartInclusive; //Field offset: 0x0
	public T EndInclusive; //Field offset: 0x0

	public abstract T InvalidValue
	{
		 get { } //Length: 0
	}

	protected RangeCheck`1() { }

	public abstract bool Evaluate(T input) { }

	public abstract T get_InvalidValue() { }

	public abstract bool Skip() { }

}

