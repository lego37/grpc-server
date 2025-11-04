namespace Uncapped.Systems;

public class InstancedVFXSystem : ILateUpdateGameSystem, IGameplaySystem
{
	private struct ActiveBinding
	{
		public int ID; //Field offset: 0x0
		public VFXAttachBinder Binder; //Field offset: 0x8
		public Transform AttachTo; //Field offset: 0x10
		public float TimeLeft; //Field offset: 0x18
		public uint SimID; //Field offset: 0x1C
		public Id EventOwnerId; //Field offset: 0x20

	}

	private struct ActiveEndpointBinding
	{
		public int ID; //Field offset: 0x0
		public VFXEndpointAttachBinder Binder; //Field offset: 0x8
		public Transform AttachTo; //Field offset: 0x10
		public float TimeLeft; //Field offset: 0x18
		public uint EndpointOwnerID; //Field offset: 0x1C
		public Vector3 Offset; //Field offset: 0x20

	}

	private struct DelayedVFXData
	{
		public Vector3 Position; //Field offset: 0x0
		public Vector3 Direction; //Field offset: 0xC
		public float Radius; //Field offset: 0x18

	}

	private struct EffectAttachBinding
	{
		public VFXAttachBinder Binder; //Field offset: 0x0
		public int IDGenerator; //Field offset: 0x8

	}

	private struct EffectEndpointAttachBinding
	{
		public VFXEndpointAttachBinder Binder; //Field offset: 0x0
		public int IDGenerator; //Field offset: 0x8

	}

	private struct EffectInstance
	{
		public PoolObject<VisualEffect> Instance; //Field offset: 0x0
		public VFXEventAttribute Event; //Field offset: 0x10
		public int AttachID; //Field offset: 0x18
		public int EndpointAttachID; //Field offset: 0x1C

	}

	private const int MaxExpectedVFXSignals = 2048; //Field offset: 0x0
	private const int MaxExpectedClearVFXSignals = 1024; //Field offset: 0x0
	private const int MaxExpectedVFXAttachTypes = 1024; //Field offset: 0x0
	private static int BufferID; //Field offset: 0x0
	private static int EndpointBufferID; //Field offset: 0x4
	private static int DirectionID; //Field offset: 0x8
	private static int LifetimeID; //Field offset: 0xC
	private static int MaterialID; //Field offset: 0x10
	private static int PositionID; //Field offset: 0x14
	private static int UnitRadiusID; //Field offset: 0x18
	private static int VelocityID; //Field offset: 0x1C
	private IPresentationTime _presentationTime; //Field offset: 0x10
	private Simulation _simulation; //Field offset: 0x18
	private IVisualEffectPool _visualEffectPool; //Field offset: 0x20
	private EventHandleManager _eventHandlerManager; //Field offset: 0x28
	private PresentationComponentBuffers _presentationBuffers; //Field offset: 0x30
	private List<LooseVFXSignal> _looseSignals; //Field offset: 0x38
	private List<RootedVFXSignal> _rootedSignals; //Field offset: 0x40
	private List<ValueTuple`2<RootedVFXSignal, DelayedVFXData>> _delayedRootSignals; //Field offset: 0x48
	private List<ClearRootedVFXSignal> _activeClearSignals; //Field offset: 0x50
	private List<ClearRootedVFXSignal> _clearSignalsSwapBuffer; //Field offset: 0x58
	private Dictionary<VisualEffect, EffectInstance> _instancedEffectsMap; //Field offset: 0x60
	private List<EffectAttachBinding> _attachIDGenerators; //Field offset: 0x68
	private List<EffectEndpointAttachBinding> _endpointAttachIDGenerators; //Field offset: 0x70
	private bool _dirtyTimeScale; //Field offset: 0x78
	private List<ActiveBinding> _bindings; //Field offset: 0x80
	private List<ActiveEndpointBinding> _endpointBindings; //Field offset: 0x88

	private static InstancedVFXSystem() { }

	public InstancedVFXSystem(IGameDependenciesProvider dependencies) { }

	private void CheckAdditionalRootedVFXParameters(RootedVFXSignal rootedSignal, EffectInstance effectInstance, Nullable<DelayedVFXData> delayData) { }

	private void ExecuteRootedVFXSignal(RootedVFXSignal rootedSignal, Nullable<DelayedVFXData> delayData = null) { }

	private EffectInstance GetEffectInstance(VisualEffect effect) { }

	public override void LateUpdate() { }

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	private void Log(object message) { }

	private void OnClearVFXEvent(ClearRootedVFXSignal signal) { }

	private void OnGameSpeedChanged(GameSpeedChangedSignal timeEvent) { }

	private void OnLooseVFXEvent(LooseVFXSignal vfxSignal) { }

	private void OnPrewarmVFXEvent(PrewarmVFXSignal signal) { }

	private void OnRootedVFXEvent(RootedVFXSignal vfxSignal) { }

	private override void Uncapped.Systems.IGameplaySystem.Reset(ResetMode resetMode) { }

	private void UpdateVFXPlayRate() { }

}

