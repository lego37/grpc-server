namespace FrontPb;

public sealed class SteamLoginRequest : IMessage<SteamLoginRequest>, IMessage, IEquatable<SteamLoginRequest>, IDeepCloneable<SteamLoginRequest>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal SteamLoginRequest <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<SteamLoginRequest> _parser; //Field offset: 0x0
	public const int SteamLoginRequestDataFieldNumber = 1; //Field offset: 0x0
	public const int DevLoginDataFieldNumber = 2; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private SteamLoginRequestData steamLoginRequestData_; //Field offset: 0x18
	private DevLoginData devLoginData_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public DevLoginData DevLoginData
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageParser<SteamLoginRequest> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public SteamLoginRequestData SteamLoginRequestData
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	private static SteamLoginRequest() { }

	[DebuggerNonUserCode]
	public SteamLoginRequest() { }

	[DebuggerNonUserCode]
	public SteamLoginRequest(SteamLoginRequest other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override SteamLoginRequest Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(SteamLoginRequest other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public DevLoginData get_DevLoginData() { }

	public static MessageParser<SteamLoginRequest> get_Parser() { }

	public SteamLoginRequestData get_SteamLoginRequestData() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(SteamLoginRequest other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_DevLoginData(DevLoginData value) { }

	public void set_SteamLoginRequestData(SteamLoginRequestData value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

