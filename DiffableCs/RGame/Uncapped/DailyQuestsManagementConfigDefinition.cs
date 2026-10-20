namespace Uncapped;

[CreateAssetMenu(fileName = "DailyQuestsManagementConfigDefinition", menuName = "Scriptable Objects/Daily Quests Management Configuration")]
public class DailyQuestsManagementConfigDefinition : ScriptableObject
{
	[SerializeField]
	private DailyQuestsDefinition[] _dailyQuests; //Field offset: 0x18

	public DailyQuestsDefinition[] DailyQuests
	{
		 get { } //Length: 5
	}

	public DailyQuestsManagementConfigDefinition() { }

	public DailyQuestsDefinition[] get_DailyQuests() { }

	public DailyQuestsManagementConfig ToProto(ServiceDataConfig serviceConfig) { }

}

