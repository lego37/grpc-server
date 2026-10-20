namespace Uncapped;

public class ExchangeRules
{
	[SerializeField]
	private ExchangeRule[] _rules; //Field offset: 0x10

	public ExchangeRule[] Rules
	{
		 get { } //Length: 5
	}

	public ExchangeRules() { }

	public ExchangeRule[] get_Rules() { }

}

