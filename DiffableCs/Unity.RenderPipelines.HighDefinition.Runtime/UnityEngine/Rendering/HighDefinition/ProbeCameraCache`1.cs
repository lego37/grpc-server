namespace UnityEngine.Rendering.HighDefinition;

internal class ProbeCameraCache : IDisposable
{
	private Stack<Camera> m_CameraPool; //Field offset: 0x0
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"camera", "lastFrame"}])]
	private Dictionary<K, ValueTuple`2<Camera, Int32>> m_Cache; //Field offset: 0x0
	private K[] m_TempCameraKeysCache; //Field offset: 0x0

	internal int cachedActiveCameraCount
	{
		internal get { } //Length: 65
	}

	public ProbeCameraCache`1() { }

	public void Clear() { }

	public override void Dispose() { }

	internal int get_cachedActiveCameraCount() { }

	public Camera GetOrCreate(K key, int frameCount) { }

	public void ReleaseCamerasUnusedFor(int frameWindow, int frameCount) { }

}

