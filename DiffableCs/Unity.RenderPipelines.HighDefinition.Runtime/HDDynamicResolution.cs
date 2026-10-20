//Type is in global namespace

public class HDDynamicResolution : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static PerformDynamicRes <>9__16_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal float <Update>b__16_0() { }

	}

	private const uint InitialFramesToSkip = 1; //Field offset: 0x0
	private static float s_CurrentScaleFraction; //Field offset: 0x0
	[Min(1)]
	[Tooltip("Sets the desired target frame rate in FPS. If Application.targetFrameRate is already set, Application.targetFrameRate overrides this parameter.")]
	public float DefaultTargetFrameRate; //Field offset: 0x20
	[Min(1)]
	[Tooltip("Per how many frames we evaluate GPU performance against the target frame rate, using the averaged GPU frame time over frames.")]
	public int EvaluationFrameCount; //Field offset: 0x24
	[Tooltip("Sets the number of consecutive times where the GPU performance is above the target to increase dynamic resolution by one step.")]
	public uint ScaleUpDuration; //Field offset: 0x28
	[Tooltip("Sets the number of consecutive times where the GPU performance is below the target to decrease dynamic resolution by one step.")]
	public uint ScaleDownDuration; //Field offset: 0x2C
	[Min(1)]
	[Tooltip("Sets the number of steps to upscale from minimum screen percentage to maximum screen percentage set in the current HDRP Asset.")]
	public int ScaleUpStepCount; //Field offset: 0x30
	[Min(1)]
	[Tooltip("Sets the number of steps to downscale from maximum screen percentage to minimum screen percentage set in the current HDRP Asset.")]
	public int ScaleDownStepCount; //Field offset: 0x34
	[Tooltip("Enables the debug view of dynamic resolution.")]
	public bool EnableDebugView; //Field offset: 0x38
	private float m_AccumGPUFrameTime; //Field offset: 0x3C
	private int m_CurrentFrameSlot; //Field offset: 0x40
	private float m_GPUFrameTime; //Field offset: 0x44
	private uint m_ScaleUpCounter; //Field offset: 0x48
	private uint m_ScaleDownCounter; //Field offset: 0x4C
	private bool m_Initialized; //Field offset: 0x50
	private uint m_InitialFrameCounter; //Field offset: 0x54

	private static HDDynamicResolution() { }

	public HDDynamicResolution() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnGUI() { }

	private void ResetCounters() { }

	private static void ResetScale() { }

	private void Start() { }

	private void Update() { }

	private bool UpdateFrameStats() { }

	private void UpdateGUIData(FrameTiming timing) { }

}

