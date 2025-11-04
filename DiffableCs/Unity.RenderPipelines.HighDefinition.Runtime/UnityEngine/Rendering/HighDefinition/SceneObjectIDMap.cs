namespace UnityEngine.Rendering.HighDefinition;

internal class SceneObjectIDMap
{

	public SceneObjectIDMap() { }

	private static SceneObjectIDMapSceneAsset CreateSceneIDMapFor(Scene scene) { }

	public static void GetAllIDsFor(TCategory category, Scene scene, List<GameObject> outGameObjects, List<Int32> outIndices) { }

	public static void GetAllIDsForAllScenes(TCategory category, List<GameObject> outGameObjects, List<Int32> outIndices, List<Scene> outScenes) { }

	public static int GetOrCreateSceneObjectID(GameObject gameObject, TCategory category) { }

	private static bool TryGetOrCreateSceneIDMapFor(Scene scene, out SceneObjectIDMapSceneAsset map) { }

	private static bool TryGetSceneIDMapFor(Scene scene, out SceneObjectIDMapSceneAsset map) { }

	public static bool TryGetSceneObjectID(GameObject gameObject, out int index, out TCategory category) { }

}

