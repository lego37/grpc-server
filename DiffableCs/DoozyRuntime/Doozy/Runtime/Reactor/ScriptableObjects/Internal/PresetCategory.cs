namespace Doozy.Runtime.Reactor.ScriptableObjects.Internal;

public class PresetCategory
{
	public string Category; //Field offset: 0x10
	public List<String> Names; //Field offset: 0x18

	public PresetCategory(string category) { }

	public PresetCategory AddName(string value) { }

}

