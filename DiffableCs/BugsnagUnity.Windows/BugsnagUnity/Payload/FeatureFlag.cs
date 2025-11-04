namespace BugsnagUnity.Payload;

public class FeatureFlag : PayloadContainer
{

	public string Name
	{
		 get { } //Length: 117
		 set { } //Length: 131
	}

	public string Variant
	{
		 get { } //Length: 117
		 set { } //Length: 131
	}

	internal FeatureFlag(Dictionary<String, Object> data) { }

	public FeatureFlag(string name) { }

	public FeatureFlag(string name, string variant) { }

	public string get_Name() { }

	public string get_Variant() { }

	public void set_Name(string value) { }

	public void set_Variant(string value) { }

}

