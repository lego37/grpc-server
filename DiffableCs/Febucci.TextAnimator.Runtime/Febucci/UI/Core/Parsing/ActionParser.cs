namespace Febucci.UI.Core.Parsing;

public sealed class ActionParser : TagParserBase
{
	public ActionDatabase database; //Field offset: 0x18
	private ActionMarker[] _results; //Field offset: 0x20

	public ActionMarker[] results
	{
		 get { } //Length: 5
	}

	public ActionParser(char startSymbol, char closingSymbol, char endSymbol, ActionDatabase actionDatabase) { }

	public ActionMarker[] get_results() { }

	protected virtual void OnInitialize() { }

	public virtual bool TryProcessingTag(string textInsideBrackets, int tagLength, ref int realTextIndex, StringBuilder finalTextBuilder, int internalOrder) { }

}

