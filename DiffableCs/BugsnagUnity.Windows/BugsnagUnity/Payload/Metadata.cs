namespace BugsnagUnity.Payload;

public class Metadata : PayloadContainer
{
	private INativeClient _nativeClient; //Field offset: 0x18

	public Metadata() { }

	internal Metadata(INativeClient nativeClient) { }

	public void AddMetadata(string section, string key, object value) { }

	public void AddMetadata(string section, IDictionary<String, Object> metadataSection) { }

	public void ClearMetadata(string section) { }

	public void ClearMetadata(string section, string key) { }

	public IDictionary<String, Object> GetMetadata(string section) { }

	public object GetMetadata(string section, string key) { }

	internal void MergeMetadata(IDictionary<String, Object> newMetadata) { }

	private bool SectionExists(string section) { }

}

