namespace FrontPb;

public sealed class FreeUnitRotationChangedNotification : IMessage<FreeUnitRotationChangedNotification>, IMessage, IEquatable<FreeUnitRotationChangedNotification>, IDeepCloneable<FreeUnitRotationChangedNotification>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal FreeUnitRotationChangedNotification <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<FreeUnitRotationChangedNotification> _parser; //Field offset: 0x0
	public const int FreeUnitRotationFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private FreeUnitRotationConfig freeUnitRotation_; //Field offset: 0x18

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public FreeUnitRotationConfig FreeUnitRotation
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageParser<FreeUnitRotationChangedNotification> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static FreeUnitRotationChangedNotification() { }

	[DebuggerNonUserCode]
	public FreeUnitRotationChangedNotification() { }

	[DebuggerNonUserCode]
	public FreeUnitRotationChangedNotification(FreeUnitRotationChangedNotification other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override FreeUnitRotationChangedNotification Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(FreeUnitRotationChangedNotification other) { }

	public static MessageDescriptor get_Descriptor() { }

	public FreeUnitRotationConfig get_FreeUnitRotation() { }

	public static MessageParser<FreeUnitRotationChangedNotification> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(FreeUnitRotationChangedNotification other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_FreeUnitRotation(FreeUnitRotationConfig value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

