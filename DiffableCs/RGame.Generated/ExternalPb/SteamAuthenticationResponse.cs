namespace ExternalPb;

public sealed class SteamAuthenticationResponse : IMessage<SteamAuthenticationResponse>, IMessage, IEquatable<SteamAuthenticationResponse>, IDeepCloneable<SteamAuthenticationResponse>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal SteamAuthenticationResponse <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<SteamAuthenticationResponse> _parser; //Field offset: 0x0
	public const int SteamLoginResponseDataFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private SteamLoginResponseData steamLoginResponseData_; //Field offset: 0x18

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<SteamAuthenticationResponse> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public SteamLoginResponseData SteamLoginResponseData
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	private static SteamAuthenticationResponse() { }

	[DebuggerNonUserCode]
	public SteamAuthenticationResponse() { }

	[DebuggerNonUserCode]
	public SteamAuthenticationResponse(SteamAuthenticationResponse other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override SteamAuthenticationResponse Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(SteamAuthenticationResponse other) { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<SteamAuthenticationResponse> get_Parser() { }

	public SteamLoginResponseData get_SteamLoginResponseData() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(SteamAuthenticationResponse other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_SteamLoginResponseData(SteamLoginResponseData value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

