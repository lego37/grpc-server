namespace Uncapped.UI.Doozy.Runtime.Bindy.Transformers;

[CreateAssetMenu(fileName = "BooleanToSprite", menuName = "Doozy/Bindy/Transformer/Uncapped/BooleanToSprite", order = -950)]
public class BooleanToSpriteTransformer : BooleanToValueTransformer<Sprite>
{

	public virtual string description
	{
		 get { } //Length: 49
	}

	public BooleanToSpriteTransformer() { }

	public virtual string get_description() { }

}

