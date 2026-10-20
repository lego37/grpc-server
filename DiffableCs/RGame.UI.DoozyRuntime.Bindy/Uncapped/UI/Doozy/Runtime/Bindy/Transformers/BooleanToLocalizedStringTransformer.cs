namespace Uncapped.UI.Doozy.Runtime.Bindy.Transformers;

[CreateAssetMenu(fileName = "BooleanToLocalizedString", menuName = "Doozy/Bindy/Transformer/Uncapped/BooleanToLocalizedString", order = -950)]
public class BooleanToLocalizedStringTransformer : BooleanToValueTransformer<LocalizedString>
{

	public virtual string description
	{
		 get { } //Length: 49
	}

	public BooleanToLocalizedStringTransformer() { }

	public virtual string get_description() { }

}

