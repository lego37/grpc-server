namespace UnityEngine.Rendering.HighDefinition;

internal class SubFrameManager
{
	private float m_ShutterInterval; //Field offset: 0x10
	private float m_ShutterFullyOpen; //Field offset: 0x14
	private float m_ShutterBeginsClosing; //Field offset: 0x18
	private AnimationCurve m_ShutterCurve; //Field offset: 0x20
	private float m_OriginalCaptureDeltaTime; //Field offset: 0x28
	private float m_OriginalFixedDeltaTime; //Field offset: 0x2C
	private float m_OriginalTimeScale; //Field offset: 0x30
	private Dictionary<Int32, CameraData> m_CameraCache; //Field offset: 0x38
	private uint m_AccumulationSamples; //Field offset: 0x40
	private bool m_IsRecording; //Field offset: 0x44

	public bool isRecording
	{
		 get { } //Length: 5
	}

	public float shutterInterval
	{
		 get { } //Length: 6
	}

	public uint subFrameCount
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public SubFrameManager() { }

	internal void BeginRecording(int samples, float shutterInterval, AnimationCurve shutterProfile) { }

	internal void BeginRecording(int samples, float shutterInterval, float shutterFullyOpen = 0, float shutterBeginsClosing = 1) { }

	internal void Clear() { }

	internal Vector4 ComputeFrameWeights(int camID) { }

	internal void EndRecording() { }

	public bool get_isRecording() { }

	public float get_shutterInterval() { }

	public uint get_subFrameCount() { }

	internal CameraData GetCameraData(int camID) { }

	private void Init(int samples, float shutterInterval) { }

	internal void PrepareNewSubFrame() { }

	internal void Reset(int camID) { }

	internal void Reset() { }

	internal void SelectiveReset(uint maxSamples) { }

	public void set_subFrameCount(uint value) { }

	internal void SetCameraData(int camID, CameraData camData) { }

	private float ShutterProfile(float time) { }

}

