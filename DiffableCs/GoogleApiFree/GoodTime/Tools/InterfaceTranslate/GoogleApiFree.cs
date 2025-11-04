namespace GoodTime.Tools.InterfaceTranslate;

public class GoogleApiFree : ITranslateApi
{
	private const int MAXCHARS_FORREQUST = 5000; //Field offset: 0x0
	private const string SEPARATE_STRING = "[$]"; //Field offset: 0x0
	private const string SEPARATE_STRING2 = "[$ ]"; //Field offset: 0x0
	private const string SEPARATE_STRING3 = "[ $]"; //Field offset: 0x0

	public GoogleApiFree() { }

	private RespontTranslateGoogle DeserializeRespont(string json) { }

	private string RequestToGoogleApi(string sourceText, string sourceLanguage, string targetLanguage) { }

	public override string Translate(string sourceText, string sourceLanguage, string targetLanguage) { }

	public override Dictionary<String, String> Translate(Dictionary<String, String> words, string sourceLanguage, string targetLanguage) { }

}

