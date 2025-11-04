namespace Uncapped.UI;

public class ProvingGroundsMatchResultController : ViewModel, IInjectMenuDependencies
{
	[SerializeField]
	private ProvingGroundsMatchResultVM _matchResultVM; //Field offset: 0x50
	private IUIObjectPool _uiPool; //Field offset: 0x58
	private SignalRouter _signalRouter; //Field offset: 0x60
	private ProvingGroundsRuntime _provingGrounds; //Field offset: 0x68

	public ProvingGroundsMatchResultController() { }

	public virtual void Initialize() { }

	public override void Inject(IMenuDependenciesProvider dependencies) { }

}

