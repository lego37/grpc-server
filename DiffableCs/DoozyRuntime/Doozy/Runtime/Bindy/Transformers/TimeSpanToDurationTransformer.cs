namespace Doozy.Runtime.Bindy.Transformers;

[CreateAssetMenu(fileName = "TimeSpan to Duration", menuName = "Doozy/Bindy/Transformer/TimeSpan to Duration", order = -950)]
public class TimeSpanToDurationTransformer : ValueTransformer
{
	[FormerlySerializedAs("format")]
	[SerializeField]
	private string DurationFormat; //Field offset: 0x20

	public virtual string description
	{
		 get { } //Length: 49
	}

	public string durationFormat
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	protected virtual Type[] fromTypes
	{
		 get { } //Length: 284
	}

	protected virtual Type[] toTypes
	{
		 get { } //Length: 284
	}

	public TimeSpanToDurationTransformer() { }

	public virtual string get_description() { }

	public string get_durationFormat() { }

	protected virtual Type[] get_fromTypes() { }

	protected virtual Type[] get_toTypes() { }

	public void set_durationFormat(string value) { }

	public virtual object Transform(object source, object target) { }

}

