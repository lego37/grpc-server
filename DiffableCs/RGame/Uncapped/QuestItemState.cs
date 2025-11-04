namespace Uncapped;

public class QuestItemState
{
	[CompilerGenerated]
	private RewardState <RewardState>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Reward <RewardGranted>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private long <TimeStamp>k__BackingField; //Field offset: 0x20

	public private Reward RewardGranted
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private RewardState RewardState
	{
		[CompilerGenerated]
		 get { } //Length: 112
		[CompilerGenerated]
		private set { } //Length: 876
	}

	public private long TimeStamp
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	private QuestItemState() { }

	public static QuestItemState CreateFromProto(QuestItemState itemStateProto) { }

	public void FromProto(QuestItemState itemState) { }

	[CompilerGenerated]
	public Reward get_RewardGranted() { }

	[CompilerGenerated]
	public RewardState get_RewardState() { }

	[CompilerGenerated]
	public long get_TimeStamp() { }

	[CompilerGenerated]
	private void set_RewardGranted(Reward value) { }

	[CompilerGenerated]
	private void set_RewardState(RewardState value) { }

	[CompilerGenerated]
	private void set_TimeStamp(long value) { }

}

