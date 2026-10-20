namespace FrontPb;

public sealed class UpdateCosmetics : IMessage<UpdateCosmetics>, IMessage, IEquatable<UpdateCosmetics>, IDeepCloneable<UpdateCosmetics>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal UpdateCosmetics <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<UpdateCosmetics> _parser; //Field offset: 0x0
	public const int BannerIdFieldNumber = 1; //Field offset: 0x0
	public const int PortraitIdFieldNumber = 2; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private uint bannerId_; //Field offset: 0x18
	private uint portraitId_; //Field offset: 0x1C

	[DebuggerNonUserCode]
	public uint BannerId
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<UpdateCosmetics> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public uint PortraitId
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	private static UpdateCosmetics() { }

	[DebuggerNonUserCode]
	public UpdateCosmetics() { }

	[DebuggerNonUserCode]
	public UpdateCosmetics(UpdateCosmetics other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override UpdateCosmetics Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(UpdateCosmetics other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public uint get_BannerId() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<UpdateCosmetics> get_Parser() { }

	public uint get_PortraitId() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(UpdateCosmetics other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_BannerId(uint value) { }

	public void set_PortraitId(uint value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

