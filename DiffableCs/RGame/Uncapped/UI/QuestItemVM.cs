namespace Uncapped.UI;

public class QuestItemVM : ViewModel<QuestRuntimeState>, IInjectMenuDependencies
{
	[SerializeField]
	private Progressor _progressBar; //Field offset: 0x58
	[SerializeField]
	private GameObject _xpRewardContainer; //Field offset: 0x60
	private TailoredUXManager _tailoredUXManager; //Field offset: 0x68
	private QuestType _questType; //Field offset: 0x70
	private CriterionStatType _questRequirement; //Field offset: 0x74
	private GameMode _questGameMode; //Field offset: 0x78
	private uint _currentAmount; //Field offset: 0x7C
	private uint _requiredAmount; //Field offset: 0x80
	private uint _xpReward; //Field offset: 0x84
	private uint _scReward; //Field offset: 0x88
	private bool _isEmptyQuest; //Field offset: 0x8C
	private bool _isNewQuest; //Field offset: 0x8D
	private bool _isQuestComplete; //Field offset: 0x8E
	private bool _isRewardPending; //Field offset: 0x8F

	public private uint CurrentAmount
	{
		 get { } //Length: 4
		private set { } //Length: 132
	}

	public bool HasScReward
	{
		 get { } //Length: 11
	}

	public bool HasXpReward
	{
		 get { } //Length: 11
	}

	public private bool IsEmptyQuest
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public private bool IsNewQuest
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public private bool IsQuestComplete
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public private bool IsRewardPending
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public private GameMode QuestGameMode
	{
		 get { } //Length: 4
		private set { } //Length: 144
	}

	public private CriterionStatType QuestRequirement
	{
		 get { } //Length: 4
		private set { } //Length: 144
	}

	public private QuestType QuestType
	{
		 get { } //Length: 4
		private set { } //Length: 144
	}

	public private uint RequiredAmount
	{
		 get { } //Length: 7
		private set { } //Length: 135
	}

	public private uint ScReward
	{
		 get { } //Length: 7
		private set { } //Length: 197
	}

	public private uint XpReward
	{
		 get { } //Length: 7
		private set { } //Length: 197
	}

	public QuestItemVM() { }

	public void DebugUpdateQuestProgress() { }

	public uint get_CurrentAmount() { }

	public bool get_HasScReward() { }

	public bool get_HasXpReward() { }

	public bool get_IsEmptyQuest() { }

	public bool get_IsNewQuest() { }

	public bool get_IsQuestComplete() { }

	public bool get_IsRewardPending() { }

	public GameMode get_QuestGameMode() { }

	public CriterionStatType get_QuestRequirement() { }

	public QuestType get_QuestType() { }

	public uint get_RequiredAmount() { }

	public uint get_ScReward() { }

	public uint get_XpReward() { }

	public override void Inject(IMenuDependenciesProvider dependencies) { }

	protected virtual void RefreshViewModel() { }

	private void set_CurrentAmount(uint value) { }

	private void set_IsEmptyQuest(bool value) { }

	private void set_IsNewQuest(bool value) { }

	private void set_IsQuestComplete(bool value) { }

	private void set_IsRewardPending(bool value) { }

	private void set_QuestGameMode(GameMode value) { }

	private void set_QuestRequirement(CriterionStatType value) { }

	private void set_QuestType(QuestType value) { }

	private void set_RequiredAmount(uint value) { }

	private void set_ScReward(uint value) { }

	private void set_XpReward(uint value) { }

}

