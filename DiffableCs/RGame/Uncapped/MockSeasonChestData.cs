namespace Uncapped;

public class MockSeasonChestData
{
	public IntKey<Entitlement> SeasonChestBundle; //Field offset: 0x10
	public IntKey<Entitlement> SeasonNormalChestItem; //Field offset: 0x14
	public IntKey<Entitlement> SeasonNormalChestGenerator; //Field offset: 0x18
	public IntKey<Entitlement> SeasonLegendaryChestGenerator; //Field offset: 0x1C
	public IntKey<Entitlement> LegendaryChestShard; //Field offset: 0x20
	public uint LegendaryChestShardExchangeAmount; //Field offset: 0x24

	public MockSeasonChestData() { }

}

