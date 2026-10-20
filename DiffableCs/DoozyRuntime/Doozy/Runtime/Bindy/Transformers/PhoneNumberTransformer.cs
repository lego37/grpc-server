namespace Doozy.Runtime.Bindy.Transformers;

[CreateAssetMenu(fileName = "Phone Number", menuName = "Doozy/Bindy/Transformer/Phone Number", order = -950)]
public class PhoneNumberTransformer : ValueTransformer
{
	public PhoneNumberPattern Pattern; //Field offset: 0x20

	public virtual string description
	{
		 get { } //Length: 49
	}

	protected virtual Type[] fromTypes
	{
		 get { } //Length: 637
	}

	protected virtual Type[] toTypes
	{
		 get { } //Length: 284
	}

	public PhoneNumberTransformer() { }

	public virtual string get_description() { }

	protected virtual Type[] get_fromTypes() { }

	protected virtual Type[] get_toTypes() { }

	public virtual object Transform(object source, object target) { }

}

