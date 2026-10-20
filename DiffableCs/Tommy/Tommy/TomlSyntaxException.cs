namespace Tommy;

public class TomlSyntaxException : Exception
{
	[CompilerGenerated]
	private readonly ParseState <ParseState>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly int <Line>k__BackingField; //Field offset: 0x94
	[CompilerGenerated]
	private readonly int <Column>k__BackingField; //Field offset: 0x98

	public int Column
	{
		[CompilerGenerated]
		 get { } //Length: 7
	}

	public int Line
	{
		[CompilerGenerated]
		 get { } //Length: 7
	}

	public ParseState ParseState
	{
		[CompilerGenerated]
		 get { } //Length: 7
	}

	public TomlSyntaxException(string message, ParseState state, int line, int col) { }

	[CompilerGenerated]
	public int get_Column() { }

	[CompilerGenerated]
	public int get_Line() { }

	[CompilerGenerated]
	public ParseState get_ParseState() { }

}

