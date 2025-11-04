namespace Uncapped;

public class AnalyticsUIActions
{
	public const int LargestExpectedUniqueEventType = 8; //Field offset: 0x0
	public const int LargestExpectedInstancesOfEachEventType = 32; //Field offset: 0x0
	private List<AnalyticsPlayerPing> _pings; //Field offset: 0x10
	private List<AnalyticsPlayerSpray> _sprays; //Field offset: 0x18
	private List<AnalyticsPlayerEmote> _emotes; //Field offset: 0x20
	private List<AnalyticsPlayerIntelligenceBarAction> _intelBarActions; //Field offset: 0x28

	public AnalyticsUIActions() { }

	public void AddPlayerEmote(IntKey<CosmeticItem> cosmeticKey, long eventTimeSeconds) { }

	public void AddPlayerIntelligenceBarAction(IntelligenceBarAction type, long eventTimeSeconds) { }

	public void AddPlayerPing(IntKey<PingType> pingType, long eventTimeSeconds) { }

	public void AddPlayerSpray(IntKey<CosmeticItem> cosmeticKey, long eventTimeSeconds) { }

	public void Reset() { }

	public AnalyticsUIActions ToProto() { }

}

