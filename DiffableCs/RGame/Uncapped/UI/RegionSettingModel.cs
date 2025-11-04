namespace Uncapped.UI;

public class RegionSettingModel : OptionSettingEnumModel, IInjectMenuDependencies
{
	[CompilerGenerated]
	private sealed class <GetSupportedRegions>d__8 : IEnumerable<Region>, IEnumerable, IEnumerator<Region>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private Region <>2__current; //Field offset: 0x14
		private int <>l__initialThreadId; //Field offset: 0x18
		private ServerFlags serverFlags; //Field offset: 0x20
		public ServerFlags <>3__serverFlags; //Field offset: 0x28

		private override Region System.Collections.Generic.IEnumerator<CommonPb.Region>.Current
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
		public <GetSupportedRegions>d__8(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Region> System.Collections.Generic.IEnumerable<CommonPb.Region>.GetEnumerator() { }

		[DebuggerHidden]
		private override Region System.Collections.Generic.IEnumerator<CommonPb.Region>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private AccountService _accountService; //Field offset: 0x28

	public RegionSettingModel() { }

	public virtual void ApplyChange(int parameter) { }

	public virtual void CreateModel() { }

	[IteratorStateMachine(typeof(<GetSupportedRegions>d__8))]
	private static IEnumerable<Region> GetSupportedRegions(ServerFlags serverFlags) { }

	private void OnServerFlagsUpdated(ServerFlags serverFlags) { }

	public virtual void ResetSetting() { }

	public virtual void SubscribeRelatedEvents() { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider dependencies) { }

	public virtual void UnsubscribeRelatedEvents() { }

}

