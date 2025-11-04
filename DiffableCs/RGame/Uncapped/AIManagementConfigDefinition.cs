namespace Uncapped;

[CreateAssetMenu(fileName = "AIManagementConfigDefinition", menuName = "Scriptable Objects/AI Management Configuration")]
public class AIManagementConfigDefinition : ScriptableObject
{
	[SerializeField]
	private AIProfilesByGameMode[] _profilesByGameMode; //Field offset: 0x18
	[SerializeField]
	private AIPlayerNameManagementConfigDefinition _nameConfig; //Field offset: 0x20
	[SerializeField]
	private AICharacterTable _characterPresets; //Field offset: 0x28
	[SerializeField]
	private AICosmeticCollection _randomizeCosmeticOptions; //Field offset: 0x30
	[SerializeField]
	private ABTestingBotConfigDefinition _abTestingBotConfig; //Field offset: 0x38

	public ABTestingBotConfigDefinition ABTestingBotConfig
	{
		 get { } //Length: 5
	}

	public AICharacterTable CharacterPresets
	{
		 get { } //Length: 5
	}

	public AIPlayerNameManagementConfigDefinition NameConfig
	{
		 get { } //Length: 5
	}

	public AIProfilesByGameMode[] ProfilesByGameMode
	{
		 get { } //Length: 5
	}

	public AICosmeticCollection RandomizeCosmeticOptions
	{
		 get { } //Length: 5
	}

	public AIManagementConfigDefinition() { }

	public ABTestingBotConfigDefinition get_ABTestingBotConfig() { }

	public AICharacterTable get_CharacterPresets() { }

	public AIPlayerNameManagementConfigDefinition get_NameConfig() { }

	public AIProfilesByGameMode[] get_ProfilesByGameMode() { }

	public AICosmeticCollection get_RandomizeCosmeticOptions() { }

	public AIManagementConfig ToProto() { }

}

