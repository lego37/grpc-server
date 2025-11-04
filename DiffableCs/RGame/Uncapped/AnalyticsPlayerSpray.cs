namespace Uncapped;

public struct AnalyticsPlayerSpray
{
	public List<Int64> EventTimeSeconds; //Field offset: 0x0
	public IntKey<CosmeticItem> CosmeticKey; //Field offset: 0x8

	public AnalyticsPlayerSpray(IntKey<CosmeticItem> cosmeticKey, long eventTimeSeconds) { }

	public void AddEntry(long eventTimeSeconds) { }

	public AnalyticsPlayerSpray ToProto() { }

}

