namespace Febucci.UI.Core.Parsing;

public class TMPTagParser : TagParserBase
{
	private struct TMPTagInfo
	{
		public readonly string tagOpening; //Field offset: 0x0
		public readonly bool increasesTextLength; //Field offset: 0x8

		public TMPTagInfo(string tagOpening, bool increasesTextLength = false) { }

	}

	private static readonly TMPTagInfo[] lookups; //Field offset: 0x0
	private readonly bool richTagsEnabled; //Field offset: 0x18

	private static TMPTagParser() { }

	public TMPTagParser(bool richTagsEnabled, char openingBracket, char closingBracket, char closingTagSymbol) { }

	public virtual bool TryProcessingTag(string textInsideBrackets, int tagLength, ref int realTextIndex, StringBuilder finalTextBuilder, int internalOrder) { }

}

