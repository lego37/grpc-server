namespace UnityEngine.VFX;

internal class IncrementStripIndexOnStart : VFXSpawnerCallbacks
{
	internal class InputProperties
	{
		[Tooltip("Maximum Strip Count (Used to cycle indices)")]
		public uint StripMaxCount; //Field offset: 0x10

		public InputProperties() { }

	}

	private static readonly int stripMaxCountID; //Field offset: 0x0
	private static readonly int stripIndexID; //Field offset: 0x4
	private uint m_Index; //Field offset: 0x18

	private static IncrementStripIndexOnStart() { }

	public IncrementStripIndexOnStart() { }

	public virtual void OnPlay(VFXSpawnerState state, VFXExpressionValues vfxValues, VisualEffect vfxComponent) { }

	public virtual void OnStop(VFXSpawnerState state, VFXExpressionValues vfxValues, VisualEffect vfxComponent) { }

	public virtual void OnUpdate(VFXSpawnerState state, VFXExpressionValues vfxValues, VisualEffect vfxComponent) { }

}

