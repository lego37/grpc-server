namespace Uncapped.UI;

public class UISelfPlayerProfile : UIObject, IInjectMenuDependencies
{
	[SerializeField]
	private PlayerProfileVM _playerProfileVM; //Field offset: 0x38
	private MockDataProvider _mockDataProvider; //Field offset: 0x40
	private IDeckSelector _deckSelector; //Field offset: 0x48
	private ServiceManager _serviceManager; //Field offset: 0x50

	public UISelfPlayerProfile() { }

	public virtual void Initialize() { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider dependencies) { }

}

