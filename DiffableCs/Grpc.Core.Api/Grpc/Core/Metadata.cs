namespace Grpc.Core;

[DefaultMember("Item")]
public sealed class Metadata : IList<Entry>, ICollection<Entry>, IEnumerable<Entry>, IEnumerable
{
	[CompilerGenerated]
	private sealed class <GetAll>d__11 : IEnumerable<Entry>, IEnumerable, IEnumerator<Entry>, IDisposable, IEnumerator
	{
		private int <>1__state; //Field offset: 0x10
		private Entry <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public Metadata <>4__this; //Field offset: 0x28
		private string key; //Field offset: 0x30
		public string <>3__key; //Field offset: 0x38
		private int <i>5__2; //Field offset: 0x40

		private override Entry System.Collections.Generic.IEnumerator<Grpc.Core.Metadata.Entry>.Current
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
		public <GetAll>d__11(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Entry> System.Collections.Generic.IEnumerable<Grpc.Core.Metadata.Entry>.GetEnumerator() { }

		[DebuggerHidden]
		private override Entry System.Collections.Generic.IEnumerator<Grpc.Core.Metadata.Entry>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	internal class Entry
	{
		private static readonly Byte[] EmptyByteArray; //Field offset: 0x0
		private readonly string key; //Field offset: 0x10
		private readonly string value; //Field offset: 0x18
		private readonly Byte[] valueBytes; //Field offset: 0x20

		public bool IsBinary
		{
			 get { } //Length: 9
		}

		public string Key
		{
			 get { } //Length: 5
		}

		public string Value
		{
			 get { } //Length: 134
		}

		public Byte[] ValueBytes
		{
			 get { } //Length: 229
		}

		private static Entry() { }

		private Entry(string key, string value, Byte[] valueBytes) { }

		public Entry(string key, Byte[] valueBytes) { }

		public Entry(string key, string value) { }

		internal static Entry CreateUnsafe(string key, IntPtr source, int length) { }

		public bool get_IsBinary() { }

		public string get_Key() { }

		public string get_Value() { }

		public Byte[] get_ValueBytes() { }

		internal Byte[] GetSerializedValueUnsafe() { }

		private static bool HasBinaryHeaderSuffix(string key) { }

		private static bool IsValidKey(string input, out bool isLowercase) { }

		private static string NormalizeKey(string key) { }

		public virtual string ToString() { }

	}

	public const string BinaryHeaderSuffix = "-bin"; //Field offset: 0x0
	public static readonly Metadata Empty; //Field offset: 0x0
	internal const string CompressionRequestAlgorithmMetadataKey = "grpc-internal-encoding-request"; //Field offset: 0x0
	private static readonly Encoding EncodingASCII; //Field offset: 0x8
	private readonly List<Entry> entries; //Field offset: 0x10
	private bool readOnly; //Field offset: 0x18

	public override int Count
	{
		 get { } //Length: 65
	}

	public override bool IsReadOnly
	{
		 get { } //Length: 5
	}

	public override Entry Item
	{
		 get { } //Length: 112
		 set { } //Length: 217
	}

	private static Metadata() { }

	public Metadata() { }

	public void Add(string key, string value) { }

	public void Add(string key, Byte[] valueBytes) { }

	public override void Add(Entry item) { }

	private void CheckWriteable() { }

	public override void Clear() { }

	public override bool Contains(Entry item) { }

	public override void CopyTo(Entry[] array, int arrayIndex) { }

	internal Metadata Freeze() { }

	public Entry Get(string key) { }

	public override int get_Count() { }

	public override bool get_IsReadOnly() { }

	public override Entry get_Item(int index) { }

	[IteratorStateMachine(typeof(<GetAll>d__11))]
	public IEnumerable<Entry> GetAll(string key) { }

	public override IEnumerator<Entry> GetEnumerator() { }

	public string GetValue(string key) { }

	public Byte[] GetValueBytes(string key) { }

	public override int IndexOf(Entry item) { }

	public override void Insert(int index, Entry item) { }

	public override bool Remove(Entry item) { }

	public override void RemoveAt(int index) { }

	public override void set_Item(int index, Entry value) { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

