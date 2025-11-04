namespace Uncapped.UI.Doozy.Runtime.Bindy.Transformers;

[CreateAssetMenu(fileName = "IntKeyToEntityConfigPredicate", menuName = "Doozy/Bindy/Transformer/Uncapped/IntKeyToEntityConfigPredicate", order = -950)]
public class IntKeyToEntityConfigPredicateTransformer : ValueTransformer
{
	[SerializeField]
	private IntKey<EntityConfigPredicateElement> _predicate; //Field offset: 0x20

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

	public IntKeyToEntityConfigPredicateTransformer() { }

	public virtual string get_description() { }

	protected virtual Type[] get_fromTypes() { }

	protected virtual Type[] get_toTypes() { }

	public virtual object Transform(object source, object target) { }

}

