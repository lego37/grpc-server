namespace Uncapped.AI;

[CreateAssetMenu(fileName = "UnitAbilityRules", menuName = "Scriptable Objects/AIFuzzyTuning/UnitAbilityRules", order = 1)]
public class UnitAbilityRules : ScriptableObject
{
	public UnitAbilityRule[] Rules; //Field offset: 0x18

	public UnitAbilityRules() { }

}

