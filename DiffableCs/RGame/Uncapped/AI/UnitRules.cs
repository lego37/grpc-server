namespace Uncapped.AI;

[CreateAssetMenu(fileName = "UnitRules", menuName = "Scriptable Objects/AIFuzzyTuning/UnitRules", order = 1)]
public class UnitRules : ScriptableObject
{
	public UnitRule[] Rules; //Field offset: 0x18

	public UnitRules() { }

}

