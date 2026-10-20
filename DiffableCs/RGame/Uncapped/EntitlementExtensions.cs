namespace Uncapped;

[Extension]
public static class EntitlementExtensions
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<ExchangeRule, IEnumerable`1<ExchangeItemDescriptor>> <>9__1_0; //Field offset: 0x8
		public static Func<ExchangeItemDescriptor, Boolean> <>9__1_1; //Field offset: 0x10
		public static Func<ExchangeItemDescriptor, String> <>9__1_2; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal IEnumerable<ExchangeItemDescriptor> <BuildExchangeSummaryText>b__1_0(ExchangeRule r) { }

		internal bool <BuildExchangeSummaryText>b__1_1(ExchangeItemDescriptor ei) { }

		internal string <BuildExchangeSummaryText>b__1_2(ExchangeItemDescriptor ei) { }

	}

	[CompilerGenerated]
	private sealed class <GetAllRewardedItemEntitlements>d__2 : IEnumerable<EntitlementConfig>, IEnumerable, IEnumerator<EntitlementConfig>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private EntitlementConfig <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private IntKey<Entitlement> entitlementKey; //Field offset: 0x24
		public IntKey<Entitlement> <>3__entitlementKey; //Field offset: 0x28
		private RuntimeBundleItem[] <>7__wrap1; //Field offset: 0x30
		private int <>7__wrap2; //Field offset: 0x38
		private IEnumerator<EntitlementConfig> <>7__wrap3; //Field offset: 0x40

		private override EntitlementConfig System.Collections.Generic.IEnumerator<Uncapped.EntitlementConfig>.Current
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
		public <GetAllRewardedItemEntitlements>d__2(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<EntitlementConfig> System.Collections.Generic.IEnumerable<Uncapped.EntitlementConfig>.GetEnumerator() { }

		[DebuggerHidden]
		private override EntitlementConfig System.Collections.Generic.IEnumerator<Uncapped.EntitlementConfig>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}


	[Extension]
	public static string BuildExchangeSummaryText(EntitlementDefinition entitlement) { }

	[Extension]
	[IteratorStateMachine(typeof(<GetAllRewardedItemEntitlements>d__2))]
	public static IEnumerable<EntitlementConfig> GetAllRewardedItemEntitlements(IntKey<Entitlement> entitlementKey) { }

	[Extension]
	public static string GetHumanReadablePrice(EntitlementDefinition entitlement) { }

}

