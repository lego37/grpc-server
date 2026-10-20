namespace Uncapped;

public class RangeCheckInt : RangeCheck<Int32>
{

	public virtual int InvalidValue
	{
		 get { } //Length: 6
	}

	public RangeCheckInt() { }

	public virtual bool Evaluate(int input) { }

	public virtual int get_InvalidValue() { }

	public virtual bool Skip() { }

}

