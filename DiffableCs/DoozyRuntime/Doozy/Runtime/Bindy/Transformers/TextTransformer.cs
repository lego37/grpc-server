namespace Doozy.Runtime.Bindy.Transformers;

[CreateAssetMenu(fileName = "Text", menuName = "Doozy/Bindy/Transformer/Text", order = -950)]
public class TextTransformer : ValueTransformer
{
	internal enum TransformMode
	{
		None = 0,
		LowerCaseWords = 1,
		FirstWordCapitalized = 2,
		CapitalizedWords = 3,
		CamelCase = 4,
		SnakeCase = 5,
		KebabCase = 6,
		PascalCase = 7,
		ScreamingSnakeCase = 8,
		CapitalizedSnakeCase = 9,
		Capitalize = 10,
		ToLowerCase = 11,
		ToUpperCase = 12,
		ToTitleCase = 13,
		ToSentenceCase = 14,
		InvertCase = 15,
	}

	private const char k_SnakeCaseSeparator = '\u5F'; //Field offset: 0x0
	private const char k_KebabCaseSeparator = '\u2D'; //Field offset: 0x0
	private const char k_SpaceSeparator = '\u20'; //Field offset: 0x0
	private static readonly Char[] SpaceSeparators; //Field offset: 0x0
	private StringBuilder m_Builder; //Field offset: 0x20
	[SerializeField]
	private TransformMode Mode; //Field offset: 0x28
	[SerializeField]
	private bool Trim; //Field offset: 0x2C
	[SerializeField]
	private bool RemoveExtraSpaces; //Field offset: 0x2D
	[SerializeField]
	private bool RemoveDiacritics; //Field offset: 0x2E
	[SerializeField]
	private bool RemoveNonAlphanumeric; //Field offset: 0x2F
	[SerializeField]
	private bool RemoveCharacters; //Field offset: 0x30
	[SerializeField]
	private string CharactersToRemove; //Field offset: 0x38
	[SerializeField]
	private bool Reverse; //Field offset: 0x40
	[SerializeField]
	private bool RemoveTabs; //Field offset: 0x41
	[SerializeField]
	private bool RemoveNewLines; //Field offset: 0x42
	[SerializeField]
	private bool RemoveLineBreaks; //Field offset: 0x43
	[SerializeField]
	private bool RemoveVerticalTabs; //Field offset: 0x44
	[SerializeField]
	private bool Truncate; //Field offset: 0x45
	[SerializeField]
	private int MaxLength; //Field offset: 0x48
	[SerializeField]
	private string TruncationIndicator; //Field offset: 0x50

	private StringBuilder builder
	{
		private get { } //Length: 175
	}

	public string charactersToRemove
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	public virtual string description
	{
		 get { } //Length: 49
	}

	protected virtual Type[] fromTypes
	{
		 get { } //Length: 284
	}

	public int maxLength
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public TransformMode mode
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public bool removeCharacters
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public bool removeDiacritics
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public bool removeExtraSpaces
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public bool removeLineBreaks
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public bool removeNewLines
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public bool removeNonAlphanumeric
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public bool removeTabs
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public bool removeVerticalTabs
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public bool reverse
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	protected virtual Type[] toTypes
	{
		 get { } //Length: 284
	}

	public bool trim
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public bool truncate
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public string truncationIndicator
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	private static TextTransformer() { }

	public TextTransformer() { }

	private string CamelCase(string str) { }

	private string Capitalize(string str) { }

	private string CapitalizedSnakeCase(string str) { }

	private string CapitalizedWords(string str) { }

	private string FirstWordCapitalized(string str) { }

	private StringBuilder get_builder() { }

	public string get_charactersToRemove() { }

	public virtual string get_description() { }

	protected virtual Type[] get_fromTypes() { }

	public int get_maxLength() { }

	public TransformMode get_mode() { }

	public bool get_removeCharacters() { }

	public bool get_removeDiacritics() { }

	public bool get_removeExtraSpaces() { }

	public bool get_removeLineBreaks() { }

	public bool get_removeNewLines() { }

	public bool get_removeNonAlphanumeric() { }

	public bool get_removeTabs() { }

	public bool get_removeVerticalTabs() { }

	public bool get_reverse() { }

	protected virtual Type[] get_toTypes() { }

	public bool get_trim() { }

	public bool get_truncate() { }

	public string get_truncationIndicator() { }

	private string GetTransform(string str) { }

	private string InvertCase(string str) { }

	private string KebabCase(string str) { }

	private string LowerCaseWords(string str) { }

	private string PascalCase(string str) { }

	private static string RemoveCharactersFromString(string str, string charactersToRemove) { }

	private static string RemoveDiacriticsFromString(string str) { }

	private static string RemoveExtraSpacesFromString(string str) { }

	private static string RemoveNonAlphanumericFromString(string str) { }

	private string ScreamingSnakeCase(string str) { }

	public void set_charactersToRemove(string value) { }

	public void set_maxLength(int value) { }

	public void set_mode(TransformMode value) { }

	public void set_removeCharacters(bool value) { }

	public void set_removeDiacritics(bool value) { }

	public void set_removeExtraSpaces(bool value) { }

	public void set_removeLineBreaks(bool value) { }

	public void set_removeNewLines(bool value) { }

	public void set_removeNonAlphanumeric(bool value) { }

	public void set_removeTabs(bool value) { }

	public void set_removeVerticalTabs(bool value) { }

	public void set_reverse(bool value) { }

	public void set_trim(bool value) { }

	public void set_truncate(bool value) { }

	public void set_truncationIndicator(string value) { }

	private string SnakeCase(string str) { }

	private static string ToLowerCase(string str) { }

	private string ToSentenceCase(string str) { }

	private string ToTitleCase(string str) { }

	private static string ToUpperCase(string str) { }

	public virtual object Transform(object source, object target) { }

}

