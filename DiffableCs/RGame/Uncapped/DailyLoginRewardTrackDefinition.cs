namespace Uncapped;

[CreateAssetMenu(fileName = "DailyLoginRewardTrackDefinition", menuName = "Scriptable Objects/Daily Login Reward Track Definition", order = 1)]
public class DailyLoginRewardTrackDefinition : ScriptableObject
{
	[SerializeField]
	private DailyLoginRewardItemDefinition[] _items; //Field offset: 0x18

	public DailyLoginRewardItemDefinition[] Items
	{
		 get { } //Length: 5
	}

	public DailyLoginRewardTrackDefinition() { }

	public DailyLoginRewardItemDefinition[] get_Items() { }

	public uint GetNextAvailableId(DailyLoginRewardItemDefinition newItem) { }

}

