namespace Uncapped.UI.Doozy.Runtime.Bindy.Transformers;

[CreateAssetMenu(fileName = "TimeSpan to Duration DHMS", menuName = "Doozy/Bindy/Transformer/TimeSpan to Duration DHMS", order = -950)]
public class TimeSpanToDurationDHMSTransformer : ValueTransformer
{
	[SerializeField]
	private LocalizedString _dayString; //Field offset: 0x20

	public virtual string description
	{
		 get { } //Length: 49
	}

	protected virtual Type[] fromTypes
	{
		 get { } //Length: 284
	}

	protected virtual Type[] toTypes
	{
		 get { } //Length: 284
	}

	public TimeSpanToDurationDHMSTransformer() { }

	public virtual string get_description() { }

	protected virtual Type[] get_fromTypes() { }

	protected virtual Type[] get_toTypes() { }

	public virtual object Transform(object source, object target) { }

}

