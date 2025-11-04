namespace CommonPb;

public sealed class SteamLoginResponseData : IMessage<SteamLoginResponseData>, IMessage, IEquatable<SteamLoginResponseData>, IDeepCloneable<SteamLoginResponseData>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal SteamLoginResponseData <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<SteamLoginResponseData> _parser; //Field offset: 0x0
	public const int HttpResponseCodeFieldNumber = 2; //Field offset: 0x0
	public const int JudgeLoginDataFieldNumber = 3; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private uint httpResponseCode_; //Field offset: 0x18
	private JudgeLoginData judgeLoginData_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public uint HttpResponseCode
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public JudgeLoginData JudgeLoginData
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageParser<SteamLoginResponseData> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static SteamLoginResponseData() { }

	[DebuggerNonUserCode]
	public SteamLoginResponseData() { }

	[DebuggerNonUserCode]
	public SteamLoginResponseData(SteamLoginResponseData other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override SteamLoginResponseData Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(SteamLoginResponseData other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public uint get_HttpResponseCode() { }

	public JudgeLoginData get_JudgeLoginData() { }

	public static MessageParser<SteamLoginResponseData> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(SteamLoginResponseData other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_HttpResponseCode(uint value) { }

	public void set_JudgeLoginData(JudgeLoginData value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

