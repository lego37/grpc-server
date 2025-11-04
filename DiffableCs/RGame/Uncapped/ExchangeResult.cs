namespace Uncapped;

public class ExchangeResult
{
	public Amount[] Inputs; //Field offset: 0x10
	public InventoryDef OutputSource; //Field offset: 0x18
	public Amount[] OutputItems; //Field offset: 0x20

	public ExchangeResult() { }

	public void Complete(InventoryItem[] taskResults, ExchangeResultsContainer exchangeResultsContainer) { }

	private Nullable<InventoryItem> GetItem(InventoryDefId defId, InventoryItem[] taskResults) { }

	private void UpdateContextItemResult(ExchangeGeneratorContext context, InventoryItem item) { }

}

