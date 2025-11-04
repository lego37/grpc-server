namespace Uncapped.UI.Doozy.Runtime.Bindy.Transformers;

[CreateAssetMenu(fileName = "EnumToSprite", menuName = "Doozy/Bindy/Transformer/Uncapped/EnumToSprite", order = -950)]
public class EnumToSpriteTransformer : EnumToValueTransformer<Sprite>
{

	public virtual string description
	{
		 get { } //Length: 49
	}

	public EnumToSpriteTransformer() { }

	public virtual string get_description() { }

}

