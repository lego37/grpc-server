namespace Uncapped.FuzzyLogicAI.Debug;

[CreateAssetMenu(fileName = "AIArmyDebug", menuName = "Scriptable Objects/AIFuzzyTuning/AIArmyDebug", order = 1)]
public class AIArmyDebug : ScriptableObject
{
	public bool OnlyShowNonZero; //Field offset: 0x18
	public RuleNameCollectionHQInput HQInputFilter; //Field offset: 0x20
	public RuleNameCollectionHQOutput HQOutputFilter; //Field offset: 0x28
	public HQRuleFilter HQRuleFilter; //Field offset: 0x30
	public RuleNameCollectionTacticalGroupInput TacticalGroupInputFilter; //Field offset: 0x38
	public RuleNameCollectionTacticalGroupOutput TacticalGroupOutputFilter; //Field offset: 0x40
	public TacticalGroupRuleFilter TacticalGroupRuleFilter; //Field offset: 0x48
	public List<FuzzyDebug`3<HQFuzzyInput, HQDecisionOutputs, HQRule>> HQFuzzy; //Field offset: 0x50
	public List<FuzzyDebug`3<TacticalGroupInput, TacticalGroupOutput, TacticalGroupRule>> TacticalGroup; //Field offset: 0x58
	public List<FuzzyDebug`3<UnitGroupInput, UnitMutuallyExclusiveOutput, UnitRule>> UnitGroupsFuzzy; //Field offset: 0x60
	public List<FuzzyDebug`3<UnitGroupInput, UnitGroupAbilityOutput, UnitAbilityRule>> UnitAbilityFuzzy; //Field offset: 0x68

	public AIArmyDebug() { }

	public void Clear() { }

}

