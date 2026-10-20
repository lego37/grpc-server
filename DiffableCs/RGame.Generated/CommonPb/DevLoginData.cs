namespace CommonPb;

public sealed class DevLoginData : IMessage<DevLoginData>, IMessage, IEquatable<DevLoginData>, IDeepCloneable<DevLoginData>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal DevLoginData <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<DevLoginData> _parser; //Field offset: 0x0
	public const int DeleteAccountBeforeLoginFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private bool deleteAccountBeforeLogin_; //Field offset: 0x18

	[DebuggerNonUserCode]
	public bool DeleteAccountBeforeLogin
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<DevLoginData> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static DevLoginData() { }

	[DebuggerNonUserCode]
	public DevLoginData() { }

	[DebuggerNonUserCode]
	public DevLoginData(DevLoginData other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override DevLoginData Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(DevLoginData other) { }

	public bool get_DeleteAccountBeforeLogin() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<DevLoginData> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(DevLoginData other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_DeleteAccountBeforeLogin(bool value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

