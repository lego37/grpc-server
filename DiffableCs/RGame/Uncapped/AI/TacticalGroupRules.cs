namespace Uncapped.AI;

[CreateAssetMenu(fileName = "TacticalGroupRules", menuName = "Scriptable Objects/AIFuzzyTuning/TacticalGroupRules", order = 1)]
public class TacticalGroupRules : ScriptableObject
{
	public TacticalGroupRule[] Rules; //Field offset: 0x18

	public TacticalGroupRules() { }

}

