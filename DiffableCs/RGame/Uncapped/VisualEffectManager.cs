namespace Uncapped;

public class VisualEffectManager : ITimePresenter
{
	[CompilerGenerated]
	private sealed class <ProcessUpdate>d__11 : IEnumerator<Single>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private float <>2__current; //Field offset: 0x14
		public VisualEffectManager <>4__this; //Field offset: 0x18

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
		public <ProcessUpdate>d__11(int <>1__state) { }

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

	private IVisualEffectPool _visualEffectPool; //Field offset: 0x10
	private ClientGlobalConfigDefinition _clientGlobalConfigDefinition; //Field offset: 0x18
	private GameServerIntegration _gameServerIntegration; //Field offset: 0x20
	private List<ActiveVisualEffect> _pendingReclaimList; //Field offset: 0x28
	private Dictionary<Int32, ActiveVisualEffect> _visualEffectHandle; //Field offset: 0x30
	private int _handleIdGenerator; //Field offset: 0x38
	private float _playrate; //Field offset: 0x3C
	private CoroutineHandle _processUpdateHandle; //Field offset: 0x40

	public VisualEffectManager() { }

	public static void AssignArmyColors(VisualEffect visualEffect, CosmeticArmyColors armyColors) { }

	public void HideEffect(int handleId) { }

	public void Init(IGameDependenciesProvider gameDependencies) { }

	public bool IsActiveEffect(int handleId) { }

	public int PlayGlobalVisualEffect(VisualEffect visualEffect, IEventOwner unit, Transform attachTo, Action onComplete = null) { }

	public int PlayGlobalVisualEffect(VisualEffect visualEffect, Vector3 position, Quaternion rotation, CosmeticArmyColors armyColors, Transform attachTo, bool worldPositionStays, Action onComplete = null) { }

	public void PlayLocalVisualEffect(VisualEffect visualEffect, CosmeticArmyColors armyColors) { }

	public int PlayVisualEffectInstance(ActiveVisualEffect activeObj, Vector3 position, Quaternion rotation, CosmeticArmyColors armyColors, Transform attachTo, bool worldPositionStays) { }

	[IteratorStateMachine(typeof(<ProcessUpdate>d__11))]
	protected IEnumerator<Single> ProcessUpdate() { }

	private void ReclaimVisualEffects(bool forceClean) { }

	public void ReplayEffect(int handleId) { }

	public void Reset() { }

	public ActiveVisualEffect ResolveReference(int handleId) { }

	public void RestartEffect(int handleId, Vector3 position, Quaternion rotation, CosmeticArmyColors armyColors, Transform attachTo, bool worldPositionStays) { }

	public void ShowEffect(int handleId) { }

	public void StopEffect(int handleId) { }

	private override void Uncapped.ITimePresenter.SetTimeScale(float timeScale) { }

}

