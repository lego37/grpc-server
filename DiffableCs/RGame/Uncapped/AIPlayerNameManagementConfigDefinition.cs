namespace Uncapped;

[CreateAssetMenu(fileName = "AIPlayerNameManagementConfigDefinition", menuName = "Scriptable Objects/AI Player Name Management Configuration")]
public class AIPlayerNameManagementConfigDefinition : ScriptableObject
{
	[SerializeField]
	private PlayerNameCategoryWeightsByRegion[] _nameCategoryWeightsByRegion; //Field offset: 0x18
	[SerializeField]
	private String[] _englishNames; //Field offset: 0x20
	[SerializeField]
	private String[] _chineseNames; //Field offset: 0x28
	[SerializeField]
	private String[] _koreanNames; //Field offset: 0x30
	[SerializeField]
	private String[] _germanNames; //Field offset: 0x38
	[SerializeField]
	private String[] _japaneseNames; //Field offset: 0x40
	[SerializeField]
	private String[] _russianNames; //Field offset: 0x48
	[SerializeField]
	private String[] _spanishNames; //Field offset: 0x50
	[SerializeField]
	private String[] _frenchNames; //Field offset: 0x58
	[SerializeField]
	private String[] _thaiNames; //Field offset: 0x60

	public String[] ChineseNames
	{
		 get { } //Length: 5
	}

	public String[] EnglishNames
	{
		 get { } //Length: 5
	}

	public String[] FrenchNames
	{
		 get { } //Length: 5
	}

	public String[] GermainNames
	{
		 get { } //Length: 5
	}

	public String[] JapaneseNames
	{
		 get { } //Length: 5
	}

	public String[] KoreanNames
	{
		 get { } //Length: 5
	}

	public PlayerNameCategoryWeightsByRegion[] NameCategoryWeightsByRegion
	{
		 get { } //Length: 5
	}

	public String[] RussianNames
	{
		 get { } //Length: 5
	}

	public String[] SpanishNames
	{
		 get { } //Length: 5
	}

	public String[] ThaiNames
	{
		 get { } //Length: 5
	}

	public AIPlayerNameManagementConfigDefinition() { }

	public String[] get_ChineseNames() { }

	public String[] get_EnglishNames() { }

	public String[] get_FrenchNames() { }

	public String[] get_GermainNames() { }

	public String[] get_JapaneseNames() { }

	public String[] get_KoreanNames() { }

	public PlayerNameCategoryWeightsByRegion[] get_NameCategoryWeightsByRegion() { }

	public String[] get_RussianNames() { }

	public String[] get_SpanishNames() { }

	public String[] get_ThaiNames() { }

	public AIPlayerNameConfig ToProto() { }

}

