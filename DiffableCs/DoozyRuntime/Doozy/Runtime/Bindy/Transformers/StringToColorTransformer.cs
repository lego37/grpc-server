namespace Doozy.Runtime.Bindy.Transformers;

[CreateAssetMenu(fileName = "String to Color", menuName = "Doozy/Bindy/Transformer/String to Color", order = -950)]
public class StringToColorTransformer : ValueTransformer
{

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

	public StringToColorTransformer() { }

	public virtual string get_description() { }

	protected virtual Type[] get_fromTypes() { }

	protected virtual Type[] get_toTypes() { }

	public virtual object Transform(object source, object target) { }

}

