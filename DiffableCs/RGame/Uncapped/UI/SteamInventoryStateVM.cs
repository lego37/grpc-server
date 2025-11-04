namespace Uncapped.UI;

public class SteamInventoryStateVM : ViewModel
{
	[CompilerGenerated]
	private sealed class <CheckSteamInventoryState>d__7 : IEnumerator<Single>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private float <>2__current; //Field offset: 0x14
		public SteamInventoryStateVM <>4__this; //Field offset: 0x18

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
		public <CheckSteamInventoryState>d__7(int <>1__state) { }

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

	private CoroutineHandle _steamInventoryStateUpdateHandle; //Field offset: 0x50
	private bool _hasPendingRequest; //Field offset: 0x54

	public private bool HasPendingRequest
	{
		 get { } //Length: 5
		private set { } //Length: 146
	}

	public SteamInventoryStateVM() { }

	[IteratorStateMachine(typeof(<CheckSteamInventoryState>d__7))]
	private IEnumerator<Single> CheckSteamInventoryState() { }

	public bool get_HasPendingRequest() { }

	public virtual void Initialize() { }

	public virtual void Release() { }

	private void set_HasPendingRequest(bool value) { }

}

