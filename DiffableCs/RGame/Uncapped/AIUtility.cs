namespace Uncapped;

public static class AIUtility
{
	[CompilerGenerated]
	private sealed class <WaitSimFrame>d__3 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Simulation sim; //Field offset: 0x20
		private int <curFrame>5__2; //Field offset: 0x28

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
		public <WaitSimFrame>d__3(int <>1__state) { }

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
	private sealed class <WaitSimSecond>d__4 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Simulation sim; //Field offset: 0x20
		public int second; //Field offset: 0x28
		private float <endTime>5__2; //Field offset: 0x2C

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
		public <WaitSimSecond>d__4(int <>1__state) { }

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


	public static void BuildAbilityCommand(List<ExecuteCommandEntityTypeData> commands, IEnumerable<UInt32> casters, uint abilityId, IntKey<UnitType> unitType) { }

	public static bool BuildUnit(IGameInstance game, SimPlayer player, AbilityConfig buildAbility, out bool meetPrereq, Nullable<ArmyResources> currentResources) { }

	public static bool GetBuildAbilityFromUnitDefinition(SimDeck deck, AbilityConfig[] abilities, IntKey<UnitType> unitTypeToBuild, out AbilityConfig buildAbility) { }

	[IteratorStateMachine(typeof(<WaitSimFrame>d__3))]
	public static IEnumerator WaitSimFrame(Simulation sim) { }

	[IteratorStateMachine(typeof(<WaitSimSecond>d__4))]
	public static IEnumerator WaitSimSecond(Simulation sim, int second) { }

}

