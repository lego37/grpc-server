namespace Uncapped;

public struct AnalyticsPlayerIntelligenceBarAction
{
	public IntelligenceBarAction Type; //Field offset: 0x0
	public List<Int64> EventTimeSeconds; //Field offset: 0x8

	public AnalyticsPlayerIntelligenceBarAction(IntelligenceBarAction type, long eventTimeSeconds) { }

	public void AddEntry(long eventTimeSeconds) { }

	public AnalyticsPlayerIntelligenceBarAction ToProto() { }

}

