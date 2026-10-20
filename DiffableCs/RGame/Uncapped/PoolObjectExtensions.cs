namespace Uncapped;

[Extension]
public static class PoolObjectExtensions
{

	[Extension]
	public static void RegisterOneTimeReleaseCallback(PoolObject<GameObject> pooledObj, Action<GameObject> onReleaseCallback) { }

}

