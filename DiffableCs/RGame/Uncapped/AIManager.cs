namespace Uncapped;

[CreateAssetMenu(fileName = "AIManager", menuName = "Scriptable Objects/AI Manager", order = 1)]
public class AIManager : ScriptableObject, IDisposable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<IntKey`1<UnitType>, UInt32> <>9__31_0; //Field offset: 0x8
		public static Func<AIPlayerProcess, Boolean> <>9__65_0; //Field offset: 0x10
		public static Func<AIPlayerProcess, Boolean> <>9__66_0; //Field offset: 0x18
		public static Func<AIPlayerProcess, Boolean> <>9__68_0; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal uint <BuildFlatBuffer>b__31_0(IntKey<UnitType> x) { }

		internal bool <DestroyAI>b__68_0(AIPlayerProcess x) { }

		internal bool <GetAnyAIPaused>b__66_0(AIPlayerProcess player) { }

		internal bool <GetPausedAICount>b__65_0(AIPlayerProcess player) { }

	}

	[CompilerGenerated]
	private sealed class <>c__33
	{
		public static readonly <>c__33<TInput, TOutput> <>9; //Field offset: 0x0
		public static Func<IRuleSet`2<TInput, TOutput>, Boolean> <>9__33_0; //Field offset: 0x0
		public static Func<CrispWeightValue, CrispWeightValue> <>9__33_1; //Field offset: 0x0

		private static <>c__33`2() { }

		public <>c__33`2() { }

		internal bool <BuildFuzzyRules>b__33_0(IRuleSet<TInput, TOutput> x) { }

		internal CrispWeightValue <BuildFuzzyRules>b__33_1(CrispWeightValue x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass33_0
	{
		public CrispOutput<TOutput> crispoutput; //Field offset: 0x0

		public <>c__DisplayClass33_0`2() { }

		internal bool <BuildFuzzyRules>b__2(CrispWeightValue x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass54_0
	{
		public uint armyId; //Field offset: 0x10

		public <>c__DisplayClass54_0() { }

		internal bool <RequestAIWithProfile>b__0(AIPlayerProcess x) { }

	}

	[CompilerGenerated]
	private sealed class <WaitForWorldID>d__62 : IEnumerator<Single>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private float <>2__current; //Field offset: 0x14
		public Simulation playerSimulation; //Field offset: 0x18
		public Action onWorldIdCallback; //Field offset: 0x20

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
		public <WaitForWorldID>d__62(int <>1__state) { }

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

	[BurstCompile]
	private struct DebugPointsDrawingJob : IJob
	{
		public CommandBuilder Builder; //Field offset: 0x0
		public NativeArray<float2> Points; //Field offset: 0x18
		public NativeArray<Color> Colors; //Field offset: 0x28

		public override void Execute() { }

	}

	private string _aiManagerDebugText; //Field offset: 0x18
	[SerializeField]
	private GameObject _aiplayer; //Field offset: 0x20
	[SerializeField]
	private IntKey<AIProfile> _defaultAI; //Field offset: 0x28
	private IntKey<AIProfile>[] _armyAISelection; //Field offset: 0x30
	private IntKey<AIProfile>[] _debugArmyAISelection; //Field offset: 0x38
	private bool _needAIDebugInfo; //Field offset: 0x40
	[CompilerGenerated]
	private Action AIIsSetupForTestEvent; //Field offset: 0x48
	private List<AIPlayerProcess> _aiPlayers; //Field offset: 0x50
	private List<AIPlayerProcess> _aiPlayersTemp; //Field offset: 0x58
	private bool _hasDllAI; //Field offset: 0x60
	private List<UInt32> _spyOnArmy; //Field offset: 0x68
	private bool _noRejoin; //Field offset: 0x70
	private SimFrameComponentBuffers _simFrameTempBuffers; //Field offset: 0x78
	private ServiceManager _serverManager; //Field offset: 0x80
	private ClientGlobalConfigDefinition _clientGlobalConfig; //Field offset: 0x88
	private GlobalConfigDefinition _globalConfig; //Field offset: 0x90
	private MapManager _mapManager; //Field offset: 0x98
	private IStaticGameDataProvider _staticGameDataProvider; //Field offset: 0xA0
	private IGameDependenciesProvider _gameDeps; //Field offset: 0xA8
	private Simulation _playerSimulation; //Field offset: 0xB0
	private AIFuzzyTuning[] _armyAIFuzzyTuningPerArmy; //Field offset: 0xB8
	private ulong _aiWorld; //Field offset: 0xC0
	private int _lastUpdatedFrame; //Field offset: 0xC8

	public event Action AIIsSetupForTestEvent
	{
		[CompilerGenerated]
		 add { } //Length: 235
		[CompilerGenerated]
		 remove { } //Length: 235
	}

	public int AICount
	{
		 get { } //Length: 65
	}

	public List<AIPlayerProcess> AIPlayers
	{
		 get { } //Length: 5
	}

	public ulong AIWorld
	{
		 get { } //Length: 8
	}

	public string GameName
	{
		 get { } //Length: 42
	}

	public AIManager() { }

	public AIProfile ActiveAIProfile(uint armyId) { }

	public IntKey<AIProfile> ActiveAIProfileId(uint armyId) { }

	[CompilerGenerated]
	public void add_AIIsSetupForTestEvent(Action value) { }

	public AIPlayerProcess AddLocalAI(PlayerGameHandle aiPlayerName, string address, string port, string gameName, Simulation playerSimulation, Deck selectedDeck, Cosmetics cosmetics, AIType aiType, uint armyId, uint connectSeqId = 0) { }

	public void AddSpyArmy(uint armyId) { }

	public AIPlayerProcess AIHostGame(RGameSingleton context, IntKey<AIProfile> aiProfileId, AIType aiType, GameModeConfig modeConfig, string frontServerAddress, int frontServerPort, string gameName) { }

	public string AIStatue(int index) { }

	public string AIStatus() { }

	private void AIUpdateSimData() { }

	private void BuildFlatBuffer(FlatBufferBuilder builder, AIFuzzyTuning tuning) { }

	private VectorOffset BuildFuzzyRules(FlatBufferBuilder builder, AIFuzzyTuning tuning, IEnumerable<IRuleSet`2<TInput, TOutput>> ruleList) { }

	public bool CanRemoveAI() { }

	public void DestroyAI(AIPlayerProcess remove) { }

	public void DestroyAllAI(bool canRejoin) { }

	public override void Dispose() { }

	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	private void DrawDebug() { }

	public int get_AICount() { }

	public List<AIPlayerProcess> get_AIPlayers() { }

	public ulong get_AIWorld() { }

	public string get_GameName() { }

	public bool GetAnyAIPaused() { }

	public uint GetFirstEnemyArmy(uint armyId) { }

	public int GetPausedAICount() { }

	public void HandleApplicationQuit() { }

	public bool HasDebugAIProfile(uint armyId) { }

	public void Init(IGameDependenciesProvider deps, IMenuDependenciesProvider menuDeps, ClientGlobalConfigDefinition clientGlobal, GlobalConfigDefinition globalConfig, MapManager mapMan) { }

	public void InitForGame(Simulation playerSimulation, ServiceManager serverManager) { }

	public AIPlayer InstanceAIPlayer(string aiName) { }

	public void InvokeAIIsSetupForTestEvent() { }

	public bool IsGameReadyForAI() { }

	public bool IsSpyedOn(uint armyId) { }

	public void LeaveGame() { }

	private void OnAddAI(PlayerGameHandle aiPlayerHandle, Deck deck, Cosmetics cosmetics, AIType aiType, uint armyId, uint connectSeqId = 0) { }

	private void PlayerSimulation_GameCreatedEvent(object sender, GameCreatedEventArgs e) { }

	private void PlayerSimulation_SimulationShutdownEvent(object sender, SimulationShutdownEventArgs e) { }

	public void ProcessLateUpdate() { }

	public void ProcessUpdate() { }

	[CompilerGenerated]
	public void remove_AIIsSetupForTestEvent(Action value) { }

	public void RemoveSpyArmy(uint armyId) { }

	public void RequestAIWithProfile(PlayerGameHandle aiPlayerHandle, uint armyId, uint connectSeqId = 0) { }

	public void RequestPostGameAI(PlayerGameHandle aiPlayerHandle, Deck selectedDeck, Cosmetics cosmetics, AIType aiType) { }

	public void SetAllAIPause(bool pause) { }

	public void SetDebugAIOverride(uint armyId, IntKey<AIProfile> changeAI) { }

	public void SetDefaultAIOverride(uint armyId, IntKey<AIProfile> changeAI) { }

	public void SetNeedAIDebugInfo(bool need) { }

	public void UpdateAIRuleData(uint armyId, AIFuzzyTuning tuning) { }

	private void UpdateLabelBufferFromSim(LabelRegistryType type) { }

	[IteratorStateMachine(typeof(<WaitForWorldID>d__62))]
	private IEnumerator<Single> WaitForWorldID(Simulation playerSimulation, Action onWorldIdCallback) { }

}

