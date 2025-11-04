namespace Uncapped;

[CreateAssetMenu(fileName = "ServiceDataConfigDefinition", menuName = "Scriptable Objects/Service Data Configuration")]
public class ServiceDataConfigDefinition : ScriptableObject
{
	[SerializeField]
	private ServiceGeneralSettingsDefinition _serviceGeneralSettings; //Field offset: 0x18
	[SerializeField]
	private SurveyManagementConfigDefinition _surveyManagement; //Field offset: 0x20
	[SerializeField]
	private ProgressionManagementConfigDefinition _progressionManagement; //Field offset: 0x28
	[SerializeField]
	private FreeUnitRotationManagementConfigDefinition _freeUnitRotationManagement; //Field offset: 0x30
	[SerializeField]
	private MatchmakingRegionManagementConfigDefinition _matchmakingRegionManagement; //Field offset: 0x38
	[SerializeField]
	private AIManagementConfigDefinition _aiManagement; //Field offset: 0x40
	[SerializeField]
	private SocialLinkConfigDefinition _socialLinkConfig; //Field offset: 0x48
	[SerializeField]
	private RestrictedRegionManagementConfigDefinition _restrictedRegionConfig; //Field offset: 0x50

	public AIManagementConfigDefinition AiManagement
	{
		 get { } //Length: 5
	}

	public FreeUnitRotationManagementConfigDefinition FreeUnitRotationManagement
	{
		 get { } //Length: 5
	}

	public MatchmakingRegionManagementConfigDefinition MatchmakingRegionManagement
	{
		 get { } //Length: 5
	}

	public ProgressionManagementConfigDefinition ProgressionManagement
	{
		 get { } //Length: 5
	}

	public ServiceGeneralSettingsDefinition ServiceGeneralSettings
	{
		 get { } //Length: 5
	}

	public SurveyManagementConfigDefinition SurveyManagement
	{
		 get { } //Length: 5
	}

	public ServiceDataConfigDefinition() { }

	public AIManagementConfigDefinition get_AiManagement() { }

	public FreeUnitRotationManagementConfigDefinition get_FreeUnitRotationManagement() { }

	public MatchmakingRegionManagementConfigDefinition get_MatchmakingRegionManagement() { }

	public ProgressionManagementConfigDefinition get_ProgressionManagement() { }

	public ServiceGeneralSettingsDefinition get_ServiceGeneralSettings() { }

	public SurveyManagementConfigDefinition get_SurveyManagement() { }

	public ServiceDataConfig ToProto() { }

}

