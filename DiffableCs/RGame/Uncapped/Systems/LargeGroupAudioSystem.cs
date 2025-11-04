namespace Uncapped.Systems;

public class LargeGroupAudioSystem : IGameplaySystem, IUpdateGameSystem, ILateUpdateGameSystem
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<KeyValuePair`2<LargeGroupAudioElement, List`1<SectorAudioOwner>>, IEnumerable`1<SectorAudioOwner>> <>9__16_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal IEnumerable<SectorAudioOwner> <DrawDebug>b__16_0(KeyValuePair<LargeGroupAudioElement, List`1<SectorAudioOwner>> x) { }

	}

	[BurstCompile]
	private struct DebugDrawingJob : IJob
	{
		public CommandBuilder Builder; //Field offset: 0x0
		public NativeArray<ValueTuple`2<Vector3, Single>> AudioPoints; //Field offset: 0x18
		public NativeArray<FixedString512Bytes> Text; //Field offset: 0x28
		public NativeArray<Single> TargetVolume; //Field offset: 0x38

		public override void Execute() { }

	}

	private IDirectionalSectorQuery _dirSectorQuery; //Field offset: 0x10
	private LargeGroupAudioTable _largeGroupAudioTable; //Field offset: 0x18
	private AudioSourceManager _audioSourceManager; //Field offset: 0x20
	private IGameDependenciesProvider _deps; //Field offset: 0x28
	private IGameObjectPool _gameObjectPool; //Field offset: 0x30
	private IPresentationTime _presentationTime; //Field offset: 0x38
	private Simulation _simulation; //Field offset: 0x40
	private Dictionary<LargeGroupAudioElement, List`1<SectorAudioOwner>> _situationActiveAudio; //Field offset: 0x48
	private GameObject _templateGO; //Field offset: 0x50

	public LargeGroupAudioSystem(IGameDependenciesProvider deps) { }

	[CompilerGenerated]
	private void <.ctor>b__9_0(AsyncOperationHandle<LargeGroupAudioTable> handle) { }

	private void ContributeAudioAtPosition(int count, float2 pos, LargeGroupAudioElement element, List<SectorAudioData> dataPoints) { }

	private SectorAudioOwner CreateSectorAudioOwnerInstance(LargeGroupAudioElement audioElement) { }

	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	private void DrawDebug() { }

	private void Finalize(LargeGroupAudioElement audioElement, List<SectorAudioData> dataPoints) { }

	private override void Uncapped.Systems.IGameplaySystem.Reset(ResetMode resetMode) { }

	private override void Uncapped.Systems.ILateUpdateGameSystem.LateUpdate() { }

	private override void Uncapped.Systems.IUpdateGameSystem.Update() { }

}

