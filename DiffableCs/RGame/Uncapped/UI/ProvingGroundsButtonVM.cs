namespace Uncapped.UI;

public class ProvingGroundsButtonVM : ViewModel<ProvingGroundsRuntime>, IInjectMenuDependencies
{
	[SerializeField]
	private ProgressBarVM _progressBar; //Field offset: 0x58
	private ServiceManager _serviceManager; //Field offset: 0x60
	private IMenuFlowController _menuFlowController; //Field offset: 0x68
	private ulong _currentLevel; //Field offset: 0x70
	private ulong _maxLevel; //Field offset: 0x78
	private bool _isComplete; //Field offset: 0x80

	public ulong CurrentLevel
	{
		 get { } //Length: 5
		 set { } //Length: 133
	}

	public private bool IsComplete
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public ulong MaxLevel
	{
		 get { } //Length: 5
		 set { } //Length: 133
	}

	public ProvingGroundsButtonVM() { }

	public ulong get_CurrentLevel() { }

	public bool get_IsComplete() { }

	public ulong get_MaxLevel() { }

	public virtual void Initialize() { }

	public override void Inject(IMenuDependenciesProvider dependencies) { }

	public void OnProvingGroundsButtonClicked() { }

	private void OnReconcileProgression(ReconcileProgressionResponse _) { }

	protected virtual void RefreshViewModel() { }

	public virtual void Release() { }

	public void set_CurrentLevel(ulong value) { }

	private void set_IsComplete(bool value) { }

	public void set_MaxLevel(ulong value) { }

}

