namespace Uncapped;

[CreateAssetMenu(fileName = "SeasonManagementConfigDefinition", menuName = "Scriptable Objects/Season Management Configuration")]
public class SeasonManagementConfigDefinition : ScriptableObject
{
	[SerializeField]
	private IntKey<SeasonSource> _currentSeason; //Field offset: 0x18
	[SerializeField]
	private WeeklyQuestsManagementConfigDefinition _weeklyQuestsManagementDefinition; //Field offset: 0x20

	public IntKey<SeasonSource> CurrentSeason
	{
		 get { } //Length: 4
	}

	public WeeklyQuestsManagementConfigDefinition WeeklyQuestsManagementDefinition
	{
		 get { } //Length: 5
	}

	public SeasonManagementConfigDefinition() { }

	public IntKey<SeasonSource> get_CurrentSeason() { }

	public WeeklyQuestsManagementConfigDefinition get_WeeklyQuestsManagementDefinition() { }

	public SeasonManagementConfig ToProto(ServiceDataConfig serviceConfig) { }

}

