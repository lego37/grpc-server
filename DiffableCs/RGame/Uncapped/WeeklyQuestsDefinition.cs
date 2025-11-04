namespace Uncapped;

public class WeeklyQuestsDefinition : IComparable, IComparable<WeeklyQuestsDefinition>, IEquatable<WeeklyQuestsDefinition>
{
	private bool _edit; //Field offset: 0x10
	[SerializeField]
	private uint _id; //Field offset: 0x14
	[DateTimeDisplayConfig(TimeManagement = EditorTimeConfigurationForDateTime::ReadOnly (1))]
	[SerializeField]
	private UncappedDateTime _startTime; //Field offset: 0x18
	[SerializeField]
	private ABTestingGroupWeeklyQuestGroup _abQuestGroups; //Field offset: 0x20

	public ABTestingGroupWeeklyQuestGroup ABQuestGroups
	{
		 get { } //Length: 5
	}

	public uint ID
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public UncappedDateTime StartTime
	{
		 get { } //Length: 5
	}

	public WeeklyQuestsDefinition() { }

	public override int CompareTo(object obj) { }

	public override int CompareTo(WeeklyQuestsDefinition other) { }

	public virtual bool Equals(object obj) { }

	public override bool Equals(WeeklyQuestsDefinition other) { }

	public ABTestingGroupWeeklyQuestGroup get_ABQuestGroups() { }

	public uint get_ID() { }

	public UncappedDateTime get_StartTime() { }

	public virtual int GetHashCode() { }

	public void set_ID(uint value) { }

	public WeeklyQuestsConfig ToProto(ServiceDataConfig serviceConfig) { }

}

