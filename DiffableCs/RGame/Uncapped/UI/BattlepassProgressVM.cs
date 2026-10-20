namespace Uncapped.UI;

public class BattlepassProgressVM : ViewModel<BattlePassRuntime>, IInjectMenuDependencies
{
	private ServiceManager _serviceManager; //Field offset: 0x58
	private IMenuFlowController _menuFlowController; //Field offset: 0x60
	private int _currentLevel; //Field offset: 0x68
	private float _levelProgressValue; //Field offset: 0x6C
	private bool _isCompleted; //Field offset: 0x70

	public int CurrentLevel
	{
		 get { } //Length: 4
		 set { } //Length: 144
	}

	public bool IsCompleted
	{
		 get { } //Length: 5
		 set { } //Length: 146
	}

	public float LevelProgressValue
	{
		 get { } //Length: 6
		 set { } //Length: 134
	}

	public BattlepassProgressVM() { }

	public int get_CurrentLevel() { }

	public bool get_IsCompleted() { }

	public float get_LevelProgressValue() { }

	public virtual void Initialize() { }

	public override void Inject(IMenuDependenciesProvider dependencies) { }

	public void OnClickBattlepassButton() { }

	protected virtual void RefreshViewModel() { }

	public void set_CurrentLevel(int value) { }

	public void set_IsCompleted(bool value) { }

	public void set_LevelProgressValue(float value) { }

}

