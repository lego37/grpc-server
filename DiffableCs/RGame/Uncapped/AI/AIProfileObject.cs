namespace Uncapped.AI;

[CreateAssetMenu(fileName = "AIProfileObject", menuName = "Scriptable Objects/AIFuzzyTuning/AIProfileObject", order = 1)]
public class AIProfileObject : ScriptableObject
{
	[SerializeReference]
	public IRuleOrganizer[] Rules; //Field offset: 0x18

	public AIProfileObject() { }

}

