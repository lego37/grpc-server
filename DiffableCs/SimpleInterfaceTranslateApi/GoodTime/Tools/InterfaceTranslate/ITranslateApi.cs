namespace GoodTime.Tools.InterfaceTranslate;

public interface ITranslateApi
{

	public string Translate(string word, string sourceLanguage, string targetLanguage) { }

	public Dictionary<String, String> Translate(Dictionary<String, String> words, string sourceLanguage, string targetLanguage) { }

}

