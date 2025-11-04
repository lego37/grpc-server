namespace Uncapped;

public class QuestState
{
	[CompilerGenerated]
	private long <InstanceId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private uint <QuestConfigId>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private QuestType <QuestType>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private List<QuestItemState> <RewardStates>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private RewardState <QuestRewardStatus>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private long <QuestRewardTimeStamp>k__BackingField; //Field offset: 0x30

	public private long InstanceId
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public private uint QuestConfigId
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private RewardState QuestRewardStatus
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private long QuestRewardTimeStamp
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public private QuestType QuestType
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private List<QuestItemState> RewardStates
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	private QuestState() { }

	public static QuestState CreateFromProto(QuestState questStateProto) { }

	public void FromProto(QuestState questState) { }

	[CompilerGenerated]
	public long get_InstanceId() { }

	[CompilerGenerated]
	public uint get_QuestConfigId() { }

	[CompilerGenerated]
	public RewardState get_QuestRewardStatus() { }

	[CompilerGenerated]
	public long get_QuestRewardTimeStamp() { }

	[CompilerGenerated]
	public QuestType get_QuestType() { }

	[CompilerGenerated]
	public List<QuestItemState> get_RewardStates() { }

	[CompilerGenerated]
	private void set_InstanceId(long value) { }

	[CompilerGenerated]
	private void set_QuestConfigId(uint value) { }

	[CompilerGenerated]
	private void set_QuestRewardStatus(RewardState value) { }

	[CompilerGenerated]
	private void set_QuestRewardTimeStamp(long value) { }

	[CompilerGenerated]
	private void set_QuestType(QuestType value) { }

	[CompilerGenerated]
	private void set_RewardStates(List<QuestItemState> value) { }

}

