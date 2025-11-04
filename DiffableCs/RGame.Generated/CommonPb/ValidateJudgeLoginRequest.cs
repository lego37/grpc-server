namespace CommonPb;

public sealed class ValidateJudgeLoginRequest : IMessage<ValidateJudgeLoginRequest>, IMessage, IEquatable<ValidateJudgeLoginRequest>, IDeepCloneable<ValidateJudgeLoginRequest>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ValidateJudgeLoginRequest <.cctor>b__37_0() { }

	}

	private static readonly MessageParser<ValidateJudgeLoginRequest> _parser; //Field offset: 0x0
	public const int PlayerHandleFieldNumber = 1; //Field offset: 0x0
	public const int CountryFieldNumber = 2; //Field offset: 0x0
	public const int LocaleFieldNumber = 3; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private PlayerHandle playerHandle_; //Field offset: 0x18
	private Country country_; //Field offset: 0x20
	private string locale_; //Field offset: 0x28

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
	public string Locale
	{
		 get { } //Length: 5
		 set { } //Length: 246
	}

	[DebuggerNonUserCode]
	public static MessageParser<ValidateJudgeLoginRequest> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public PlayerHandle PlayerHandle
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	private static ValidateJudgeLoginRequest() { }

	[DebuggerNonUserCode]
	public ValidateJudgeLoginRequest() { }

	[DebuggerNonUserCode]
	public ValidateJudgeLoginRequest(ValidateJudgeLoginRequest other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override ValidateJudgeLoginRequest Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(ValidateJudgeLoginRequest other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public Country get_Country() { }

	public static MessageDescriptor get_Descriptor() { }

	public string get_Locale() { }

	public static MessageParser<ValidateJudgeLoginRequest> get_Parser() { }

	public PlayerHandle get_PlayerHandle() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(ValidateJudgeLoginRequest other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_Country(Country value) { }

	public void set_Locale(string value) { }

	public void set_PlayerHandle(PlayerHandle value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

