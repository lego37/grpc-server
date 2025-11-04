namespace Febucci.UI.Core.Parsing;

public abstract class TagParserBase
{
	public char startSymbol; //Field offset: 0x10
	public char endSymbol; //Field offset: 0x12
	public char closingSymbol; //Field offset: 0x14

	public TagParserBase() { }

	public TagParserBase(char startSymbol, char closingSymbol, char endSymbol) { }

	public void Initialize() { }

	protected override void OnInitialize() { }

	public abstract bool TryProcessingTag(string textInsideBrackets, int tagLength, ref int realTextIndex, StringBuilder finalTextBuilder, int internalOrder) { }

}

