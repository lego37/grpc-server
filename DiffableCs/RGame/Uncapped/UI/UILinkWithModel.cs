namespace Uncapped.UI;

public class UILinkWithModel : UILink
{
	[SerializeReference]
	public ISerializableModel Model; //Field offset: 0x18

	public UILinkWithModel() { }

}

