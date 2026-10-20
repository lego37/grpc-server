namespace AccountPb;

public sealed class StartSessionResponse : IMessage<StartSessionResponse>, IMessage, IEquatable<StartSessionResponse>, IDeepCloneable<StartSessionResponse>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal StartSessionResponse <.cctor>b__37_0() { }

	}

	private static readonly MessageParser<StartSessionResponse> _parser; //Field offset: 0x0
	public const int LoginSuccessfulFieldNumber = 1; //Field offset: 0x0
	public const int ProfileDataFieldNumber = 2; //Field offset: 0x0
	public const int AccountCreatedFieldNumber = 3; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private bool loginSuccessful_; //Field offset: 0x18
	private ProfileData profileData_; //Field offset: 0x20
	private bool accountCreated_; //Field offset: 0x28

	[DebuggerNonUserCode]
	public bool AccountCreated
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
	public bool LoginSuccessful
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageParser<StartSessionResponse> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public ProfileData ProfileData
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	private static StartSessionResponse() { }

	[DebuggerNonUserCode]
	public StartSessionResponse() { }

	[DebuggerNonUserCode]
	public StartSessionResponse(StartSessionResponse other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override StartSessionResponse Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(StartSessionResponse other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public bool get_AccountCreated() { }

	public static MessageDescriptor get_Descriptor() { }

	public bool get_LoginSuccessful() { }

	public static MessageParser<StartSessionResponse> get_Parser() { }

	public ProfileData get_ProfileData() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(StartSessionResponse other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_AccountCreated(bool value) { }

	public void set_LoginSuccessful(bool value) { }

	public void set_ProfileData(ProfileData value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

