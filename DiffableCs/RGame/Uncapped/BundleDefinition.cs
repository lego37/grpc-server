namespace Uncapped;

public class BundleDefinition
{
	[SerializeField]
	private BundleItemDescriptor[] _items; //Field offset: 0x10

	public BundleItemDescriptor[] Items
	{
		 get { } //Length: 5
	}

	public BundleDefinition() { }

	public BundleItemDescriptor[] get_Items() { }

	public string ToJson() { }

}

