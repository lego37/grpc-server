namespace FTS;

public class NativePluginLoader : MonoBehaviour, ISerializationCallbackReceiver
{
	private const string EXT = ".dll"; //Field offset: 0x0
	private static NativePluginLoader _singleton; //Field offset: 0x0
	private Dictionary<String, IntPtr> _loadedPlugins; //Field offset: 0x20
	private List<FieldInfo> _loadedFields; //Field offset: 0x28

	public NativePluginLoader() { }

	public void ApplicationQuit() { }

	protected void Awake() { }

	public void LoadAll() { }

	internal void LoadByPluginClassType(Type type) { }

	protected void OnDestroy() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

	public void UnloadAll() { }

}

