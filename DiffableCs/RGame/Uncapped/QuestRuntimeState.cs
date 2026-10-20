namespace Uncapped;

public class QuestRuntimeState
{
	private QuestConfig _questConfig; //Field offset: 0x10
	private QuestState _questState; //Field offset: 0x18
	private StatSourceCollection _statSource; //Field offset: 0x20
	private ulong _previousProgress; //Field offset: 0x28
	private ulong _currentProgress; //Field offset: 0x30

	public ulong CurrentProgress
	{
		 get { } //Length: 5
	}

	public long InstanceId
	{
		 get { } //Length: 27
	}

	public bool IsComplete
	{
		 get { } //Length: 73
	}

	public bool IsFinalized
	{
		 get { } //Length: 95
	}

	public bool IsValid
	{
		 get { } //Length: 41
	}

	public ulong PreviousProgress
	{
		 get { } //Length: 5
	}

	public float ProgressPercentage
	{
		 get { } //Length: 179
	}

	public uint QuestConfigId
	{
		 get { } //Length: 26
	}

	public GameMode QuestGameMode
	{
		 get { } //Length: 26
	}

	public ulong RequiredAmount
	{
		 get { } //Length: 66
	}

	public CriterionStatType RequirementStat
	{
		 get { } //Length: 65
	}

	public RewardState RewardStatus
	{
		 get { } //Length: 26
	}

	public long RewardTimeStamp
	{
		 get { } //Length: 27
	}

	public QuestType Type
	{
		 get { } //Length: 26
	}

	private QuestRuntimeState() { }

	public static QuestRuntimeState CreateFromProto(QuestConfig config, QuestState state, StatSourceCollection statSource) { }

	public static QuestRuntimeState CreateFromProto(QuestRuntimeState runtimeStateProto) { }

	public void FromProto(QuestRuntimeState runtimeState) { }

	public ulong get_CurrentProgress() { }

	public long get_InstanceId() { }

	public bool get_IsComplete() { }

	public bool get_IsFinalized() { }

	public bool get_IsValid() { }

	public ulong get_PreviousProgress() { }

	public float get_ProgressPercentage() { }

	public uint get_QuestConfigId() { }

	public GameMode get_QuestGameMode() { }

	public ulong get_RequiredAmount() { }

	public CriterionStatType get_RequirementStat() { }

	public RewardState get_RewardStatus() { }

	public long get_RewardTimeStamp() { }

	public QuestType get_Type() { }

	public int GetRewardSoftCurrencyAmount() { }

	public ulong GetRewardXpAmount() { }

	public void UpdateProgress(StatSourceCollection statSource) { }

	public void UpdateStateFromProto(QuestRuntimeState questStateProto) { }

	public void UpdateStateFromProto(QuestState questStateProto, StatSourceCollection statSource) { }

}

