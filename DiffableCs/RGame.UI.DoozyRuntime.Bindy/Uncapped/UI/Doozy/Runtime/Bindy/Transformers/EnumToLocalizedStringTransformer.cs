namespace Uncapped.UI.Doozy.Runtime.Bindy.Transformers;

[CreateAssetMenu(fileName = "EnumToLocalizedString", menuName = "Doozy/Bindy/Transformer/Uncapped/EnumToLocalizedString", order = -950)]
public class EnumToLocalizedStringTransformer : EnumToValueTransformer<LocalizedString>
{

	public virtual string description
	{
		 get { } //Length: 49
	}

	public EnumToLocalizedStringTransformer() { }

	public virtual string get_description() { }

}

