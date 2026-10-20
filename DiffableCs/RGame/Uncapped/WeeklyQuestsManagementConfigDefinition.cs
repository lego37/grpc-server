namespace Uncapped;

[CreateAssetMenu(fileName = "WeeklyQuestsManagementConfigDefinition", menuName = "Scriptable Objects/Weekly Quests Management Configuration")]
public class WeeklyQuestsManagementConfigDefinition : ScriptableObject
{
	[SerializeField]
	private WeeklyQuestsDefinition[] _weeklyQuests; //Field offset: 0x18

	public WeeklyQuestsDefinition[] WeeklyQuests
	{
		 get { } //Length: 5
	}

	public WeeklyQuestsManagementConfigDefinition() { }

	public WeeklyQuestsDefinition[] get_WeeklyQuests() { }

	public uint GetNextAvailableId(WeeklyQuestsDefinition newWeekly) { }

	public WeeklyQuestsManagementConfig ToProto(ServiceDataConfig serviceConfig) { }

}

