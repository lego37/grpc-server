namespace FrontPb;

public sealed class SaveProfileNotification : IMessage<SaveProfileNotification>, IMessage, IEquatable<SaveProfileNotification>, IDeepCloneable<SaveProfileNotification>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal SaveProfileNotification <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<SaveProfileNotification> _parser; //Field offset: 0x0
	public const int SaveOkFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private bool saveOk_; //Field offset: 0x18

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<SaveProfileNotification> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public bool SaveOk
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	private static SaveProfileNotification() { }

	[DebuggerNonUserCode]
	public SaveProfileNotification() { }

	[DebuggerNonUserCode]
	public SaveProfileNotification(SaveProfileNotification other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override SaveProfileNotification Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(SaveProfileNotification other) { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<SaveProfileNotification> get_Parser() { }

	public bool get_SaveOk() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(SaveProfileNotification other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_SaveOk(bool value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

