namespace Doozy.Runtime.Bindy.Transformers;

[CreateAssetMenu(fileName = "Time", menuName = "Doozy/Bindy/Transformer/Time", order = -950)]
public class TimeTransformer : ValueTransformer
{
	[SerializeField]
	private string TimeFormat; //Field offset: 0x20

	public virtual string description
	{
		 get { } //Length: 49
	}

	protected virtual Type[] fromTypes
	{
		 get { } //Length: 975
	}

	public string timeFormat
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	protected virtual Type[] toTypes
	{
		 get { } //Length: 284
	}

	public TimeTransformer() { }

	public virtual string get_description() { }

	protected virtual Type[] get_fromTypes() { }

	public string get_timeFormat() { }

	protected virtual Type[] get_toTypes() { }

	public void set_timeFormat(string value) { }

	public virtual object Transform(object source, object target) { }

}

