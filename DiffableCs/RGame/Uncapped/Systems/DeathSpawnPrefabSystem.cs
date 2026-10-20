namespace Uncapped.Systems;

public class DeathSpawnPrefabSystem : IUpdateGameSystem, IGameplaySystem
{
	private struct PendingReleaseData
	{
		public float ReleaseTime; //Field offset: 0x0
		public PoolObject<GameObject> ToRelease; //Field offset: 0x8
		public float PendingRagdollTime; //Field offset: 0x18
		public Nullable<Vector3> TransferredVelocity; //Field offset: 0x1C
		public Nullable<Vector3> TransferredTorque; //Field offset: 0x2C
		public DeathPrefabComponent DeathPrefabComponent; //Field offset: 0x40

	}

	private class TurretMaps
	{
		public ValueTuple<Int32, Int32>[] HorizontalTurretMap; //Field offset: 0x10
		public ValueTuple<Int32, Int32>[] VerticalTurretMap; //Field offset: 0x18

		public TurretMaps() { }

	}

	private IGameDependenciesProvider _dependencies; //Field offset: 0x10
	private IGameObjectPool _objectPool; //Field offset: 0x18
	private List<SpawnPrefabSignal> _pendingSpawns; //Field offset: 0x20
	private List<PendingReleaseData> _pendingRelease; //Field offset: 0x28
	private Dictionary<UInt32, TurretMaps> _turretMaps; //Field offset: 0x30

	public DeathSpawnPrefabSystem(IGameDependenciesProvider dependencies) { }

	private void FillTurretMap(SkinnedMeshRenderer[] skinnedMeshes, List<Transform> source, ref ValueTuple<Int32, Int32>[]& targetMap) { }

	private TurretMaps GetTurretMaps(IEventOwner eventOwner, DeathPrefabComponent deathComponent, AimingRotationComponent aimingRotationComponent) { }

	private void OnSpawnPrefabSignal(SpawnPrefabSignal signal) { }

	public override void Reset(ResetMode resetMode) { }

	private void TransferAnimationPose(IEventOwner eventOwner, DeathPrefabComponent deathComponent) { }

	public override void Update() { }

}

