namespace CommonPb;

public sealed class VersionConfig : IMessage<VersionConfig>, IMessage, IEquatable<VersionConfig>, IDeepCloneable<VersionConfig>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal VersionConfig <.cctor>b__37_0() { }

	}

	private static readonly MessageParser<VersionConfig> _parser; //Field offset: 0x0
	public const int MajorFieldNumber = 1; //Field offset: 0x0
	public const int MinorFieldNumber = 2; //Field offset: 0x0
	public const int PatchFieldNumber = 3; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private int major_; //Field offset: 0x18
	private int minor_; //Field offset: 0x1C
	private int patch_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 177
	}

	[DebuggerNonUserCode]
	public int Major
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public int Minor
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageParser<VersionConfig> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	public int Patch
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 231
	}

	private static VersionConfig() { }

	[DebuggerNonUserCode]
	public VersionConfig() { }

	[DebuggerNonUserCode]
	public VersionConfig(VersionConfig other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override VersionConfig Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(VersionConfig other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public int get_Major() { }

	public int get_Minor() { }

	public static MessageParser<VersionConfig> get_Parser() { }

	public int get_Patch() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(VersionConfig other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_Major(int value) { }

	public void set_Minor(int value) { }

	public void set_Patch(int value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

