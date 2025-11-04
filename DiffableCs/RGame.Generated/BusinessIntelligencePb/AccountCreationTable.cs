namespace BusinessIntelligencePb;

public sealed class AccountCreationTable : IMessage<AccountCreationTable>, IMessage, IEquatable<AccountCreationTable>, IDeepCloneable<AccountCreationTable>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal AccountCreationTable <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<AccountCreationTable> _parser; //Field offset: 0x0
	public const int SPlayerNameFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private string sPlayerName_; //Field offset: 0x18

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 177
	}

	[DebuggerNonUserCode]
	public static MessageParser<AccountCreationTable> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 231
	}

	[DebuggerNonUserCode]
	public string SPlayerName
	{
		 get { } //Length: 5
		 set { } //Length: 246
	}

	private static AccountCreationTable() { }

	[DebuggerNonUserCode]
	public AccountCreationTable() { }

	[DebuggerNonUserCode]
	public AccountCreationTable(AccountCreationTable other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override AccountCreationTable Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(AccountCreationTable other) { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<AccountCreationTable> get_Parser() { }

	public string get_SPlayerName() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(AccountCreationTable other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_SPlayerName(string value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

