namespace Uncapped.UI.Doozy.Runtime.Bindy.Transformers;

[CreateAssetMenu(fileName = "BooleanToMaterial", menuName = "Doozy/Bindy/Transformer/Uncapped/BooleanToMaterial", order = -950)]
public class BooleanToMaterialTransformer : BooleanToValueTransformer<Material>
{

	public virtual string description
	{
		 get { } //Length: 49
	}

	public BooleanToMaterialTransformer() { }

	public virtual string get_description() { }

}

