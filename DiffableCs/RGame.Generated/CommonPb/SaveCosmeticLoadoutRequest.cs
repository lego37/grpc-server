namespace CommonPb;

public sealed class SaveCosmeticLoadoutRequest : IMessage<SaveCosmeticLoadoutRequest>, IMessage, IEquatable<SaveCosmeticLoadoutRequest>, IDeepCloneable<SaveCosmeticLoadoutRequest>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal SaveCosmeticLoadoutRequest <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<SaveCosmeticLoadoutRequest> _parser; //Field offset: 0x0
	public const int PlayerHandleFieldNumber = 1; //Field offset: 0x0
	public const int CosmeticLoadoutFieldNumber = 2; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private PlayerHandle playerHandle_; //Field offset: 0x18
	private CosmeticLoadout cosmeticLoadout_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public CosmeticLoadout CosmeticLoadout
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
	public static MessageParser<SaveCosmeticLoadoutRequest> Parser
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

	private static SaveCosmeticLoadoutRequest() { }

	[DebuggerNonUserCode]
	public SaveCosmeticLoadoutRequest() { }

	[DebuggerNonUserCode]
	public SaveCosmeticLoadoutRequest(SaveCosmeticLoadoutRequest other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override SaveCosmeticLoadoutRequest Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(SaveCosmeticLoadoutRequest other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public CosmeticLoadout get_CosmeticLoadout() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<SaveCosmeticLoadoutRequest> get_Parser() { }

	public PlayerHandle get_PlayerHandle() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(SaveCosmeticLoadoutRequest other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_CosmeticLoadout(CosmeticLoadout value) { }

	public void set_PlayerHandle(PlayerHandle value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

