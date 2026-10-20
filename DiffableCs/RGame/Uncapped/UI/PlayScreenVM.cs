namespace Uncapped.UI;

public class PlayScreenVM : ViewModel<MatchmakingStateModel>, IInjectMenuDependencies
{
	[SerializeField]
	private MatchmakingButtonVM _playButton; //Field offset: 0x58
	[SerializeField]
	private MatchmakingButtonVM _1v1Button; //Field offset: 0x60
	[SerializeField]
	private MatchmakingButtonVM _1vAIButton; //Field offset: 0x68
	[SerializeField]
	private MatchmakingButtonVM _2v2Button; //Field offset: 0x70
	[SerializeField]
	private MatchmakingButtonVM _2vAIButton; //Field offset: 0x78
	[SerializeField]
	private ShowUIObject<SurveyVM> _surveyPrompt; //Field offset: 0x80
	private ServiceManager _serviceManager; //Field offset: 0x88
	private SignalRouter _signalRouter; //Field offset: 0x90
	private IDeckSelector _deckSelector; //Field offset: 0x98
	private IUIObjectPool _uiPool; //Field offset: 0xA0
	private bool _mainMenuFlowComplete; //Field offset: 0xA8
	private SurveyVM _surveyVM; //Field offset: 0xB0

	public PlayScreenVM() { }

	private void AccountService_OnSurveyStateUpdated() { }

	private void HideSurveyPrompt() { }

	public virtual void Initialize() { }

	private void OnMainMenuEntryPopupFlowState(MainMenuEntryPopupFlowStateSignal signal) { }

	private void RefreshSurveyPrompt() { }

	protected virtual void RefreshViewModel() { }

	public virtual void Release() { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider deps) { }

}

