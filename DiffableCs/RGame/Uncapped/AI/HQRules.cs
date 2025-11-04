namespace Uncapped.AI;

[CreateAssetMenu(fileName = "HQRules", menuName = "Scriptable Objects/AIFuzzyTuning/HQRules", order = 1)]
public class HQRules : ScriptableObject
{
	public HQRule[] Rules; //Field offset: 0x18

	public HQRules() { }

}

