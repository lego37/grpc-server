namespace Uncapped;

public class ServiceEventInformation
{
	public DateTime NextDailyLoginReward; //Field offset: 0x10
	public DateTime NextDailyQuests; //Field offset: 0x18
	public DateTime NextSeasonalQuests; //Field offset: 0x20
	public SurveyConfig SurveyConfig; //Field offset: 0x28

	public ServiceEventInformation() { }

	public void FromProto(ServiceEventInformation information, PlayerHandleWithName playerHandle) { }

	public void Reset(StatSourceCollection globalCollection) { }

}

