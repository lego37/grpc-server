namespace Uncapped;

public class SurveyVM : ViewModel<SurveyModel>, IInjectMenuDependencies
{
	private ServiceManager _serviceManager; //Field offset: 0x58
	private SignalRouter _signalRouter; //Field offset: 0x60
	private TailoredUXManager _tailoredUXManager; //Field offset: 0x68
	[SerializeField]
	[Tooltip("Responses to trigger when a new survey is shown for the first time")]
	[UIEventConfig]
	private UIEventConfigList _onNewSurvey; //Field offset: 0x70
	private IntKey<Survey> _surveyKey; //Field offset: 0x78
	private string _surveyURL; //Field offset: 0x80
	private bool _isUnopened; //Field offset: 0x88

	public private bool IsUnopened
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public LocalizedString SurveyDescription
	{
		 get { } //Length: 118
	}

	public LocalizedString SurveyHeader
	{
		 get { } //Length: 118
	}

	public private IntKey<Survey> SurveyKey
	{
		 get { } //Length: 4
		private set { } //Length: 638
	}

	public private string SurveyURL
	{
		 get { } //Length: 8
		private set { } //Length: 148
	}

	public SurveyVM() { }

	public bool get_IsUnopened() { }

	public LocalizedString get_SurveyDescription() { }

	public LocalizedString get_SurveyHeader() { }

	public IntKey<Survey> get_SurveyKey() { }

	public string get_SurveyURL() { }

	private void HandleOnNewSurvey() { }

	public virtual void Initialize() { }

	private bool IsNewSurvey() { }

	private bool IsUnopenedSurvey() { }

	public void OpenURL() { }

	protected virtual void RefreshViewModel() { }

	private void set_IsUnopened(bool value) { }

	private void set_SurveyKey(IntKey<Survey> value) { }

	private void set_SurveyURL(string value) { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider deps) { }

}

