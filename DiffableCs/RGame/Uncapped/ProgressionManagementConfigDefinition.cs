namespace Uncapped;

[CreateAssetMenu(fileName = "ProgressionManagementConfigDefinition", menuName = "Scriptable Objects/Progression Management Configuration")]
public class ProgressionManagementConfigDefinition : ScriptableObject
{
	[SerializeField]
	private ProvingGroundsManagementConfig _provingGrounds; //Field offset: 0x18
	[SerializeField]
	private IntKey<DailyLoginRewardTrackItem> _dailyLoginRewardsTrack; //Field offset: 0x20
	[SerializeField]
	private OnboardingGraduationConditionsConfig _onboardingGraduationConditionsConfig; //Field offset: 0x28
	[SerializeField]
	private MatchmakingQueueRewardConditions[] _matchmakingQueueRewardConditions; //Field offset: 0x30
	[SerializeField]
	private SoftCurrencyGrantBundleSize[] _softCurrencyBundleSizes; //Field offset: 0x38
	[SerializeField]
	private SeasonManagementConfigDefinition _seasonConfigDefinition; //Field offset: 0x40
	[SerializeField]
	private DailyQuestsManagementConfigDefinition _dailyQuestsManagementDefinition; //Field offset: 0x48

	public IntKey<DailyLoginRewardTrackItem> DailyLoginRewardsTrack
	{
		 get { } //Length: 4
	}

	public DailyQuestsManagementConfigDefinition DailyQuestsManagementDefinition
	{
		 get { } //Length: 5
	}

	public MatchmakingQueueRewardConditions[] MatchmakingQueueRewardConditions
	{
		 get { } //Length: 138
	}

	public OnboardingGraduationConditionsConfig OnboardingGraduationConditionsConfig
	{
		 get { } //Length: 5
	}

	public ProvingGroundsManagementConfig ProvingGrounds
	{
		 get { } //Length: 5
	}

	public SeasonManagementConfigDefinition SeasonConfigDefinition
	{
		 get { } //Length: 5
	}

	public SoftCurrencyGrantBundleSize[] SoftCurrencyBundleSizes
	{
		 get { } //Length: 5
	}

	public ProgressionManagementConfigDefinition() { }

	public IntKey<DailyLoginRewardTrackItem> get_DailyLoginRewardsTrack() { }

	public DailyQuestsManagementConfigDefinition get_DailyQuestsManagementDefinition() { }

	public MatchmakingQueueRewardConditions[] get_MatchmakingQueueRewardConditions() { }

	public OnboardingGraduationConditionsConfig get_OnboardingGraduationConditionsConfig() { }

	public ProvingGroundsManagementConfig get_ProvingGrounds() { }

	public SeasonManagementConfigDefinition get_SeasonConfigDefinition() { }

	public SoftCurrencyGrantBundleSize[] get_SoftCurrencyBundleSizes() { }

	public ProgressionManagementConfig ToProto(ServiceDataConfig serviceConfig) { }

}

