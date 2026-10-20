namespace Uncapped;

public class QuestConfig
{
	private uint _id; //Field offset: 0x10
	private GameMode _queueType; //Field offset: 0x14
	private List<Reward> _rewards; //Field offset: 0x18
	private ProgressionCriteria _criteria; //Field offset: 0x20

	public Criterion Criteria
	{
		 get { } //Length: 48
	}

	public uint Id
	{
		 get { } //Length: 112
	}

	public GameMode QueueType
	{
		 get { } //Length: 4
	}

	public List<Reward> Rewards
	{
		 get { } //Length: 5
	}

	private QuestConfig() { }

	public static QuestConfig CreateFromProto(QuestConfig questConfig) { }

	public void FromProto(QuestConfig questConfig) { }

	public Criterion get_Criteria() { }

	public uint get_Id() { }

	public GameMode get_QueueType() { }

	public List<Reward> get_Rewards() { }

}

