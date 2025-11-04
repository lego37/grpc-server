namespace Google.Protobuf.Reflection;

public sealed class CustomOptions
{
	[CompilerGenerated]
	private sealed class <>c__18
	{
		public static readonly <>c__18<T> <>9; //Field offset: 0x0
		public static Func<T, ByteString> <>9__18_0; //Field offset: 0x0
		public static Func<T, ByteString, T> <>9__18_1; //Field offset: 0x0

		private static <>c__18`1() { }

		public <>c__18`1() { }

		internal ByteString <TryGetMessage>b__18_0(T v) { }

		internal T <TryGetMessage>b__18_1(T t, ByteString b) { }

	}

	private static readonly Object[] EmptyParameters; //Field offset: 0x0
	private readonly IDictionary<Int32, IExtensionValue> values; //Field offset: 0x10

	private static CustomOptions() { }

	internal CustomOptions(IDictionary<Int32, IExtensionValue> values) { }

	public bool TryGetBool(int field, out bool value) { }

	public bool TryGetBytes(int field, out ByteString value) { }

	public bool TryGetDouble(int field, out double value) { }

	public bool TryGetFixed32(int field, out uint value) { }

	public bool TryGetFixed64(int field, out ulong value) { }

	public bool TryGetFloat(int field, out float value) { }

	public bool TryGetInt32(int field, out int value) { }

	public bool TryGetInt64(int field, out long value) { }

	public bool TryGetMessage(int field, out T value) { }

	private bool TryGetPrimitiveValue(int field, out T value) { }

	public bool TryGetSFixed32(int field, out int value) { }

	public bool TryGetSFixed64(int field, out long value) { }

	public bool TryGetSInt32(int field, out int value) { }

	public bool TryGetSInt64(int field, out long value) { }

	public bool TryGetString(int field, out string value) { }

	public bool TryGetUInt32(int field, out uint value) { }

	public bool TryGetUInt64(int field, out ulong value) { }

}

