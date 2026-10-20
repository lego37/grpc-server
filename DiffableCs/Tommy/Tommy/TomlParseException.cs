namespace Tommy;

public class TomlParseException : Exception
{
	[CompilerGenerated]
	private readonly TomlTable <ParsedTable>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly IEnumerable<TomlSyntaxException> <SyntaxErrors>k__BackingField; //Field offset: 0x98

	public TomlTable ParsedTable
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IEnumerable<TomlSyntaxException> SyntaxErrors
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public TomlParseException(TomlTable parsed, IEnumerable<TomlSyntaxException> exceptions) { }

	[CompilerGenerated]
	public TomlTable get_ParsedTable() { }

	[CompilerGenerated]
	public IEnumerable<TomlSyntaxException> get_SyntaxErrors() { }

}

