namespace Uncapped;

[CreateAssetMenu(fileName = "RestrictedRegionManagementConfigDefinition", menuName = "Scriptable Objects/Restricted Region Management Configuration")]
public class RestrictedRegionManagementConfigDefinition : ScriptableObject
{
	[SerializeField]
	private Region[] _nameRestrictedRegions; //Field offset: 0x18
	[SerializeField]
	private String[] _nameRestrictedCountryCodes; //Field offset: 0x20
	[SerializeField]
	private MatchmakingRegionMapping[] _regionMappings; //Field offset: 0x28
	[SerializeField]
	private PlayerNameCategoryWeightsByCountryCode[] _nameCategoryWeightsByCountryCode; //Field offset: 0x30
	[SerializeField]
	private PlayerNameCategoryWeight[] _nameCategoryDefaultWeights; //Field offset: 0x38
	[SerializeField]
	private String[] _chineseNames; //Field offset: 0x40
	[SerializeField]
	private String[] _koreanNames; //Field offset: 0x48
	[SerializeField]
	private String[] _japaneseNames; //Field offset: 0x50
	[SerializeField]
	private String[] _thaiNames; //Field offset: 0x58
	[SerializeField]
	private String[] _englishNames; //Field offset: 0x60

	public String[] ChineseNames
	{
		 get { } //Length: 5
	}

	public String[] EnglishNames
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

	public PlayerNameCategoryWeight[] NameCategoryDefaultWeights
	{
		 get { } //Length: 5
	}

	public PlayerNameCategoryWeightsByCountryCode[] NameCategoryWeightsByCountryCode
	{
		 get { } //Length: 5
	}

	public String[] NameRestrictedCountryCodes
	{
		 get { } //Length: 5
	}

	public Region[] NameRestrictedRegions
	{
		 get { } //Length: 5
	}

	public MatchmakingRegionMapping[] RegionMappings
	{
		 get { } //Length: 5
	}

	public String[] ThaiNames
	{
		 get { } //Length: 5
	}

	public RestrictedRegionManagementConfigDefinition() { }

	private void AddNamesToProto(RestrictedPlayerNameConfig nameConfig, PlayerNameCategory category, String[] names) { }

	public String[] get_ChineseNames() { }

	public String[] get_EnglishNames() { }

	public String[] get_JapaneseNames() { }

	public String[] get_KoreanNames() { }

	public PlayerNameCategoryWeight[] get_NameCategoryDefaultWeights() { }

	public PlayerNameCategoryWeightsByCountryCode[] get_NameCategoryWeightsByCountryCode() { }

	public String[] get_NameRestrictedCountryCodes() { }

	public Region[] get_NameRestrictedRegions() { }

	public MatchmakingRegionMapping[] get_RegionMappings() { }

	public String[] get_ThaiNames() { }

	public RestrictedRegionManagementConfig ToProto() { }

}

