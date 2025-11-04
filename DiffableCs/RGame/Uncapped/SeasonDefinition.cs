namespace Uncapped;

[CreateAssetMenu(fileName = "SeasonDefinition", menuName = "Scriptable Objects/Season Definition", order = 1)]
public class SeasonDefinition : ScriptableObject
{
	[SerializeField]
	private BattlePassDefinition _battlePass; //Field offset: 0x18

	public BattlePassDefinition BattlePass
	{
		 get { } //Length: 5
	}

	public SeasonDefinition() { }

	public BattlePassDefinition get_BattlePass() { }

}

