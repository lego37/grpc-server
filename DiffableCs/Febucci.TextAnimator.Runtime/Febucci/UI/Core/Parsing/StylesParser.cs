namespace Febucci.UI.Core.Parsing;

public class StylesParser : TagParserBase
{
	private StyleSheetScriptable sheet; //Field offset: 0x18
	private List<String> openedTags; //Field offset: 0x20

	public StylesParser(char startSymbol, char closingSymbol, char endSymbol, StyleSheetScriptable sheet) { }

	public virtual bool TryProcessingTag(string textInsideBrackets, int tagLength, ref int realTextIndex, StringBuilder finalTextBuilder, int internalOrder) { }

}

