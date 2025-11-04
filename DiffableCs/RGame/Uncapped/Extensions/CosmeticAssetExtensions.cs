namespace Uncapped.Extensions;

public static class CosmeticAssetExtensions
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<String, UInt32, String> <>9__8_2; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal string <FindFatalityAssets>b__8_2(string current, uint next) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		public ClientGlobalConfigDefinition clientGlobalConfig; //Field offset: 0x10
		public Func<SavedCosmetic, Boolean> <>9__1; //Field offset: 0x18

		public <>c__DisplayClass7_0() { }

		internal RefLinqEnumerable<SavedCosmetic, Where`3<SavedCosmetic, PureValueDelegate`2<SavedCosmetic, Boolean>, IReadOnlyListEnumerator`1<SavedCosmetic>>> <FindDefaultFatalityAsset>b__0(Cosmetics x) { }

		internal bool <FindDefaultFatalityAsset>b__1(SavedCosmetic z) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_0
	{
		public SimPlayer localPlayer; //Field offset: 0x10
		public SimPlayer ownerPlayer; //Field offset: 0x18

		public <>c__DisplayClass8_0() { }

		internal bool <FindFatalityAssets>b__0(ValueTuple<UInt32, CosmeticItemEventCollectionKey> x) { }

		internal bool <FindFatalityAssets>b__1(uint x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_1
	{
		public SimPlayer player; //Field offset: 0x10

		public <>c__DisplayClass8_1() { }

		internal bool <FindFatalityAssets>b__3(uint x) { }

	}

	[CompilerGenerated]
	private sealed class <FindAssets>d__1 : IEnumerable<T>, IEnumerable, IEnumerator<T>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x0
		private T <>2__current; //Field offset: 0x0
		private int <>l__initialThreadId; //Field offset: 0x0
		private IEnumerable<CosmeticItem> cosmeticItems; //Field offset: 0x0
		public IEnumerable<CosmeticItem> <>3__cosmeticItems; //Field offset: 0x0
		private IEnumerator<CosmeticItem> <>7__wrap1; //Field offset: 0x0
		private IEnumerator<T> <>7__wrap2; //Field offset: 0x0

		private override T System.Collections.Generic.IEnumerator<T>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 4
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 41
		}

		[DebuggerHidden]
		public <FindAssets>d__1`1(int <>1__state) { }

		private void <>m__Finally1() { }

		private void <>m__Finally2() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

		[DebuggerHidden]
		private override T System.Collections.Generic.IEnumerator<T>.get_Current() { }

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
	private sealed class <FindCosmeticItems>d__4 : IEnumerable<CosmeticItem>, IEnumerable, IEnumerator<CosmeticItem>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private CosmeticItem <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private IntKey<CosmeticItem>[] cosmetics; //Field offset: 0x28
		public IntKey<CosmeticItem>[] <>3__cosmetics; //Field offset: 0x30
		private CosmeticSlotLabelFilter labelFilter; //Field offset: 0x38
		public CosmeticSlotLabelFilter <>3__labelFilter; //Field offset: 0x40
		private IntKey<CosmeticItem>[] <>7__wrap1; //Field offset: 0x48
		private int <>7__wrap2; //Field offset: 0x50

		private override CosmeticItem System.Collections.Generic.IEnumerator<Uncapped.CosmeticItem>.Current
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
		public <FindCosmeticItems>d__4(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<CosmeticItem> System.Collections.Generic.IEnumerable<Uncapped.CosmeticItem>.GetEnumerator() { }

		[DebuggerHidden]
		private override CosmeticItem System.Collections.Generic.IEnumerator<Uncapped.CosmeticItem>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}


	public static IEnumerable<T> FindAssets(CosmeticSlotLabelFilter labelFilter, SimPlayer player) { }

	[IteratorStateMachine(typeof(<FindAssets>d__1`1))]
	public static IEnumerable<T> FindAssets(IEnumerable<CosmeticItem> cosmeticItems) { }

	public static IEnumerable<T> FindAssets(CosmeticItem cosmeticItem) { }

	public static IEnumerable<T> FindAssets(SimPlayer player) { }

	public static IEnumerable<CosmeticItem> FindCosmeticItems(CosmeticSlotLabelFilter labelFilter, SimPlayer player) { }

	[IteratorStateMachine(typeof(<FindCosmeticItems>d__4))]
	public static IEnumerable<CosmeticItem> FindCosmeticItems(CosmeticSlotLabelFilter labelFilter, IntKey<CosmeticItem>[] cosmetics) { }

	public static CosmeticItemEventCollectionKey FindDefaultFatalityAsset(ClientGlobalConfigDefinition clientGlobalConfig) { }

	public static CosmeticItemEventCollectionKey FindFatalityAssets(CosmeticSlotLabelFilter fatalityFilter, SimPlayer localPlayer, SimPlayer ownerPlayer, ISimulation sim) { }

	public static IntKey<EventCollection>[] FindSkinCosmeticEvents(IntKey<UnitType> unitType, IntKey<CosmeticItem>[] cosmetics) { }

}

