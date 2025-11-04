namespace Uncapped;

public class UIPlayerFunds : UIFunds, IInjectMenuDependencies, IInitializeHandler, IReleaseHandler
{
	[Header("Supply")]
	[SerializeField]
	private Color _supplyCapMaxed; //Field offset: 0x78
	[SerializeField]
	private Color _supplyCapDefault; //Field offset: 0x88
	[Header("Not Enough Fund")]
	[SerializeReference]
	private UITween _notEnoughPrimaryFundTween; //Field offset: 0x98
	[SerializeReference]
	private UITween _notEnoughSecdonaryFundTween; //Field offset: 0xA0
	[SerializeReference]
	private UITween _notEnoughSupplyTween; //Field offset: 0xA8
	[SerializeReference]
	private UITween _notEnoughAnyFundTween; //Field offset: 0xB0
	private SignalRouter _signalRouter; //Field offset: 0xB8
	private ServiceManager _serviceManager; //Field offset: 0xC0

	public UIPlayerFunds() { }

	private void OnInsufficientResources(InsufficientResourcesSignal signal) { }

	private override void Uncapped.Lifecycle.IInitializeHandler.Initialize() { }

	private override void Uncapped.Lifecycle.IReleaseHandler.Release() { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider dependencies) { }

	public void UpdateFunds(ArmyResources funds) { }

}

