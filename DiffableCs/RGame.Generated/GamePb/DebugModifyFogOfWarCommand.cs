namespace GamePb;

public sealed class DebugModifyFogOfWarCommand : IMessage<DebugModifyFogOfWarCommand>, IMessage, IEquatable<DebugModifyFogOfWarCommand>, IDeepCloneable<DebugModifyFogOfWarCommand>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal DebugModifyFogOfWarCommand <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<DebugModifyFogOfWarCommand> _parser; //Field offset: 0x0
	public const int EnableFogOfWarFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private bool enableFogOfWar_; //Field offset: 0x18

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public bool EnableFogOfWar
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageParser<DebugModifyFogOfWarCommand> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static DebugModifyFogOfWarCommand() { }

	[DebuggerNonUserCode]
	public DebugModifyFogOfWarCommand() { }

	[DebuggerNonUserCode]
	public DebugModifyFogOfWarCommand(DebugModifyFogOfWarCommand other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override DebugModifyFogOfWarCommand Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(DebugModifyFogOfWarCommand other) { }

	public static MessageDescriptor get_Descriptor() { }

	public bool get_EnableFogOfWar() { }

	public static MessageParser<DebugModifyFogOfWarCommand> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(DebugModifyFogOfWarCommand other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_EnableFogOfWar(bool value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

