namespace BugsnagUnity;

public interface IMetadataEditor
{

	public void AddMetadata(string section, string key, object value) { }

	public void AddMetadata(string section, IDictionary<String, Object> metadata) { }

	public void ClearMetadata(string section) { }

	public void ClearMetadata(string section, string key) { }

	public IDictionary<String, Object> GetMetadata(string section) { }

	public object GetMetadata(string section, string key) { }

}

