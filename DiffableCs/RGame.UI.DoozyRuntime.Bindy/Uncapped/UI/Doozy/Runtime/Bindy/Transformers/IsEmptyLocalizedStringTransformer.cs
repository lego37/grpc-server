namespace Uncapped.UI.Doozy.Runtime.Bindy.Transformers;

[CreateAssetMenu(fileName = "IsEmptyLocalizedStringTransformer", menuName = "Doozy/Bindy/Transformer/Uncapped/IsEmptyLocalizedString", order = -950)]
public class IsEmptyLocalizedStringTransformer : ValueTransformer
{
	[SerializeField]
	private bool _boolValue; //Field offset: 0x20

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

	public IsEmptyLocalizedStringTransformer() { }

	public virtual bool CanFormat(Type fromType, Type toType) { }

	public virtual string get_description() { }

	protected virtual Type[] get_fromTypes() { }

	protected virtual Type[] get_toTypes() { }

	public virtual object Transform(object source, object target) { }

}

