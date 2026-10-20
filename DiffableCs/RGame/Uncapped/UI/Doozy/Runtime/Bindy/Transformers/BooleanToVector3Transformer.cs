namespace Uncapped.UI.Doozy.Runtime.Bindy.Transformers;

[CreateAssetMenu(fileName = "BooleanToVector3", menuName = "Doozy/Bindy/Transformer/Uncapped/BooleanToVector3", order = -950)]
public class BooleanToVector3Transformer : BooleanToValueTransformer<Vector3>
{

	public virtual string description
	{
		 get { } //Length: 49
	}

	public BooleanToVector3Transformer() { }

	public virtual string get_description() { }

}

