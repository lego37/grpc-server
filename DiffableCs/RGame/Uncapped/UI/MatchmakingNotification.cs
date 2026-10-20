namespace Uncapped.UI;

public class MatchmakingNotification : IUINotification<MatchmakingStatusPanelVM>, IUINotification
{
	private SignalRouter _signalRouter; //Field offset: 0x10
	private UINotificationTimer _queueTimer; //Field offset: 0x18
	private UINotificationTimer _inviteTimer; //Field offset: 0x20
	private MatchmakingStatusPanelVM _viewModel; //Field offset: 0x28
	private IUIObjectPool _uiPool; //Field offset: 0x30
	private MatchmakingStatus _currentStatus; //Field offset: 0x38

	private override MatchmakingStatusPanelVM Uncapped.UI.IUINotification<Uncapped.UI.MatchmakingStatusPanelVM>.ObjectInstance
	{
		private get { } //Length: 5
	}

	private override IUIObjectPool Uncapped.UI.IUINotification<Uncapped.UI.MatchmakingStatusPanelVM>.UIPool
	{
		private get { } //Length: 5
	}

	public MatchmakingNotification(SignalRouter signalRouter, IUIObjectPool pool) { }

	public override void Dismiss() { }

	protected virtual void Finalize() { }

	private MatchmakingStatusPanelVM InitViewModelIfNecessary() { }

	private void OnMatchmakingSignal(MatchmakingStatusSignal data) { }

	private void OnMatchmakingTimerUpdate(float currentTime, bool finished) { }

	private void OnPartyInviteExpiryUpdate(float _, bool _1) { }

	private override MatchmakingStatusPanelVM Uncapped.UI.IUINotification<Uncapped.UI.MatchmakingStatusPanelVM>.get_ObjectInstance() { }

	private override IUIObjectPool Uncapped.UI.IUINotification<Uncapped.UI.MatchmakingStatusPanelVM>.get_UIPool() { }

}

