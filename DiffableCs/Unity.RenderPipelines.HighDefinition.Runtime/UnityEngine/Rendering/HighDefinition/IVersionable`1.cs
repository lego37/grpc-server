namespace UnityEngine.Rendering.HighDefinition;

public interface IVersionable
{

	public TVersion version
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public TVersion get_version() { }

	public void set_version(TVersion value) { }

}

