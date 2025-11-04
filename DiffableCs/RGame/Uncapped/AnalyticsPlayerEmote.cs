namespace Uncapped;

public struct AnalyticsPlayerEmote
{
	public List<Int64> EventTimeSeconds; //Field offset: 0x0
	public IntKey<CosmeticItem> CosmeticKey; //Field offset: 0x8

	public AnalyticsPlayerEmote(IntKey<CosmeticItem> cosmeticKey, long eventTimeSeconds) { }

	public void AddEntry(long eventTimeSeconds) { }

	public AnalyticsPlayerEmote ToProto() { }

}

