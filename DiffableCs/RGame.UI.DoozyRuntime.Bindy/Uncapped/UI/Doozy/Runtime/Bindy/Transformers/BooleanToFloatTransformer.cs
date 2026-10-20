namespace Uncapped.UI.Doozy.Runtime.Bindy.Transformers;

[CreateAssetMenu(fileName = "BooleanToFloat", menuName = "Doozy/Bindy/Transformer/Uncapped/BooleanToFloat", order = -950)]
public class BooleanToFloatTransformer : BooleanToValueTransformer<Single>
{

	public virtual string description
	{
		 get { } //Length: 49
	}

	public BooleanToFloatTransformer() { }

	public virtual string get_description() { }

}

