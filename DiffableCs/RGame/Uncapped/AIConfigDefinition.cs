namespace Uncapped;

[CreateAssetMenu(fileName = "AIConfigDefinition", menuName = "Scriptable Objects/AI Config Definition", order = 1)]
public class AIConfigDefinition : ScriptableObject
{
	[SerializeField]
	private bool _losingAI; //Field offset: 0x18
	public AIRating ProfileRating; //Field offset: 0x20
	[SerializeField]
	private AICheatModifierByRating[] _cheatModifiersByRating; //Field offset: 0x30
	[SerializeField]
	private AICheatModifierByDifficultyLevel[] _cheatModifiersByDifficultyLevel; //Field offset: 0x38
	[SerializeField]
	private AIDeck[] _decks; //Field offset: 0x40

	public AICheatModifierByDifficultyLevel[] CheatModifierByDifficultyLevels
	{
		 get { } //Length: 5
	}

	public AICheatModifierByRating[] CheatModifiersByRating
	{
		 get { } //Length: 5
	}

	public AIDeck[] Decks
	{
		 get { } //Length: 5
	}

	public bool LosingAI
	{
		 get { } //Length: 5
	}

	public AIConfigDefinition() { }

	public AICheatModifierByDifficultyLevel[] get_CheatModifierByDifficultyLevels() { }

	public AICheatModifierByRating[] get_CheatModifiersByRating() { }

	public AIDeck[] get_Decks() { }

	public bool get_LosingAI() { }

	public AIConfig ToProto() { }

}

