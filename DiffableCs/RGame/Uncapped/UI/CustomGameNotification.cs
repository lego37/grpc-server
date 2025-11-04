namespace Uncapped.UI;

public class CustomGameNotification : IUINotification<CustomGameStatusPanelVM>, IUINotification
{
	[SerializeField]
	private LocalizedString _lobbyClosedTitle; //Field offset: 0x10
	[SerializeField]
	private LocalizedString _lobbyClosedButtonText; //Field offset: 0x18
	[SerializeField]
	private LocalizedString _lobbyCreationFailedBodyText; //Field offset: 0x20
	[SerializeField]
	private EnumToLocalizedStringTransformer _lobbyClosedBody; //Field offset: 0x28
	private CustomGameLobbyManager _customGameLobbyManager; //Field offset: 0x30
	private IUIObjectPool _uiPool; //Field offset: 0x38
	private SignalRouter _signalRouter; //Field offset: 0x40
	private CustomGameStatusPanelVM _viewModel; //Field offset: 0x48
	private bool _inLobbyScreen; //Field offset: 0x50

	private override CustomGameStatusPanelVM Uncapped.UI.IUINotification<Uncapped.UI.CustomGameStatusPanelVM>.ObjectInstance
	{
		private get { } //Length: 5
	}

	private override IUIObjectPool Uncapped.UI.IUINotification<Uncapped.UI.CustomGameStatusPanelVM>.UIPool
	{
		private get { } //Length: 5
	}

	public CustomGameNotification() { }

	public override void Dismiss() { }

	protected virtual void Finalize() { }

	public void Init(IMenuDependenciesProvider dependencies) { }

	private void OnInLobbyScreenChanged(bool inLobbyScreen) { }

	private void OnLobbyChanged() { }

	private void OnLobbyClosed(LobbyCloseType reason) { }

	private void OnLobbyCreationFailed() { }

	private override CustomGameStatusPanelVM Uncapped.UI.IUINotification<Uncapped.UI.CustomGameStatusPanelVM>.get_ObjectInstance() { }

	private override IUIObjectPool Uncapped.UI.IUINotification<Uncapped.UI.CustomGameStatusPanelVM>.get_UIPool() { }

	private void UpdateStatusVisibility() { }

}

