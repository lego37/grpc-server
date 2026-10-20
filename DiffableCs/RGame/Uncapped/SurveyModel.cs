namespace Uncapped;

public class SurveyModel : IObservableModel
{
	[CompilerGenerated]
	private IntKey<Survey> <SurveyKey>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Uri <SurveyURL>k__BackingField; //Field offset: 0x18
	private AccountService _accountService; //Field offset: 0x20
	private FrontServerIntegration _frontServer; //Field offset: 0x28
	private Action _surveyChanged; //Field offset: 0x30

	public private IntKey<Survey> SurveyKey
	{
		[CompilerGenerated]
		 get { } //Length: 112
		[CompilerGenerated]
		private set { } //Length: 876
	}

	public private Uri SurveyURL
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public SurveyModel(ServiceManager serviceManager) { }

	private void AccountService_OnSurveyStateUpdated() { }

	[CompilerGenerated]
	public IntKey<Survey> get_SurveyKey() { }

	[CompilerGenerated]
	public Uri get_SurveyURL() { }

	[CompilerGenerated]
	private void set_SurveyKey(IntKey<Survey> value) { }

	[CompilerGenerated]
	private void set_SurveyURL(Uri value) { }

	private override void Uncapped.UI.IObservableModel.Observe(IModelObserver observer) { }

	private override void Uncapped.UI.IObservableModel.Unobserve(IModelObserver observer) { }

	private void UpdateSurveyConfig() { }

}

