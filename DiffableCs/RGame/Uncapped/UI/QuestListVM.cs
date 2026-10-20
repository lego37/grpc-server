namespace Uncapped.UI;

public class QuestListVM : ViewModel<List`1<QuestRuntimeState>>, IInjectMenuDependencies
{
	[SerializeField]
	private GameObject _questListContainer; //Field offset: 0x58
	[SerializeField]
	private IntKey<UIPrefabType> _questItemPrefab; //Field offset: 0x60
	private List<QuestItemVM> _questItems; //Field offset: 0x68
	private uint _totalXpReward; //Field offset: 0x70
	private uint _totalScReward; //Field offset: 0x74
	private IUIObjectPool _uiPool; //Field offset: 0x78
	private IQuestFilter _questFilter; //Field offset: 0x80
	private bool _isEmptyQuestList; //Field offset: 0x88
	private bool _hasNewQuests; //Field offset: 0x89

	public private bool HasNewQuests
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public private bool IsEmptyQuestList
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public uint TotalScReward
	{
		 get { } //Length: 4
	}

	public uint TotalXpReward
	{
		 get { } //Length: 4
	}

	public QuestListVM() { }

	public virtual void Create() { }

	public void DebugUpdateQuestProgress() { }

	public bool get_HasNewQuests() { }

	public bool get_IsEmptyQuestList() { }

	public uint get_TotalScReward() { }

	public uint get_TotalXpReward() { }

	public override void Inject(IMenuDependenciesProvider dependencies) { }

	protected virtual void RefreshViewModel() { }

	public virtual void Release() { }

	private void set_HasNewQuests(bool value) { }

	private void set_IsEmptyQuestList(bool value) { }

	public void SetQuestFilter(IQuestFilter filter) { }

}

