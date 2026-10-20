namespace Vuplex.WebView;

public interface ICookieManager
{

	public Task<Boolean> DeleteCookies(string url, string cookieName = null) { }

	public Task<Cookie[]> GetCookies(string url, string cookieName = null) { }

	public Task<Boolean> SetCookie(Cookie cookie) { }

}

