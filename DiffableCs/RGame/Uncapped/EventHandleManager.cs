namespace Uncapped;

public class EventHandleManager
{
	[CompilerGenerated]
	private sealed class <ProcessLateUpdate>d__27 : IEnumerator<Single>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private float <>2__current; //Field offset: 0x14
		public EventHandleManager <>4__this; //Field offset: 0x18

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
		public <ProcessLateUpdate>d__27(int <>1__state) { }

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
	private sealed class <ProcessUpdate>d__28 : IEnumerator<Single>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private float <>2__current; //Field offset: 0x14
		public EventHandleManager <>4__this; //Field offset: 0x18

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
		public <ProcessUpdate>d__28(int <>1__state) { }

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
	internal struct DebugDrawingClusterMemberJob : IJob
	{
		public int Count; //Field offset: 0x0
		public float DebugFontSize; //Field offset: 0x4
		public CommandBuilder Builder; //Field offset: 0x8
		[NativeDisableContainerSafetyRestriction]
		public NativeArray<float2> Position; //Field offset: 0x20
		public NativeArray<FixedString32Bytes> Text; //Field offset: 0x30

		public override void Execute() { }

	}

	private IdRegistry _eventOwnerIdRegistry; //Field offset: 0x10
	private IdRegistry _eventHandleIdRegistry; //Field offset: 0x18
	private EntityIdSet _eventHandleUpdating; //Field offset: 0x20
	private SparseDataSet<IEventOwner> _eventOwners; //Field offset: 0x28
	private SparseDataSet<Dictionary`2<IEvent, ActiveEventMonitor>> _presentationEventMonitorMap; //Field offset: 0x30
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"eventOwnerId", "eventHandle"}])]
	private SparseDataSet<ValueTuple`2<Id, IEventHandle>> _eventHandles; //Field offset: 0x38
	private IGameDependenciesProvider _gameDeps; //Field offset: 0x40
	private CoroutineHandle _updateHandle; //Field offset: 0x48
	private CoroutineHandle _lateUpdateHandle; //Field offset: 0x4C
	private int _lastPresentedFrame; //Field offset: 0x50

	public IReadOnlySparseDataSet<IEventOwner> EventOwners
	{
		 get { } //Length: 5
	}

	public EventHandleManager() { }

	public void GatherInactiveEvents(EventContext eventContext, List<ValueTuple`2<Id, ActiveEventMonitor>> toRemove) { }

	public IReadOnlySparseDataSet<IEventOwner> get_EventOwners() { }

	public void Init(IGameDependenciesProvider deps) { }

	public bool IsEventDone(Id eventHandleId, EventContext eventContext) { }

	public bool IsEventOwnerIdValid(Id eventOwnerId) { }

	[IteratorStateMachine(typeof(<ProcessLateUpdate>d__27))]
	public IEnumerator<Single> ProcessLateUpdate() { }

	[IteratorStateMachine(typeof(<ProcessUpdate>d__28))]
	public IEnumerator<Single> ProcessUpdate() { }

	public void RegisterToUseEvent(IEventOwner owner) { }

	public void ReleaseEvent(Id eventOwnerId, IEvent eventKey, bool isInterrupt) { }

	private void ReleaseEventHandle(Id eventHandleId, bool isInterrupt) { }

	public void ReleaseOwner(IEventOwner owner) { }

	public void ReleaseRemoveList(List<ValueTuple`2<Id, ActiveEventMonitor>> removeList, bool isInterrupt) { }

	public void Reset() { }

	public bool ResolveExistingEventRunTime(Id eventOwnerId, IEvent eventKey, out ActiveEventMonitor activeEventHandle) { }

	private void Simulation_FrameUpdatedEvent(object sender, FrameUpdatedEventArgs e) { }

	public void TransferEventHandle(uint previousOwner, Id newOwner) { }

	public void TriggerUpdatableAndMonitorRequirement(IUnitLoopingEventData persistentEvent, EventContext eventContext) { }

	public void Unregister(IEventOwner unregister) { }

}

