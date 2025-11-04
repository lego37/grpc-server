namespace Uncapped.FuzzyLogicAI.Debug;

public class RuleNameCollection : ScriptableObject
{
	[SerializeField]
	private List<String> _ruleName; //Field offset: 0x0
	private HashSet<String> _cache; //Field offset: 0x0

	public RuleNameCollection`1() { }

	public bool Contains(string has) { }

	protected IEnumerable<String> GetNames() { }

	private void OnValueChange() { }

}

