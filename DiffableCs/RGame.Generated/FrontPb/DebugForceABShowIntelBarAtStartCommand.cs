namespace FrontPb;

public sealed class DebugForceABShowIntelBarAtStartCommand : IMessage<DebugForceABShowIntelBarAtStartCommand>, IMessage, IEquatable<DebugForceABShowIntelBarAtStartCommand>, IDeepCloneable<DebugForceABShowIntelBarAtStartCommand>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal DebugForceABShowIntelBarAtStartCommand <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<DebugForceABShowIntelBarAtStartCommand> _parser; //Field offset: 0x0
	public const int ShowIntelBarFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private bool showIntelBar_; //Field offset: 0x18

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<DebugForceABShowIntelBarAtStartCommand> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public bool ShowIntelBar
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	private static DebugForceABShowIntelBarAtStartCommand() { }

	[DebuggerNonUserCode]
	public DebugForceABShowIntelBarAtStartCommand() { }

	[DebuggerNonUserCode]
	public DebugForceABShowIntelBarAtStartCommand(DebugForceABShowIntelBarAtStartCommand other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override DebugForceABShowIntelBarAtStartCommand Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(DebugForceABShowIntelBarAtStartCommand other) { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<DebugForceABShowIntelBarAtStartCommand> get_Parser() { }

	public bool get_ShowIntelBar() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(DebugForceABShowIntelBarAtStartCommand other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_ShowIntelBar(bool value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

