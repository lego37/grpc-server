namespace UnityEngine.VFX;

internal class LoopAndDelay : VFXSpawnerCallbacks
{
	internal class InputProperties
	{
		[Tooltip("Number of Loops (< 0 for infinite), evaluated when Context Start is hit")]
		public int LoopCount; //Field offset: 0x10
		[Tooltip("Duration of one loop, evaluated every loop")]
		public float LoopDuration; //Field offset: 0x14
		[Tooltip("Duration of in-between delay (after each loop), evaluated every loop")]
		public float Delay; //Field offset: 0x18

		public InputProperties() { }

	}

	private static readonly int loopCountPropertyID; //Field offset: 0x0
	private static readonly int loopDurationPropertyID; //Field offset: 0x4
	private static readonly int delayPropertyID; //Field offset: 0x8
	private int m_LoopMaxCount; //Field offset: 0x18
	private int m_LoopCurrentIndex; //Field offset: 0x1C
	private float m_WaitingForTotalTime; //Field offset: 0x20

	private static LoopAndDelay() { }

	public LoopAndDelay() { }

	public virtual void OnPlay(VFXSpawnerState state, VFXExpressionValues vfxValues, VisualEffect vfxComponent) { }

	public virtual void OnStop(VFXSpawnerState state, VFXExpressionValues vfxValues, VisualEffect vfxComponent) { }

	public virtual void OnUpdate(VFXSpawnerState state, VFXExpressionValues vfxValues, VisualEffect vfxComponent) { }

}

