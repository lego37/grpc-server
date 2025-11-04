namespace Uncapped;

public class ExchangeResultsContainer
{
	public List<ExchangeResult> Results; //Field offset: 0x10
	public ExchangeGeneratorContext ExchangeGeneratorContext; //Field offset: 0x18
	public bool WasSuccessful; //Field offset: 0x20
	public Mutex Mutex; //Field offset: 0x28

	public ExchangeResultsContainer(bool wasSuccessful) { }

}

