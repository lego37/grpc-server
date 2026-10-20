namespace UnityEngine.VFX;

internal class SpawnOverDistance : VFXSpawnerCallbacks
{
	internal class InputProperties
	{
		public Vector3 Position; //Field offset: 0x10
		public float RatePerUnit; //Field offset: 0x1C
		public float VelocityThreshold; //Field offset: 0x20
		public bool ClampToOne; //Field offset: 0x24

		public InputProperties() { }

	}

	private static readonly int positionPropertyId; //Field offset: 0x0
	private static readonly int ratePerUnitPropertyId; //Field offset: 0x4
	private static readonly int velocityThresholdPropertyId; //Field offset: 0x8
	private static readonly int clampToOnePropertyId; //Field offset: 0xC
	private static readonly int positionAttributeId; //Field offset: 0x10
	private static readonly int oldPositionAttributeId; //Field offset: 0x14
	private Vector3 m_OldPosition; //Field offset: 0x18

	private static SpawnOverDistance() { }

	public SpawnOverDistance() { }

	public virtual void OnPlay(VFXSpawnerState state, VFXExpressionValues vfxValues, VisualEffect vfxComponent) { }

	public virtual void OnStop(VFXSpawnerState state, VFXExpressionValues vfxValues, VisualEffect vfxComponent) { }

	public virtual void OnUpdate(VFXSpawnerState state, VFXExpressionValues vfxValues, VisualEffect vfxComponent) { }

}

