namespace Uncapped;

public class DailyQuestsDefinition
{
	[DateTimeDisplayConfig(TimeManagement = EditorTimeConfigurationForDateTime::ReadOnly (1))]
	[SerializeField]
	private UncappedDateTime _startTime; //Field offset: 0x10
	[SerializeField]
	private ABTestingGroupDailyQuestGroup _abQuestGroups; //Field offset: 0x18

	public ABTestingGroupDailyQuestGroup ABQuestGroups
	{
		 get { } //Length: 5
	}

	public UncappedDateTime StartTime
	{
		 get { } //Length: 5
	}

	public DailyQuestsDefinition() { }

	public ABTestingGroupDailyQuestGroup get_ABQuestGroups() { }

	public UncappedDateTime get_StartTime() { }

	public DailyQuestsConfig ToProto(ServiceDataConfig serviceConfig) { }

}

