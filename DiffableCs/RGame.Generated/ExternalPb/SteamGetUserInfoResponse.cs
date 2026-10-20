namespace ExternalPb;

public sealed class SteamGetUserInfoResponse : IMessage<SteamGetUserInfoResponse>, IMessage, IEquatable<SteamGetUserInfoResponse>, IDeepCloneable<SteamGetUserInfoResponse>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal SteamGetUserInfoResponse <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<SteamGetUserInfoResponse> _parser; //Field offset: 0x0
	public const int CountryFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private Country country_; //Field offset: 0x18

	[DebuggerNonUserCode]
	public Country Country
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<SteamGetUserInfoResponse> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static SteamGetUserInfoResponse() { }

	[DebuggerNonUserCode]
	public SteamGetUserInfoResponse() { }

	[DebuggerNonUserCode]
	public SteamGetUserInfoResponse(SteamGetUserInfoResponse other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override SteamGetUserInfoResponse Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(SteamGetUserInfoResponse other) { }

	public Country get_Country() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<SteamGetUserInfoResponse> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(SteamGetUserInfoResponse other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_Country(Country value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

