namespace Doozy.Runtime.Bindy.Transformers;

[CreateAssetMenu(fileName = "Object", menuName = "Doozy/Bindy/Transformer/Object", order = -950)]
public class ObjectTransformer : ValueTransformer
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

	public ObjectTransformer() { }

	public virtual string get_description() { }

	protected virtual Type[] get_fromTypes() { }

	protected virtual Type[] get_toTypes() { }

	public virtual object Transform(object source, object target) { }

}

