namespace GamePb;

public sealed class DespawnAbility : IMessage<DespawnAbility>, IMessage, IEquatable<DespawnAbility>, IDeepCloneable<DespawnAbility>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal DespawnAbility <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<DespawnAbility> _parser; //Field offset: 0x0
	public const int TimeToDespawnFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private long timeToDespawn_; //Field offset: 0x18

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<DespawnAbility> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public long TimeToDespawn
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	private static DespawnAbility() { }

	[DebuggerNonUserCode]
	public DespawnAbility() { }

	[DebuggerNonUserCode]
	public DespawnAbility(DespawnAbility other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override DespawnAbility Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(DespawnAbility other) { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<DespawnAbility> get_Parser() { }

	public long get_TimeToDespawn() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(DespawnAbility other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_TimeToDespawn(long value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

