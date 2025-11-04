namespace Steamworks.Ugc;

public struct ResultPage : IDisposable
{
	[CompilerGenerated]
	private sealed class <get_Entries>d__10 : IEnumerable<Item>, IEnumerable, IEnumerator<Item>, IDisposable, IEnumerator
	{
		private int <>1__state; //Field offset: 0x10
		private Item <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x150
		public ResultPage <>4__this; //Field offset: 0x158
		public ResultPage <>3__<>4__this; //Field offset: 0x170
		private SteamUGCDetails_t <details>5__2; //Field offset: 0x188
		private uint <i>5__3; //Field offset: 0x210

		private override Item System.Collections.Generic.IEnumerator<Steamworks.Ugc.Item>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 144
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 203
		}

		[DebuggerHidden]
		public <get_Entries>d__10(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Item> System.Collections.Generic.IEnumerable<Steamworks.Ugc.Item>.GetEnumerator() { }

		[DebuggerHidden]
		private override Item System.Collections.Generic.IEnumerator<Steamworks.Ugc.Item>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	internal UGCQueryHandle_t Handle; //Field offset: 0x0
	public int ResultCount; //Field offset: 0x8
	public int TotalCount; //Field offset: 0xC
	public bool CachedData; //Field offset: 0x10
	internal bool ReturnsKeyValueTags; //Field offset: 0x11
	internal bool ReturnsDefaultStats; //Field offset: 0x12
	internal bool ReturnsMetadata; //Field offset: 0x13
	internal bool ReturnsChildren; //Field offset: 0x14
	internal bool ReturnsAdditionalPreviews; //Field offset: 0x15

	public IEnumerable<Item> Entries
	{
		[IteratorStateMachine(typeof(<get_Entries>d__10))]
		 get { } //Length: 118
	}

	public override void Dispose() { }

	[IteratorStateMachine(typeof(<get_Entries>d__10))]
	public IEnumerable<Item> get_Entries() { }

	private ulong GetStat(uint index, ItemStatistic stat) { }

}

