namespace Febucci.UI.Core.Parsing;

public class EventParser : TagParserBase
{
	private const char eventSymbol = '\u3F'; //Field offset: 0x0
	private EventMarker[] _results; //Field offset: 0x18

	public EventMarker[] results
	{
		 get { } //Length: 5
	}

	public EventParser(char openingBracket, char closingBracket, char closingTagSymbol) { }

	public EventMarker[] get_results() { }

	protected virtual void OnInitialize() { }

	public virtual bool TryProcessingTag(string textInsideBrackets, int tagLength, ref int realTextIndex, StringBuilder finalTextBuilder, int internalOrder) { }

}

