namespace Uncapped.UI.Doozy.Runtime.Bindy.Transformers;

[CreateAssetMenu(fileName = "IsNotNullValue", menuName = "Doozy/Bindy/Transformer/Uncapped/IsNotNullValue", order = -950)]
public class IsNotNullValueTransformer : ValueTransformer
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

	public IsNotNullValueTransformer() { }

	public virtual bool CanFormat(Type fromType, Type toType) { }

	public virtual bool CanFormatFrom(Type fromType) { }

	public virtual string get_description() { }

	protected virtual Type[] get_fromTypes() { }

	protected virtual Type[] get_toTypes() { }

	public virtual object Transform(object source, object target) { }

}

