namespace Uncapped;

[CreateAssetMenu(fileName = "ProgressionDefinition", menuName = "Scriptable Objects/Progression Definition", order = 1)]
public class ProgressionDefinition : ScriptableObject
{
	[SerializeField]
	private ProgressionRewardItemDefinition[] _items; //Field offset: 0x18

	public ProgressionRewardItemDefinition[] Items
	{
		 get { } //Length: 5
	}

	public ProgressionDefinition() { }

	public ProgressionRewardItemDefinition[] get_Items() { }

	public uint GetNextAvailableId(ProgressionRewardItemDefinition newItem) { }

}

