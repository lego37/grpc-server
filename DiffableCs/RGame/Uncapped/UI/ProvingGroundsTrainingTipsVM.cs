namespace Uncapped.UI;

public class ProvingGroundsTrainingTipsVM : ViewModel<ProvingGroundsRuntime>, IInjectMenuDependencies
{
	private int _provingGroundWins; //Field offset: 0x58
	private SignalRouter _signalRouter; //Field offset: 0x60
	private IUIObjectPool _uiPool; //Field offset: 0x68

	public private int ProvingGroundsWins
	{
		 get { } //Length: 4
		private set { } //Length: 144
	}

	public ProvingGroundsTrainingTipsVM() { }

	public int get_ProvingGroundsWins() { }

	public override void Inject(IMenuDependenciesProvider dependencies) { }

	public void OnContinue() { }

	protected virtual void RefreshViewModel() { }

	private void set_ProvingGroundsWins(int value) { }

}

