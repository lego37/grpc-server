namespace Uncapped;

public class ExchangeRule
{
	[SerializeField]
	private ExchangeItemDescriptor[] _items; //Field offset: 0x10

	public ExchangeItemDescriptor[] Items
	{
		 get { } //Length: 5
	}

	public ExchangeRule() { }

	public ExchangeItemDescriptor[] get_Items() { }

	public string ToJson() { }

}

