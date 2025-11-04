namespace Uncapped.UI.Doozy.Runtime.Bindy.Transformers;

[CreateAssetMenu(fileName = "EnumFlagsToLocalizedStrings", menuName = "Doozy/Bindy/Transformer/Uncapped/EnumFlagsToLocalizedStrings", order = -950)]
public class EnumFlagsToLocalizedStringsTransformer : EnumFlagsToValueArrayTransformer<LocalizedString>
{

	public virtual string description
	{
		 get { } //Length: 49
	}

	public EnumFlagsToLocalizedStringsTransformer() { }

	public virtual string get_description() { }

}

