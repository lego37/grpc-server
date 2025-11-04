namespace UnityEngine.VFX;

internal class SetSpawnTime : VFXSpawnerCallbacks
{
	private static readonly int spawnTimeID; //Field offset: 0x0

	private static SetSpawnTime() { }

	public SetSpawnTime() { }

	public virtual void OnPlay(VFXSpawnerState state, VFXExpressionValues vfxValues, VisualEffect vfxComponent) { }

	public virtual void OnStop(VFXSpawnerState state, VFXExpressionValues vfxValues, VisualEffect vfxComponent) { }

	public virtual void OnUpdate(VFXSpawnerState state, VFXExpressionValues vfxValues, VisualEffect vfxComponent) { }

}

