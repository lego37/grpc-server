namespace Uncapped;

public class ABetterChoiceExperiments : IObservableModel
{
	public const string ExperimentParamShow1vAI = "show_1vai"; //Field offset: 0x0
	public const bool ExperimentDefaultValueShow1vAI = True; //Field offset: 0x0
	public const string ExperimentParamQuestsABGroup = "quests_ab_group"; //Field offset: 0x0
	public const long ExperimentDefaultValueQuestsABGroup = 0; //Field offset: 0x0
	public const string ExperimentParamIntelBarInitialVisibility = "show_intel_bar_at_start"; //Field offset: 0x0
	public const bool ExperimentDefaultValueIntelBarInitialVisibility = True; //Field offset: 0x0
	private List<ABetterChoiceExperiment> _experiments; //Field offset: 0x10
	[CompilerGenerated]
	private readonly ObservableValue<Boolean> <ShowPracticeVsAIInMainScreen>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly ObservableValue<Boolean> <IntelBarInitialVisibility>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly ObservableValue<Int64> <ABQuestsGroup>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private PracticeVsAIInitiation <PracticeVsAIInitiation>k__BackingField; //Field offset: 0x30

	public ObservableValue<Int64> ABQuestsGroup
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ObservableValue<Boolean> IntelBarInitialVisibility
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PracticeVsAIInitiation PracticeVsAIInitiation
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public ObservableValue<Boolean> ShowPracticeVsAIInMainScreen
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ABetterChoiceExperiments() { }

	public void FromProto(LoginResponse loginResponse) { }

	[CompilerGenerated]
	public ObservableValue<Int64> get_ABQuestsGroup() { }

	[CompilerGenerated]
	public ObservableValue<Boolean> get_IntelBarInitialVisibility() { }

	[CompilerGenerated]
	public PracticeVsAIInitiation get_PracticeVsAIInitiation() { }

	[CompilerGenerated]
	public ObservableValue<Boolean> get_ShowPracticeVsAIInMainScreen() { }

	[CompilerGenerated]
	public void set_PracticeVsAIInitiation(PracticeVsAIInitiation value) { }

	private static bool TryParseGolangBool(string str, out bool value) { }

	private override void Uncapped.UI.IObservableModel.Observe(IModelObserver observer) { }

	private override void Uncapped.UI.IObservableModel.Unobserve(IModelObserver observer) { }

}

