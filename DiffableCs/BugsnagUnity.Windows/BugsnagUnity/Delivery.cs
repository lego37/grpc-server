namespace BugsnagUnity;

internal class Delivery
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass21_0
	{
		public bool shouldDeliver; //Field offset: 0x10
		public Delivery <>4__this; //Field offset: 0x18
		public Byte[] body; //Field offset: 0x20
		public IPayload payload; //Field offset: 0x28
		public bool errorDuringSerialisation; //Field offset: 0x30

		public <>c__DisplayClass21_0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass21_1
	{
		public bool networkCheckDone; //Field offset: 0x10
		public <>c__DisplayClass21_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass21_1() { }

		internal void <PushToServer>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass21_2
	{
		public bool bodyReady; //Field offset: 0x10
		public <>c__DisplayClass21_0 CS$<>8__locals2; //Field offset: 0x18

		public <>c__DisplayClass21_2() { }

		internal void <PushToServer>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass37_0
	{
		public string id; //Field offset: 0x10
		public Delivery <>4__this; //Field offset: 0x18

		public <>c__DisplayClass37_0() { }

		internal bool <ProcessCachedItems>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <DeliverCachedPayloads>d__36 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Delivery <>4__this; //Field offset: 0x20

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
		public <DeliverCachedPayloads>d__36(int <>1__state) { }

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
	private sealed class <ProcessCachedItems>d__37 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Type t; //Field offset: 0x20
		public Delivery <>4__this; //Field offset: 0x28
		private bool <isSession>5__2; //Field offset: 0x30
		private Enumerator<String> <>7__wrap2; //Field offset: 0x38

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
		public <ProcessCachedItems>d__37(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class <PushToServer>d__21 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Delivery <>4__this; //Field offset: 0x20
		public IPayload payload; //Field offset: 0x28
		private <>c__DisplayClass21_1 <>8__1; //Field offset: 0x30
		private <>c__DisplayClass21_0 <>8__2; //Field offset: 0x38
		private <>c__DisplayClass21_2 <>8__3; //Field offset: 0x40
		private UnityWebRequest <req>5__2; //Field offset: 0x48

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
		public <PushToServer>d__21(int <>1__state) { }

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

	private const string STRING_TRUNCATION_MESSAGE = "***{0} CHARS TRUNCATED***"; //Field offset: 0x0
	private const string EVENT_KEY_BREADCRUMB_MESSAGE = "name"; //Field offset: 0x0
	private const string EVENT_KEY_BREADCRUMB_TYPE = "type"; //Field offset: 0x0
	private const string EVENT_KEY_METADATA = "metaData"; //Field offset: 0x0
	private const string EVENT_KEY_BREADCRUMBS = "breadcrumbs"; //Field offset: 0x0
	private const string EVENT_KEY_EVENT = "event"; //Field offset: 0x0
	private const string BREADCRUMB_TRUNCATION_MESSAGE = "Removed, along with {0} older breadcrumbs, to reduce payload size"; //Field offset: 0x0
	private const string EVENT_KEY_BREADCRUMB_METADATA = "metaData"; //Field offset: 0x0
	private const string EVENT_KEY_BREADCRUMB_TIMESTAMP = "timestamp"; //Field offset: 0x0
	private static List<String> _finishedCacheDeliveries; //Field offset: 0x0
	private const int MAX_PAYLOAD_BYTES = 1000000; //Field offset: 0x0
	private Client _client; //Field offset: 0x10
	private Configuration _configuration; //Field offset: 0x18
	private CacheManager _cacheManager; //Field offset: 0x20
	private PayloadManager _payloadManager; //Field offset: 0x28
	[CompilerGenerated]
	private readonly object <_callbackLock>k__BackingField; //Field offset: 0x30
	private bool _cacheDeliveryInProcess; //Field offset: 0x38

	private object _callbackLock
	{
		[CompilerGenerated]
		private get { } //Length: 5
	}

	private static Delivery() { }

	internal Delivery(Client client, Configuration configuration, CacheManager cacheManager, PayloadManager payloadManager) { }

	private bool CachedPayloadProcessed(string id) { }

	public void Deliver(IPayload payload) { }

	[IteratorStateMachine(typeof(<DeliverCachedPayloads>d__36))]
	private IEnumerator DeliverCachedPayloads() { }

	[CompilerGenerated]
	private object get__callbackLock() { }

	private Dictionary<String, Object> GetEventFromPayload(Dictionary<String, Object> payloadAsDictionary) { }

	private string GetTruncationMessage(int numCharactersToRemove) { }

	private string Hash(Byte[] input) { }

	private Byte[] PrepareEventBody(IPayload payload) { }

	private Byte[] PrepareEventBodySimple(IPayload payload) { }

	[IteratorStateMachine(typeof(<ProcessCachedItems>d__37))]
	private IEnumerator ProcessCachedItems(Type t) { }

	[IteratorStateMachine(typeof(<PushToServer>d__21))]
	private IEnumerator PushToServer(IPayload payload) { }

	private bool RemoveAllBreadcrumbs(Dictionary<String, Object> event) { }

	private bool RemoveUserMetadata(Dictionary<String, Object> event) { }

	private Byte[] SerializeObject(object object) { }

	private bool ShouldTruncateString(string stringValue) { }

	public void StartDeliveringCachedPayloads() { }

	private bool TruncateBreadcrumbs(Dictionary<String, Object> event, int bytesToRemove) { }

	private bool TruncateMetadata(Dictionary<String, Object> event) { }

	private string TruncateString(string stringToTruncate, string truncationMessage) { }

	private string TruncateString(string originalValue) { }

	private bool TruncateStringsInDictionary(Dictionary<String, Object> section) { }

}

