namespace Uncapped;

public class RangeCheckFloat : RangeCheck<Single>
{

	public virtual float InvalidValue
	{
		 get { } //Length: 9
	}

	public RangeCheckFloat() { }

	public virtual bool Evaluate(float input) { }

	public virtual float get_InvalidValue() { }

	public virtual bool Skip() { }

}

