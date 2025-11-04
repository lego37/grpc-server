namespace Uncapped;

public class AIPlayerProcess
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass62_0
	{
		public AbilityGroup group; //Field offset: 0x10

		public <>c__DisplayClass62_0() { }

		internal bool <AICastActiveAbility>b__0(ActiveAbilityGroup x) { }

	}

	[CompilerGenerated]
	private sealed class <PendingTargetGroundAbility>d__60 : IEnumerator<Single>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private float <>2__current; //Field offset: 0x14
		public float commandDelay; //Field offset: 0x18
		public IGameInstance gameInstance; //Field offset: 0x20
		public Func<UInt32, IEnumerable`1<UInt32>> getunits; //Field offset: 0x28
		public uint armyId; //Field offset: 0x30
		public Vector3 attackPos; //Field offset: 0x34
		public AbilityGroup abilityGroup; //Field offset: 0x40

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
		public <PendingTargetGroundAbility>d__60(int <>1__state) { }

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
	private sealed class <ProcessEnteringGame>d__50 : IEnumerator<Single>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private float <>2__current; //Field offset: 0x14
		public AIPlayerProcess <>4__this; //Field offset: 0x18
		public PlayerGameHandle aiPlayerGameHandle; //Field offset: 0x20
		public string gameName; //Field offset: 0x28
		public GameModeConfig hostGameMode; //Field offset: 0x30
		public string address; //Field offset: 0x38
		public int port; //Field offset: 0x40
		public AIType aiType; //Field offset: 0x44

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
		public <ProcessEnteringGame>d__50(int <>1__state) { }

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
	private sealed class <ReadAIInputAction>d__56 : IEnumerator<Single>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private float <>2__current; //Field offset: 0x14
		public AIPlayerProcess <>4__this; //Field offset: 0x18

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
		public <ReadAIInputAction>d__56(int <>1__state) { }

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
	private sealed class <SelectAllAliveCombatUnit>d__58 : IEnumerable<UInt32>, IEnumerable, IEnumerator<UInt32>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private uint <>2__current; //Field offset: 0x14
		private int <>l__initialThreadId; //Field offset: 0x18
		private IReadOnlySimFrameComponentBuffers simFrame; //Field offset: 0x20
		public IReadOnlySimFrameComponentBuffers <>3__simFrame; //Field offset: 0x28
		private uint armyId; //Field offset: 0x30
		public uint <>3__armyId; //Field offset: 0x34
		private StaticGameData staticGameData; //Field offset: 0x38
		public StaticGameData <>3__staticGameData; //Field offset: 0x40
		private Enumerator <>7__wrap1; //Field offset: 0x48

		private override uint System.Collections.Generic.IEnumerator<System.UInt32>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 4
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 72
		}

		[DebuggerHidden]
		public <SelectAllAliveCombatUnit>d__58(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<UInt32> System.Collections.Generic.IEnumerable<System.UInt32>.GetEnumerator() { }

		[DebuggerHidden]
		private override uint System.Collections.Generic.IEnumerator<System.UInt32>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <TimeOut>d__49 : IEnumerator<Single>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private float <>2__current; //Field offset: 0x14
		public AIPlayerProcess <>4__this; //Field offset: 0x18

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
		public <TimeOut>d__49(int <>1__state) { }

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
	private sealed class <UpdateAI>d__54 : IEnumerator<Single>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private float <>2__current; //Field offset: 0x14
		public AIPlayerProcess <>4__this; //Field offset: 0x18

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
		public <UpdateAI>d__54(int <>1__state) { }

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

	public const int InputActionMemoryBufferSize = 4096; //Field offset: 0x0
	private const int AICastAbilityIntervalSecond = 5; //Field offset: 0x0
	private IGameInstance _game; //Field offset: 0x10
	private AIStatus _joiningStatus; //Field offset: 0x18
	private SimPlayer _localPlayer; //Field offset: 0x20
	private AIManager _aiManager; //Field offset: 0x28
	private CoroutineHandle _aiJoiningHandle; //Field offset: 0x30
	private CoroutineHandle _joinTimeoutHandle; //Field offset: 0x34
	private CoroutineHandle _aiUpdateHandle; //Field offset: 0x38
	private ScriptGraphAsset _aiScript; //Field offset: 0x40
	private ClientGlobalConfigDefinition _clientConfig; //Field offset: 0x48
	private AIType _aiType; //Field offset: 0x50
	private AIPlayer _aiplayer; //Field offset: 0x58
	private bool _isPaused; //Field offset: 0x60
	private uint _buildOrderIndex; //Field offset: 0x64
	private string _resourcesString; //Field offset: 0x68
	private ArmyResources _currentResources; //Field offset: 0x70
	private EntityMemory _entityMemory; //Field offset: 0x80
	private IntPtr _inputActionReaderMemPtr; //Field offset: 0x88
	private Byte[] _inputActionReadBuffer; //Field offset: 0x90
	private SimFrameComponentBuffers _simFrameTempBuffers; //Field offset: 0x98
	private uint _requestedAsArmyId; //Field offset: 0xA0

	public string AIConnectionName
	{
		 get { } //Length: 99
	}

	public AIType AIType
	{
		 get { } //Length: 4
	}

	public uint ArmyId
	{
		 get { } //Length: 26
	}

	public IGameInstance Game
	{
		 get { } //Length: 5
	}

	public bool IsPaused
	{
		 get { } //Length: 5
	}

	public SimPlayer Player
	{
		 get { } //Length: 5
	}

	public uint RequestedArmyId
	{
		 get { } //Length: 7
	}

	public AIStatus Status
	{
		 get { } //Length: 4
	}

	public bool UseCSharpFlatBuffer
	{
		 get { } //Length: 8
	}

	public AIPlayerProcess() { }

	public static void AICastActiveAbility(IGameInstance gameInstance, uint entityId, ActiveAbilityGroup[] activeAbilityGroups) { }

	public void AIUpdateSimData(bool spying) { }

	public string DebugStatus() { }

	public void Dispose() { }

	public uint FindFirstEnemyArmyId() { }

	public string get_AIConnectionName() { }

	public AIType get_AIType() { }

	public uint get_ArmyId() { }

	public IGameInstance get_Game() { }

	public bool get_IsPaused() { }

	public SimPlayer get_Player() { }

	public uint get_RequestedArmyId() { }

	public AIStatus get_Status() { }

	public bool get_UseCSharpFlatBuffer() { }

	public void HandleApplicationQuit() { }

	public void Host(string address, int port, GameModeConfig hostGameMode, string gameName, PlayerGameHandle aiConnectionName, AIType aiType) { }

	public void Init(AIManager aiManager, IGameInstance game, AIType aiType, ClientGlobalConfigDefinition clientGlobalConfig, uint armyId) { }

	public void Join(string address, int port, string gameName, PlayerGameHandle aiConnectionName, AIType aiType) { }

	[IteratorStateMachine(typeof(<PendingTargetGroundAbility>d__60))]
	private static IEnumerator<Single> PendingTargetGroundAbility(IGameInstance gameInstance, uint armyId, Func<UInt32, IEnumerable`1<UInt32>> getunits, Vector3 attackPos, AbilityGroup abilityGroup, float commandDelay) { }

	[IteratorStateMachine(typeof(<ProcessEnteringGame>d__50))]
	private IEnumerator<Single> ProcessEnteringGame(string address, int port, GameModeConfig hostGameMode, string gameName, PlayerGameHandle aiPlayerGameHandle, AIType aiType) { }

	public void ProcessLateUpdate() { }

	public void ProcessUpdate() { }

	[IteratorStateMachine(typeof(<ReadAIInputAction>d__56))]
	private IEnumerator<Single> ReadAIInputAction() { }

	private void ReadUnsafe() { }

	public void RemoveFromGame() { }

	[IteratorStateMachine(typeof(<SelectAllAliveCombatUnit>d__58))]
	public static IEnumerable<UInt32> SelectAllAliveCombatUnit(StaticGameData staticGameData, IReadOnlySimFrameComponentBuffers simFrame, uint armyId) { }

	public void SetAIPause(bool pause) { }

	public static void TargetGroundAbility(IGameInstance gameInstance, IEnumerable<UInt32> units, Vector3 attackPos, AbilityGroup abilityGroup) { }

	public static void TimedTargetGroundAbility(IGameInstance gameInstance, uint armyId, Func<UInt32, IEnumerable`1<UInt32>> units, Vector3 attackPos, AbilityGroup abilityGroup, float commandDelay) { }

	[IteratorStateMachine(typeof(<TimeOut>d__49))]
	private IEnumerator<Single> TimeOut() { }

	[IteratorStateMachine(typeof(<UpdateAI>d__54))]
	private IEnumerator<Single> UpdateAI() { }

	private void UpdateLocalDataFromFrame(IReadOnlySimFrameComponentBuffers frame) { }

}

