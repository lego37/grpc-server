namespace Vuplex.WebView;

public interface IWithFind
{

	public void ClearFindMatches() { }

	public Task<FindResult> Find(string text, bool forward) { }

}

