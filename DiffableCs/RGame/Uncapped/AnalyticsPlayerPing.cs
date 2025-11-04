namespace Uncapped;

public struct AnalyticsPlayerPing
{
	public List<Int64> EventTimeSeconds; //Field offset: 0x0
	public IntKey<PingType> PingType; //Field offset: 0x8

	public AnalyticsPlayerPing(IntKey<PingType> pingType, long eventTimeSeconds) { }

	public void AddEntry(long eventTimeSeconds) { }

	public AnalyticsPlayerPing ToProto() { }

}

