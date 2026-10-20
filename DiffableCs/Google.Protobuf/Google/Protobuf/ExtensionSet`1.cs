namespace Google.Protobuf;

public sealed class ExtensionSet
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c<TTarget> <>9; //Field offset: 0x0
		public static Func<IExtensionValue, Boolean> <>9__8_0; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal bool <IsInitialized>b__8_0(IExtensionValue v) { }

	}

	[CompilerGenerated]
	private readonly Dictionary<Int32, IExtensionValue> <ValuesByNumber>k__BackingField; //Field offset: 0x0

	internal Dictionary<Int32, IExtensionValue> ValuesByNumber
	{
		[CompilerGenerated]
		internal get { } //Length: 5
	}

	public ExtensionSet`1() { }

	public int CalculateSize() { }

	public virtual bool Equals(object other) { }

	[CompilerGenerated]
	internal Dictionary<Int32, IExtensionValue> get_ValuesByNumber() { }

	public virtual int GetHashCode() { }

	internal bool IsInitialized() { }

	public void WriteTo(CodedOutputStream stream) { }

	public void WriteTo(ref WriteContext ctx) { }

}

