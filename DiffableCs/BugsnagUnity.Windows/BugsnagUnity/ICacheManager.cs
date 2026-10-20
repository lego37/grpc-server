namespace BugsnagUnity;

public interface ICacheManager
{

	public string GetCachedDeviceId() { }

	public string GetCachedEvent(string id) { }

	public List<String> GetCachedEventIds() { }

	public string GetCachedSession(string id) { }

	public List<String> GetCachedSessionIds() { }

	public void RemoveCachedEvent(string id) { }

	public void RemoveCachedSession(string id) { }

	public void SaveDeviceIdToCache(string id) { }

	public void SaveEventToCache(string id, string json) { }

	public void SaveSessionToCache(string id, string json) { }

}

