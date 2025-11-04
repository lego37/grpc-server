namespace Uncapped.UI.Doozy.Runtime.Bindy.Transformers;

[CreateAssetMenu(fileName = "FloatCondition", menuName = "Doozy/Bindy/Transformer/Uncapped/FloatCondition", order = -950)]
public class FloatConditionTransformer : ValueTransformer
{
	[SerializeField]
	private EqualityOperator _comparisonOperator; //Field offset: 0x20
	[SerializeField]
	private float _compareTo; //Field offset: 0x24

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

	public FloatConditionTransformer() { }

	public virtual string get_description() { }

	protected virtual Type[] get_fromTypes() { }

	protected virtual Type[] get_toTypes() { }

	public virtual object Transform(object source, object target) { }

}

