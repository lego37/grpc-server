namespace Uncapped;

[CreateAssetMenu(fileName = "QuestDefinition", menuName = "Scriptable Objects/Quest Definition", order = 1)]
public class QuestDefinition : ScriptableObject
{
	private GameMode[] _validGameModes; //Field offset: 0x18
	[SerializeField]
	private GameMode _queueType; //Field offset: 0x20
	[SerializeField]
	private List<Reward> _rewards; //Field offset: 0x28
	[SerializeField]
	private ProgressionCriteria _criteria; //Field offset: 0x30

	public ProgressionCriteria Criteria
	{
		 get { } //Length: 5
	}

	public GameMode QueueType
	{
		 get { } //Length: 4
	}

	public List<Reward> Rewards
	{
		 get { } //Length: 5
	}

	public QuestDefinition() { }

	public ProgressionCriteria get_Criteria() { }

	public GameMode get_QueueType() { }

	public List<Reward> get_Rewards() { }

}

