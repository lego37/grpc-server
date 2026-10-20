namespace ExternalPb;

public sealed class SteamAuthenticationRequest : IMessage<SteamAuthenticationRequest>, IMessage, IEquatable<SteamAuthenticationRequest>, IDeepCloneable<SteamAuthenticationRequest>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal SteamAuthenticationRequest <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<SteamAuthenticationRequest> _parser; //Field offset: 0x0
	public const int SteamLoginRequestDataFieldNumber = 1; //Field offset: 0x0
	public const int RequireJudgeLoginFieldNumber = 2; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private SteamLoginRequestData steamLoginRequestData_; //Field offset: 0x18
	private bool requireJudgeLogin_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<SteamAuthenticationRequest> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public bool RequireJudgeLogin
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public SteamLoginRequestData SteamLoginRequestData
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	private static SteamAuthenticationRequest() { }

	[DebuggerNonUserCode]
	public SteamAuthenticationRequest() { }

	[DebuggerNonUserCode]
	public SteamAuthenticationRequest(SteamAuthenticationRequest other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override SteamAuthenticationRequest Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(SteamAuthenticationRequest other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<SteamAuthenticationRequest> get_Parser() { }

	public bool get_RequireJudgeLogin() { }

	public SteamLoginRequestData get_SteamLoginRequestData() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(SteamAuthenticationRequest other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_RequireJudgeLogin(bool value) { }

	public void set_SteamLoginRequestData(SteamLoginRequestData value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

