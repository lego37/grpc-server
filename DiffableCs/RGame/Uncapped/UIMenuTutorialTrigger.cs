namespace Uncapped;

public class UIMenuTutorialTrigger
{
	[SerializeReference]
	private Condition[] _triggerConditions; //Field offset: 0x10
	[SerializeField]
	private string _triggerEventName; //Field offset: 0x18
	[SerializeField]
	private bool _onlyCheckTriggerOnInitialization; //Field offset: 0x20
	private MenuObjectiveOwner _owner; //Field offset: 0x28
	private IGameDependenciesProvider _gameDependencies; //Field offset: 0x30
	private IMenuDependenciesProvider _menuDependencies; //Field offset: 0x38

	public string TriggerEventName
	{
		 get { } //Length: 5
	}

	public UIMenuTutorialTrigger() { }

	public string get_TriggerEventName() { }

	public void Init(MenuObjectiveOwner owner, IGameDependenciesProvider dep, IMenuDependenciesProvider menuDeps) { }

	public bool TriggerTutorial(bool isInitialization) { }

}

