namespace Uncapped;

[PluginAttr("?SimulationDllPathIdxStandAlone")]
public class Simulation : ISimulation, IDisposable
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass195_0
	{
		public Simulation <>4__this; //Field offset: 0x10
		public GameData gameData; //Field offset: 0x18
		public Action onGameCreated; //Field offset: 0x20
		public bool recordFrames; //Field offset: 0x28

		public <>c__DisplayClass195_0() { }

		internal void <CreateGame>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass63_0
	{
		public Simulation <>4__this; //Field offset: 0x10
		public bool recordSimFrames; //Field offset: 0x18

		public <>c__DisplayClass63_0() { }

		internal void <StartSimThread>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <CheckForCatchUp>d__196 : IEnumerator<Single>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private float <>2__current; //Field offset: 0x14
		public Simulation <>4__this; //Field offset: 0x18

		private override float System.Collections.Generic.IEnumerator<System.Single>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 6
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 76
		}

		[DebuggerHidden]
		public <CheckForCatchUp>d__196(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override float System.Collections.Generic.IEnumerator<System.Single>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <CheckForCountdownFinish>d__197 : IEnumerator<Single>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private float <>2__current; //Field offset: 0x14
		public Simulation <>4__this; //Field offset: 0x18

		private override float System.Collections.Generic.IEnumerator<System.Single>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 6
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 76
		}

		[DebuggerHidden]
		public <CheckForCountdownFinish>d__197(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override float System.Collections.Generic.IEnumerator<System.Single>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private class LabelSimLookup
	{
		public Byte[] LabelsBuffer; //Field offset: 0x10
		public uint LabelSimBufferSize; //Field offset: 0x18

		public LabelSimLookup() { }

	}

	[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
	internal sealed class LogCallBack : MulticastDelegate
	{

		public LogCallBack(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(SimLogType type, string data, AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		public override void Invoke(SimLogType type, string data) { }

	}

	internal sealed class SimClearAllDebugDrawCommandBuffersDelegate : MulticastDelegate
	{

		public SimClearAllDebugDrawCommandBuffersDelegate(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(ulong worldHandle, AsyncCallback callback, object object) { }

		public override int EndInvoke(IAsyncResult result) { }

		public override int Invoke(ulong worldHandle) { }

	}

	internal sealed class SimCrashOnCommandDelegate : MulticastDelegate
	{

		public SimCrashOnCommandDelegate(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(AsyncCallback callback, object object) { }

		public override int EndInvoke(IAsyncResult result) { }

		public override int Invoke() { }

	}

	internal sealed class SimCreateWorldDelegate : MulticastDelegate
	{

		public SimCreateWorldDelegate(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(out Byte[] buffer, uint bytes, ref ulong handle, AsyncCallback callback, object object) { }

		public override int EndInvoke(ref ulong handle, IAsyncResult result) { }

		public override int Invoke(out Byte[] buffer, uint bytes, ref ulong handle) { }

	}

	internal sealed class SimDestroyDelegate : MulticastDelegate
	{

		public SimDestroyDelegate(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(AsyncCallback callback, object object) { }

		public override int EndInvoke(IAsyncResult result) { }

		public override int Invoke() { }

	}

	internal sealed class SimDestroyWorldDelegate : MulticastDelegate
	{

		public SimDestroyWorldDelegate(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(ulong worldHandle, AsyncCallback callback, object object) { }

		public override int EndInvoke(IAsyncResult result) { }

		public override int Invoke(ulong worldHandle) { }

	}

	internal sealed class SimGetConnectedPlayersDelegate : MulticastDelegate
	{

		public SimGetConnectedPlayersDelegate(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(ulong worldHandle, out IntPtr dst, AsyncCallback callback, object object) { }

		public override int EndInvoke(IAsyncResult result) { }

		public override int Invoke(ulong worldHandle, out IntPtr dst) { }

	}

	internal sealed class SimGetConnectedPlayersSizeAndVersionDelegate : MulticastDelegate
	{

		public SimGetConnectedPlayersSizeAndVersionDelegate(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(ulong worldHandle, ref int size, ref int version, AsyncCallback callback, object object) { }

		public override int EndInvoke(ref int size, ref int version, IAsyncResult result) { }

		public override int Invoke(ulong worldHandle, ref int size, ref int version) { }

	}

	internal sealed class SimGetDebugDrawCommandBufferCountDelegate : MulticastDelegate
	{

		public SimGetDebugDrawCommandBufferCountDelegate(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(ulong worldHandle, ref uint bufferCount, AsyncCallback callback, object object) { }

		public override int EndInvoke(ref uint bufferCount, IAsyncResult result) { }

		public override int Invoke(ulong worldHandle, ref uint bufferCount) { }

	}

	internal sealed class SimGetDebugDrawCommandBufferDelegate : MulticastDelegate
	{

		public SimGetDebugDrawCommandBufferDelegate(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(ulong worldHandle, out Byte[] dst, uint bufferIndex, AsyncCallback callback, object object) { }

		public override int EndInvoke(IAsyncResult result) { }

		public override int Invoke(ulong worldHandle, out Byte[] dst, uint bufferIndex) { }

	}

	internal sealed class SimGetDebugDrawCommandBufferSizeDelegate : MulticastDelegate
	{

		public SimGetDebugDrawCommandBufferSizeDelegate(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(ulong worldHandle, ref uint bufferSize, uint bufferIndex, AsyncCallback callback, object object) { }

		public override int EndInvoke(ref uint bufferSize, IAsyncResult result) { }

		public override int Invoke(ulong worldHandle, ref uint bufferSize, uint bufferIndex) { }

	}

	internal sealed class SimGetLabelsFrameBufferDelegate : MulticastDelegate
	{

		public SimGetLabelsFrameBufferDelegate(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(ulong worldHandle, uint registryID, out Byte[] dst, AsyncCallback callback, object object) { }

		public override int EndInvoke(IAsyncResult result) { }

		public override int Invoke(ulong worldHandle, uint registryID, out Byte[] dst) { }

	}

	internal sealed class SimGetLabelsFrameBufferSizeDelegate : MulticastDelegate
	{

		public SimGetLabelsFrameBufferSizeDelegate(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(ulong worldHandle, uint registryID, ref uint size, AsyncCallback callback, object object) { }

		public override int EndInvoke(ref uint size, IAsyncResult result) { }

		public override int Invoke(ulong worldHandle, uint registryID, ref uint size) { }

	}

	internal sealed class SimGetMapFrameDelegate : MulticastDelegate
	{

		public SimGetMapFrameDelegate(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(ulong worldHandle, out Byte[] dst, AsyncCallback callback, object object) { }

		public override int EndInvoke(IAsyncResult result) { }

		public override int Invoke(ulong worldHandle, out Byte[] dst) { }

	}

	internal sealed class SimGetMapFrameSizeDelegate : MulticastDelegate
	{

		public SimGetMapFrameSizeDelegate(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(ulong worldHandle, ref int size, AsyncCallback callback, object object) { }

		public override int EndInvoke(ref int size, IAsyncResult result) { }

		public override int Invoke(ulong worldHandle, ref int size) { }

	}

	internal sealed class SimGetSimFrameBufferDelegate : MulticastDelegate
	{

		public SimGetSimFrameBufferDelegate(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(ulong worldHandle, out IntPtr dst, AsyncCallback callback, object object) { }

		public override int EndInvoke(IAsyncResult result) { }

		public override int Invoke(ulong worldHandle, out IntPtr dst) { }

	}

	internal sealed class SimGetSystemCountDelegate : MulticastDelegate
	{

		public SimGetSystemCountDelegate(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(ulong worldHandle, ref uint count, AsyncCallback callback, object object) { }

		public override int EndInvoke(ref uint count, IAsyncResult result) { }

		public override int Invoke(ulong worldHandle, ref uint count) { }

	}

	internal sealed class SimGetSystemIDAttributesDelegate : MulticastDelegate
	{

		public SimGetSystemIDAttributesDelegate(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(ulong worldHandle, out SimSystemIdentificationAttribute[] dst, uint count, AsyncCallback callback, object object) { }

		public override int EndInvoke(IAsyncResult result) { }

		public override int Invoke(ulong worldHandle, out SimSystemIdentificationAttribute[] dst, uint count) { }

	}

	internal sealed class SimInitDelegate : MulticastDelegate
	{

		public SimInitDelegate(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(bool enableProfiling, AsyncCallback callback, object object) { }

		public override int EndInvoke(IAsyncResult result) { }

		public override int Invoke(bool enableProfiling) { }

	}

	internal sealed class SimMakeSimFrameDelegate : MulticastDelegate
	{

		public SimMakeSimFrameDelegate(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(ulong worldHandle, uint viewerAllianceId, ref uint size, AsyncCallback callback, object object) { }

		public override int EndInvoke(ref uint size, IAsyncResult result) { }

		public override int Invoke(ulong worldHandle, uint viewerAllianceId, ref uint size) { }

	}

	internal sealed class SimProcessMsgDelegate : MulticastDelegate
	{

		public SimProcessMsgDelegate(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(ulong worldHandle, out Byte[] buffer, uint bytes, AsyncCallback callback, object object) { }

		public override int EndInvoke(IAsyncResult result) { }

		public override int Invoke(ulong worldHandle, out Byte[] buffer, uint bytes) { }

	}

	internal sealed class SimSetDebugDrawCommandListsActiveDelegate : MulticastDelegate
	{

		public SimSetDebugDrawCommandListsActiveDelegate(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(ulong worldHandle, uint bufferCount, out Int32[] active, AsyncCallback callback, object object) { }

		public override int EndInvoke(IAsyncResult result) { }

		public override int Invoke(ulong worldHandle, uint bufferCount, out Int32[] active) { }

	}

	internal sealed class SimSetLogCallBackDelegate : MulticastDelegate
	{

		public SimSetLogCallBackDelegate(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(LogCallBack cb, AsyncCallback callback, object object) { }

		public override int EndInvoke(IAsyncResult result) { }

		public override int Invoke(LogCallBack cb) { }

	}

	internal sealed class SimSetLogFlagsDelegate : MulticastDelegate
	{

		public SimSetLogFlagsDelegate(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(uint flags, AsyncCallback callback, object object) { }

		public override int EndInvoke(IAsyncResult result) { }

		public override int Invoke(uint flags) { }

	}

	internal sealed class SimStepDelegate : MulticastDelegate
	{

		public SimStepDelegate(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(ulong worldHandle, uint dt, ref int currentGameTime, AsyncCallback callback, object object) { }

		public override int EndInvoke(ref int currentGameTime, IAsyncResult result) { }

		public override int Invoke(ulong worldHandle, uint dt, ref int currentGameTime) { }

	}

	public const int InitialSimFrameComponentBuffersSize = 262144; //Field offset: 0x0
	private const int InitialAllocatedSimPlayersBufferSize = 65536; //Field offset: 0x0
	private const int CaughtUpFrameDeltaThreshold = 3; //Field offset: 0x0
	private static readonly ReadOnlyCollection<UInt32> EmptyArmyIds; //Field offset: 0x0
	private const string DllIdx = "?SimulationDllPathIdxStandAlone"; //Field offset: 0x0
	private const int ErrorCodeSuccess = 0; //Field offset: 0x0
	public static readonly String[] PluginOptions; //Field offset: 0x8
	public static int PluginIdx; //Field offset: 0x10
	[PluginFunctionAttr("SimInit")]
	public static SimInitDelegate SimInit; //Field offset: 0x18
	[PluginFunctionAttr("SimDestroy")]
	public static SimDestroyDelegate SimDestroy; //Field offset: 0x20
	[PluginFunctionAttr("SimSetLogCallBack")]
	public static SimSetLogCallBackDelegate SimSetLogCallBack; //Field offset: 0x28
	[PluginFunctionAttr("SimSetLogFlags")]
	public static SimSetLogFlagsDelegate SimSetLogFlags; //Field offset: 0x30
	[PluginFunctionAttr("SimCreateWorld")]
	public static SimCreateWorldDelegate SimCreateWorld; //Field offset: 0x38
	[PluginFunctionAttr("SimDestroyWorld")]
	public static SimDestroyWorldDelegate SimDestroyWorld; //Field offset: 0x40
	[PluginFunctionAttr("SimStep")]
	public static SimStepDelegate SimStep; //Field offset: 0x48
	[PluginFunctionAttr("SimProcessMsg")]
	public static SimProcessMsgDelegate SimProcessMsg; //Field offset: 0x50
	[PluginFunctionAttr("SimGetSimFrameBuffer")]
	public static SimGetSimFrameBufferDelegate SimGetSimFrameBuffer; //Field offset: 0x58
	[PluginFunctionAttr("SimMakeSimFrame")]
	public static SimMakeSimFrameDelegate SimMakeSimFrame; //Field offset: 0x60
	[PluginFunctionAttr("SimGetLabelsFrameBufferSize")]
	public static SimGetLabelsFrameBufferSizeDelegate SimGetLabelsFrameBufferSize; //Field offset: 0x68
	[PluginFunctionAttr("SimGetLabelsFrameBuffer")]
	public static SimGetLabelsFrameBufferDelegate SimGetLabelsFrameBuffer; //Field offset: 0x70
	[PluginFunctionAttr("SimGetConnectedPlayersSizeAndVersion")]
	public static SimGetConnectedPlayersSizeAndVersionDelegate SimGetConnectedPlayersSizeAndVersion; //Field offset: 0x78
	[PluginFunctionAttr("SimGetConnectedPlayers")]
	public static SimGetConnectedPlayersDelegate SimGetConnectedPlayers; //Field offset: 0x80
	[PluginFunctionAttr("SimGetMapFrameSize")]
	public static SimGetMapFrameSizeDelegate SimGetMapFrameSize; //Field offset: 0x88
	[PluginFunctionAttr("SimGetMapFrame")]
	public static SimGetMapFrameDelegate SimGetMapFrame; //Field offset: 0x90
	[PluginFunctionAttr("SimCrashOnCommand")]
	[SimReleaseDebugOnly]
	public static SimCrashOnCommandDelegate SimCrashOnCommand; //Field offset: 0x98
	[PluginFunctionAttr("SimGetDebugDrawCommandBufferCount")]
	[SimReleaseDebugOnly]
	public static SimGetDebugDrawCommandBufferCountDelegate SimGetDebugDrawCommandBufferCount; //Field offset: 0xA0
	[PluginFunctionAttr("SimGetDebugDrawCommandBufferSize")]
	[SimReleaseDebugOnly]
	public static SimGetDebugDrawCommandBufferSizeDelegate SimGetDebugDrawCommandBufferSize; //Field offset: 0xA8
	[PluginFunctionAttr("SimGetDebugDrawCommandBuffer")]
	[SimReleaseDebugOnly]
	public static SimGetDebugDrawCommandBufferDelegate SimGetDebugDrawCommandBuffer; //Field offset: 0xB0
	[PluginFunctionAttr("SimClearAllDebugDrawCommandBuffers")]
	[SimReleaseDebugOnly]
	public static SimClearAllDebugDrawCommandBuffersDelegate SimClearAllDebugDrawCommandBuffers; //Field offset: 0xB8
	[PluginFunctionAttr("SimSetDebugDrawCommandListsActive")]
	[SimReleaseDebugOnly]
	public static SimSetDebugDrawCommandListsActiveDelegate SimSetDebugDrawCommandListsActive; //Field offset: 0xC0
	[PluginFunctionAttr("SimGetSystemCount")]
	public static SimGetSystemCountDelegate SimGetSystemCount; //Field offset: 0xC8
	[PluginFunctionAttr("SimGetSystemIDAttributes")]
	public static SimGetSystemIDAttributesDelegate SimGetSystemIDAttributes; //Field offset: 0xD0
	[CompilerGenerated]
	private EventHandler<FrameUpdatedEventArgs> FrameUpdatedEvent; //Field offset: 0x10
	[CompilerGenerated]
	private EventHandler<GameCreatedEventArgs> GameCreatedEvent; //Field offset: 0x18
	[CompilerGenerated]
	private Action GamePresentationStartedEvent; //Field offset: 0x20
	[CompilerGenerated]
	private EventHandler<GameCompletedEventArgs> GameCompletedEvent; //Field offset: 0x28
	[CompilerGenerated]
	private EventHandler<SimulationShutdownEventArgs> SimulationShutdownEvent; //Field offset: 0x30
	private CoroutineHandle _checkForCatchUp; //Field offset: 0x38
	private CoroutineHandle _checkForGameCountdownFinish; //Field offset: 0x3C
	public Action<SimPlayer> PlayerJoinedEvent; //Field offset: 0x40
	private List<SimPlayer> _deferredJoiningPlayers; //Field offset: 0x48
	private MemoryStream _gameDatastream; //Field offset: 0x50
	private CodedOutputStream _outputStream; //Field offset: 0x58
	private MovingAverageFloat _simStepTime; //Field offset: 0x60
	private MovingAverageFloat _processSimDataTime; //Field offset: 0x68
	private UnitManager _unitManager; //Field offset: 0x70
	private MapManager _mapManager; //Field offset: 0x78
	private StaticGameData _staticGameData; //Field offset: 0x80
	private ClientGlobalConfigDefinition _clientConfig; //Field offset: 0x88
	private SimPlayer _localPlayer; //Field offset: 0x90
	private HealthSystem _healthSystem; //Field offset: 0x98
	private LockedSpectatorCamera _lockedSpectatorCamera; //Field offset: 0xA0
	private int _currentSimFrame; //Field offset: 0xA8
	private int _currentPresentedFrame; //Field offset: 0xAC
	private int _currentSimGameTime; //Field offset: 0xB0
	private ProfilerCounter<Int32> _simFrameProfilerCounter; //Field offset: 0xB4
	private object _simViewThreadLock; //Field offset: 0xB8
	private List<UInt32> _activeSimViews; //Field offset: 0xC0
	private List<SimFrameComponentBuffers> _simViewOutbox; //Field offset: 0xC8
	private ReplayFrameAllocator[] _replayFrameAllocatorsByAlliance; //Field offset: 0xD0
	private Stopwatch _simTimer; //Field offset: 0xD8
	private int _simReturnValue; //Field offset: 0xE0
	private int _simPlayersVersion; //Field offset: 0xE4
	private Queue<InputActions> _inputActions; //Field offset: 0xE8
	private object _simInThreadLock; //Field offset: 0xF0
	private object _simOutThreadLock; //Field offset: 0xF8
	private bool _simThreadStop; //Field offset: 0x100
	private bool _isFirstFrameUpdate; //Field offset: 0x101
	private Thread _simThread; //Field offset: 0x108
	private SimFrameComponentBuffers _simThreadOut; //Field offset: 0x110
	private SimFrameComponentBuffersPool _framePool; //Field offset: 0x118
	private object _checksumLock; //Field offset: 0x120
	private LabelSimLookup[] _labelSimLookups; //Field offset: 0x128
	private object _labelOutLock; //Field offset: 0x130
	private Byte[][] _labelBufferOutbox; //Field offset: 0x138
	private UInt32[] _lastLabelBufferOutReadCheck; //Field offset: 0x140
	private SimFrameCollection _presentedFrames; //Field offset: 0x148
	private Byte[] _simMapBuffer; //Field offset: 0x150
	private SimMap _simMap; //Field offset: 0x158
	private SimPlayersBuffer _simPlayers; //Field offset: 0x160
	[CompilerGenerated]
	private readonly LocalAllianceNameCache <AllianceNameCache>k__BackingField; //Field offset: 0x168
	private ServiceManager _serverManager; //Field offset: 0x170
	private SignalRouter _signalRouter; //Field offset: 0x178
	private IGameSettingController _gameSettingController; //Field offset: 0x180
	private UnitLabelCache _unitLabelCache; //Field offset: 0x188
	private LabelSetCache<SimPresentationLabelType> _simFedPresentationLabelCache; //Field offset: 0x190
	private PresentationLabelCache _presentationLabelCache; //Field offset: 0x198
	private bool _simulationIsActive; //Field offset: 0x1A0
	private ulong _world; //Field offset: 0x1A8
	[CompilerGenerated]
	private bool <IsCatchingUp>k__BackingField; //Field offset: 0x1B0
	private uint _spectatorAllianceId; //Field offset: 0x1B4
	private uint _spectatorArmyId; //Field offset: 0x1B8
	private bool _spectatorFogOfWarEnabled; //Field offset: 0x1BC
	private bool _spectatorPlayerViewEnabled; //Field offset: 0x1BD

	public event EventHandler<FrameUpdatedEventArgs> FrameUpdatedEvent
	{
		[CompilerGenerated]
		 add { } //Length: 358
		[CompilerGenerated]
		 remove { } //Length: 358
	}

	public event EventHandler<GameCompletedEventArgs> GameCompletedEvent
	{
		[CompilerGenerated]
		 add { } //Length: 358
		[CompilerGenerated]
		 remove { } //Length: 358
	}

	public event EventHandler<GameCreatedEventArgs> GameCreatedEvent
	{
		[CompilerGenerated]
		 add { } //Length: 358
		[CompilerGenerated]
		 remove { } //Length: 358
	}

	public event Action GamePresentationStartedEvent
	{
		[CompilerGenerated]
		 add { } //Length: 235
		[CompilerGenerated]
		 remove { } //Length: 235
	}

	public event EventHandler<SimulationShutdownEventArgs> SimulationShutdownEvent
	{
		[CompilerGenerated]
		 add { } //Length: 358
		[CompilerGenerated]
		 remove { } //Length: 358
	}

	public int AllianceCount
	{
		 get { } //Length: 87
	}

	public LocalAllianceNameCache AllianceNameCache
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int CurrentPresentedFrame
	{
		 get { } //Length: 7
	}

	public int CurrentSimFrame
	{
		 get { } //Length: 7
	}

	public int CurrentSimGameTime
	{
		 get { } //Length: 7
	}

	public float ElapsedUnscaledSimTimeSeconds
	{
		 get { } //Length: 145
	}

	public GlobalConfig GlobalConfig
	{
		 get { } //Length: 30
	}

	public private bool IsCatchingUp
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public bool IsGameCompleted
	{
		 get { } //Length: 249
	}

	public bool IsInPregameCountdown
	{
		 get { } //Length: 89
	}

	public bool IsSimulationActive
	{
		 get { } //Length: 24
	}

	public bool IsSpectatingAll
	{
		 get { } //Length: 32
	}

	public SimPlayer LocalPlayer
	{
		 get { } //Length: 8
	}

	public uint LocalPlayerAllianceId
	{
		 get { } //Length: 22
	}

	public uint LocalPlayerArmyId
	{
		 get { } //Length: 22
	}

	public uint LocalPlayerOrSpectatedAllianceId
	{
		 get { } //Length: 37
	}

	public uint LocalPlayerOrSpectatedArmyId
	{
		 get { } //Length: 37
	}

	private ReplayFrameAllocator PlaybackReplayFrameAllocator
	{
		private get { } //Length: 132
	}

	public float PregameCountdownTimeLeft
	{
		 get { } //Length: 67
	}

	public PresentationLabelCache PresentationLabelCache
	{
		 get { } //Length: 8
	}

	public float RemainingUnscaledSimTimeSeconds
	{
		 get { } //Length: 215
	}

	public bool ShowCountDownGameTime
	{
		 get { } //Length: 42
	}

	public IReadOnlySimFrameCollection SimFrames
	{
		 get { } //Length: 8
	}

	public SimMap SimMap
	{
		 get { } //Length: 8
	}

	public Byte[] SimMapRaw
	{
		 get { } //Length: 8
	}

	public SimPlayersBuffer SimPlayers
	{
		 get { } //Length: 8
	}

	public uint SpectatorAllianceId
	{
		 get { } //Length: 7
	}

	public uint SpectatorArmyId
	{
		 get { } //Length: 7
	}

	public internal bool SpectatorFogOfWarEnabled
	{
		 get { } //Length: 8
		internal set { } //Length: 15
	}

	public bool SpectatorPlayerViewEnabled
	{
		 get { } //Length: 8
		 set { } //Length: 531
	}

	public StaticGameData StaticGameData
	{
		 get { } //Length: 8
	}

	private override List<SimPlayer> Uncapped.ISimulation.Players
	{
		private get { } //Length: 30
	}

	public UnitLabelCache UnitLabelCache
	{
		 get { } //Length: 8
	}

	public ulong World
	{
		 get { } //Length: 8
	}

	private static Simulation() { }

	public Simulation() { }

	[CompilerGenerated]
	private bool <CheckForCatchUp>b__196_0() { }

	[CompilerGenerated]
	private bool <CheckForCountdownFinish>b__197_0() { }

	[CompilerGenerated]
	public void add_FrameUpdatedEvent(EventHandler<FrameUpdatedEventArgs> value) { }

	[CompilerGenerated]
	public void add_GameCompletedEvent(EventHandler<GameCompletedEventArgs> value) { }

	[CompilerGenerated]
	public void add_GameCreatedEvent(EventHandler<GameCreatedEventArgs> value) { }

	[CompilerGenerated]
	public void add_GamePresentationStartedEvent(Action value) { }

	[CompilerGenerated]
	public void add_SimulationShutdownEvent(EventHandler<SimulationShutdownEventArgs> value) { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::BeforeSceneLoad (1))]
	private static void BeforeScene() { }

	public bool CanAlliancePing(uint allianceId) { }

	[IteratorStateMachine(typeof(<CheckForCatchUp>d__196))]
	private IEnumerator<Single> CheckForCatchUp() { }

	[IteratorStateMachine(typeof(<CheckForCountdownFinish>d__197))]
	private IEnumerator<Single> CheckForCountdownFinish() { }

	private void CheckForInsufficiencies() { }

	public void ClearAllDebugDrawCommandBuffers() { }

	public bool ConcedeGame() { }

	public void CreateGame(GameData gameData, Action onGameCreated, bool recordFrames) { }

	public bool DebugAllControlEnabled() { }

	public void DebugCrashSimOnCommand() { }

	public bool DenyConcedeRequest() { }

	private void DestroySimulation() { }

	private void DestroySimulationWorld() { }

	public override void Dispose() { }

	public int get_AllianceCount() { }

	[CompilerGenerated]
	public LocalAllianceNameCache get_AllianceNameCache() { }

	public int get_CurrentPresentedFrame() { }

	public int get_CurrentSimFrame() { }

	public int get_CurrentSimGameTime() { }

	public float get_ElapsedUnscaledSimTimeSeconds() { }

	public GlobalConfig get_GlobalConfig() { }

	[CompilerGenerated]
	public bool get_IsCatchingUp() { }

	public bool get_IsGameCompleted() { }

	public bool get_IsInPregameCountdown() { }

	public bool get_IsSimulationActive() { }

	public bool get_IsSpectatingAll() { }

	public SimPlayer get_LocalPlayer() { }

	public uint get_LocalPlayerAllianceId() { }

	public uint get_LocalPlayerArmyId() { }

	public uint get_LocalPlayerOrSpectatedAllianceId() { }

	public uint get_LocalPlayerOrSpectatedArmyId() { }

	private ReplayFrameAllocator get_PlaybackReplayFrameAllocator() { }

	public float get_PregameCountdownTimeLeft() { }

	public PresentationLabelCache get_PresentationLabelCache() { }

	public float get_RemainingUnscaledSimTimeSeconds() { }

	public bool get_ShowCountDownGameTime() { }

	public IReadOnlySimFrameCollection get_SimFrames() { }

	public SimMap get_SimMap() { }

	public Byte[] get_SimMapRaw() { }

	public SimPlayersBuffer get_SimPlayers() { }

	public uint get_SpectatorAllianceId() { }

	public uint get_SpectatorArmyId() { }

	public bool get_SpectatorFogOfWarEnabled() { }

	public bool get_SpectatorPlayerViewEnabled() { }

	public StaticGameData get_StaticGameData() { }

	public UnitLabelCache get_UnitLabelCache() { }

	public ulong get_World() { }

	public override IReadOnlyList<UInt32> GetAllianceArmyIds(uint allianceId) { }

	public uint GetArmyAllianceId(uint armyId) { }

	public int GetArmyIndexInAlliance(uint armyId, uint allianceId) { }

	public float GetAverageProcessSimDataTime() { }

	public float GetAverageSimulationTime() { }

	public DrawCommandList GetDebugDrawCommandBuffer(uint bufferIndex) { }

	public uint GetDebugDrawCommandBufferCount() { }

	public Perspective GetLocalPlayerPerspective() { }

	public SimPlayer GetSimPlayerByArmyId(uint armyId) { }

	public SimPlayer GetSpectatedPlayer() { }

	public bool GetSystemIDAttributes(ref SimSystemIdentificationAttribute[] idAttributes) { }

	public void HandleApplicationQuit() { }

	private void HandleGameStateChange() { }

	public void HandleUICommands(InputActions message) { }

	public void Init(CadenceManager cadenceManger, SignalRouter signalRouter, ServiceManager serviceManager, UnitManager unitManager, MapManager mapManager, ClientGlobalConfigDefinition clientConfig, CameraController cameraController, IGameSettingController gameSettingController) { }

	public bool IsAllianceValid(uint allianceId) { }

	public bool IsArmyValid(uint armyId) { }

	public SimFrameComponentBuffers LoadRecordedFrame(SimFrameComponentBuffers frameBuffers, int frameNumber) { }

	private void OnPlayerJoined(SimPlayer player) { }

	private void PostPresent() { }

	public void PresentAvailableSimFrame() { }

	private void PresentFrame(SimFrameComponentBuffers frame) { }

	public void PresentRecordedFrame(List<InputActions> replayActions, int targetFrame) { }

	private void PushAndPresent(SimFrameComponentBuffers frame, bool updateUnitManager = true) { }

	public void PushSimMessage(InputActions input) { }

	private void ReadSimFrame(SimFrameComponentBuffers frame, uint allianceId) { }

	private void ReadSimPlayers() { }

	public void RegisterSimView(uint armyID) { }

	[CompilerGenerated]
	public void remove_FrameUpdatedEvent(EventHandler<FrameUpdatedEventArgs> value) { }

	[CompilerGenerated]
	public void remove_GameCompletedEvent(EventHandler<GameCompletedEventArgs> value) { }

	[CompilerGenerated]
	public void remove_GameCreatedEvent(EventHandler<GameCreatedEventArgs> value) { }

	[CompilerGenerated]
	public void remove_GamePresentationStartedEvent(Action value) { }

	[CompilerGenerated]
	public void remove_SimulationShutdownEvent(EventHandler<SimulationShutdownEventArgs> value) { }

	public void SampleChecksums(SimChecksums message) { }

	[CompilerGenerated]
	private void set_IsCatchingUp(bool value) { }

	internal void set_SpectatorFogOfWarEnabled(bool value) { }

	public void set_SpectatorPlayerViewEnabled(bool value) { }

	public void SetDebugDrawCommandListsActive(uint count, Int32[] active) { }

	public int SetSimDll(int setDllTo) { }

	public void SetSpectatorArmyId(uint armyId) { }

	private bool ShouldShowUICommand(SimPlayer playerUsingCommand) { }

	private void SimThread(bool recordSimFrames) { }

	public void SimulationShutdown(SimulationShutdownReason reason) { }

	private void StartSimThread(bool recordSimFrames) { }

	private void StopSimThread() { }

	public void StopSimulation(SimulationShutdownReason reason) { }

	private bool TryExecuteHQAbility() { }

	public bool TryReadSimView(uint armyID, SimFrameComponentBuffers target, bool unpackflatbuffer) { }

	public Nullable<NativeArray`1<Byte>> TryUpdateSimLabelsBuffer(LabelRegistryType labelType) { }

	[Conditional("UNITY_EDITOR")]
	public void TryViewRecordedFrame(SimFrameComponentBuffers target, ref bool result) { }

	private override List<SimPlayer> Uncapped.ISimulation.get_Players() { }

	private void UpdateFrame(SimFrameComponentBuffers frame, uint allianceId) { }

	private void UpdateLabelCacheFromSim(LabelSetCache<TType> labelCache) { }

	private void UpdateLabelsFromSim() { }

	private void UpdateSimDebugBuffers() { }

	private void UpdateSimPlayers() { }

	private void WriteMessageToDatastream(IMessage message) { }

}

