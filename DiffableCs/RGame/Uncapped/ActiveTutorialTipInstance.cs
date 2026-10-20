namespace Uncapped;

public class ActiveTutorialTipInstance
{
	[CompilerGenerated]
	private sealed class <Enter>d__4 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ObjectiveOwner owner; //Field offset: 0x20
		public ObjectiveDefinition objectiveDefinition; //Field offset: 0x28
		public ObjectiveBlackboard subObjectiveBlackboard; //Field offset: 0x30

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <Enter>d__4(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <Exit>d__5 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ObjectiveOwner owner; //Field offset: 0x20
		public ObjectiveBlackboard objectiveBlackboard; //Field offset: 0x28

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <Exit>d__5(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <ObjectiveFlow>d__6 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ActiveTutorialTipInstance <>4__this; //Field offset: 0x20
		public ObjectiveOwner owner; //Field offset: 0x28
		public ObjectiveDefinition objectiveDefinition; //Field offset: 0x30
		public ObjectiveBlackboard objectiveBlackboard; //Field offset: 0x38
		public IGameDependenciesProvider deps; //Field offset: 0x40

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <ObjectiveFlow>d__6(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <RunObjective>d__7 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ObjectiveDefinition objectiveDef; //Field offset: 0x20
		public ObjectiveOwner owner; //Field offset: 0x28
		public IGameDependenciesProvider deps; //Field offset: 0x30
		public ActiveTutorialTipInstance <>4__this; //Field offset: 0x38
		private ObjectiveBlackboard <subObjectiveBlackboard>5__2; //Field offset: 0x40
		private PooledObject<ObjectiveBlackboard> <>7__wrap2; //Field offset: 0x48

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <RunObjective>d__7(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private class ObjectiveBlackboard
	{
		public ObjectiveStatus Result; //Field offset: 0x10

		public ObjectiveBlackboard() { }

	}

	private ActiveTutorialTipInstance _childInstance; //Field offset: 0x10
	private UIFocusContextValues _uiFocusContext; //Field offset: 0x18

	public ActiveTutorialTipInstance() { }

	public void CleanUp() { }

	[IteratorStateMachine(typeof(<Enter>d__4))]
	private IEnumerator Enter(ObjectiveOwner owner, ObjectiveDefinition objectiveDefinition, ObjectiveBlackboard subObjectiveBlackboard) { }

	[IteratorStateMachine(typeof(<Exit>d__5))]
	private IEnumerator Exit(ObjectiveOwner owner, ObjectiveBlackboard objectiveBlackboard) { }

	[IteratorStateMachine(typeof(<ObjectiveFlow>d__6))]
	private IEnumerator ObjectiveFlow(IGameDependenciesProvider deps, ObjectiveOwner owner, ObjectiveDefinition objectiveDefinition, ObjectiveBlackboard objectiveBlackboard) { }

	[IteratorStateMachine(typeof(<RunObjective>d__7))]
	internal IEnumerator RunObjective(IGameDependenciesProvider deps, ObjectiveOwner owner, ObjectiveDefinition objectiveDef) { }

}

