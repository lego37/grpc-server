namespace GamePb;

public sealed class GlobalOutOfCombat : IMessage<GlobalOutOfCombat>, IMessage, IEquatable<GlobalOutOfCombat>, IDeepCloneable<GlobalOutOfCombat>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal GlobalOutOfCombat <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<GlobalOutOfCombat> _parser; //Field offset: 0x0
	public const int ModifierKeysFieldNumber = 1; //Field offset: 0x0
	private static readonly FieldCodec<UInt32> _repeated_modifierKeys_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private readonly RepeatedField<UInt32> modifierKeys_; //Field offset: 0x18

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public RepeatedField<UInt32> ModifierKeys
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageParser<GlobalOutOfCombat> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static GlobalOutOfCombat() { }

	[DebuggerNonUserCode]
	public GlobalOutOfCombat() { }

	[DebuggerNonUserCode]
	public GlobalOutOfCombat(GlobalOutOfCombat other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override GlobalOutOfCombat Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(GlobalOutOfCombat other) { }

	public static MessageDescriptor get_Descriptor() { }

	public RepeatedField<UInt32> get_ModifierKeys() { }

	public static MessageParser<GlobalOutOfCombat> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(GlobalOutOfCombat other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

