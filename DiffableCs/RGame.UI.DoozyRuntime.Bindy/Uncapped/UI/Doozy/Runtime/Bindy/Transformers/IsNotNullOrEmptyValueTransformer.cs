namespace Uncapped.UI.Doozy.Runtime.Bindy.Transformers;

[CreateAssetMenu(fileName = "IsNotNullOrEmptyValue", menuName = "Doozy/Bindy/Transformer/Uncapped/IsNotNullOrEmptyValue", order = -950)]
public class IsNotNullOrEmptyValueTransformer : ValueTransformer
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

	public IsNotNullOrEmptyValueTransformer() { }

	public virtual bool CanFormat(Type fromType, Type toType) { }

	public virtual string get_description() { }

	protected virtual Type[] get_fromTypes() { }

	protected virtual Type[] get_toTypes() { }

	public virtual object Transform(object source, object target) { }

}

