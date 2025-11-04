namespace UniversalRenameTool;

public class SceneFindTool
{
	private Func<String, Boolean> _isWantedName; //Field offset: 0x10

	public SceneFindTool(Func<String, Boolean> isWantedName) { }

	private void FilterChilds(List<Object> container, GameObject gameObject, string text) { }

	public Object[] FilterObjects(GameObject root, string text) { }

	private void FilterObjects(List<Object> container, GameObject gameObject, string text) { }

	private void InitialFilter(List<Object> container, string text) { }

	private bool IsWantedGameObject(GameObject go, string text) { }

}

