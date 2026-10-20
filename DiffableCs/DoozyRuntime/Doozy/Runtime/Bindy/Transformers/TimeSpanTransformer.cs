namespace Doozy.Runtime.Bindy.Transformers;

[CreateAssetMenu(fileName = "TimeSpan", menuName = "Doozy/Bindy/Transformer/TimeSpan", order = -950)]
public class TimeSpanTransformer : ValueTransformer
{
	[SerializeField]
	private string TimeSpanFormat; //Field offset: 0x20

	public virtual string description
	{
		 get { } //Length: 49
	}

	protected virtual Type[] fromTypes
	{
		 get { } //Length: 468
	}

	public string timeSpanFormat
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	protected virtual Type[] toTypes
	{
		 get { } //Length: 284
	}

	public TimeSpanTransformer() { }

	public virtual string get_description() { }

	protected virtual Type[] get_fromTypes() { }

	public string get_timeSpanFormat() { }

	protected virtual Type[] get_toTypes() { }

	public void set_timeSpanFormat(string value) { }

	public virtual object Transform(object source, object target) { }

}

