namespace Febucci.UI.Core.Parsing;

public class AnimationParser : TagParserBase
{
	private const char middleSymbolDefault = '\uA'; //Field offset: 0x0
	public Database<T> database; //Field offset: 0x0
	private VisibilityMode visibilityMode; //Field offset: 0x0
	private char middleSymbol; //Field offset: 0x0
	private Dictionary<String, AnimationRegion> _results; //Field offset: 0x0

	public AnimationRegion[] results
	{
		 get { } //Length: 223
	}

	public AnimationParser`1(char startSymbol, char closingSymbol, char endSymbol, VisibilityMode visibilityMode, Database<T> database) { }

	public AnimationParser`1(char startSymbol, char closingSymbol, char middleSymbol, char endSymbol, VisibilityMode visibilityMode, Database<T> database) { }

	public AnimationRegion[] get_results() { }

	protected virtual void OnInitialize() { }

	public virtual bool TryProcessingTag(string textInsideBrackets, int tagLength, ref int realTextIndex, StringBuilder finalTextBuilder, int internalOrder) { }

}

