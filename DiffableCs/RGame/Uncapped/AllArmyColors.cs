namespace Uncapped;

[CreateAssetMenu(fileName = "AllArmyColors", menuName = "Scriptable Objects/All Army Colors")]
public class AllArmyColors : ScriptableObject
{
	internal class EnemyAlliancePerspectiveColors
	{
		public PerspectiveArmyColors[] ArmyColors; //Field offset: 0x10

		public EnemyAlliancePerspectiveColors() { }

	}

	public PerspectiveArmyColors SelfPerspectiveColors; //Field offset: 0x18
	public PerspectiveArmyColors[] AllyPerspectiveColors; //Field offset: 0x20
	public EnemyAlliancePerspectiveColors[] EnemyPerspectiveColors; //Field offset: 0x28
	public Color TechProgressColorAllPerspective; //Field offset: 0x30

	public AllArmyColors() { }

	public PerspectiveArmyColors GetPerspectiveArmyColors(uint armyId, uint allianceId, uint localArmyId, uint localAllianceId, IReadOnlyList<List`1<UInt32>> allianceArmys) { }

}

