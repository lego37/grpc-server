namespace GamePb;

public sealed class UpgradeTechBuilding : IMessage<UpgradeTechBuilding>, IMessage, IEquatable<UpgradeTechBuilding>, IDeepCloneable<UpgradeTechBuilding>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal UpgradeTechBuilding <.cctor>b__37_0() { }

	}

	private static readonly MessageParser<UpgradeTechBuilding> _parser; //Field offset: 0x0
	public const int TechBuildingFieldNumber = 1; //Field offset: 0x0
	public const int ResearchTimeMsFieldNumber = 2; //Field offset: 0x0
	public const int TechTierFieldNumber = 3; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private uint techBuilding_; //Field offset: 0x18
	private long researchTimeMs_; //Field offset: 0x20
	private uint techTier_; //Field offset: 0x28

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<UpgradeTechBuilding> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public long ResearchTimeMs
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public uint TechBuilding
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public uint TechTier
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	private static UpgradeTechBuilding() { }

	[DebuggerNonUserCode]
	public UpgradeTechBuilding() { }

	[DebuggerNonUserCode]
	public UpgradeTechBuilding(UpgradeTechBuilding other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override UpgradeTechBuilding Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(UpgradeTechBuilding other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<UpgradeTechBuilding> get_Parser() { }

	public long get_ResearchTimeMs() { }

	public uint get_TechBuilding() { }

	public uint get_TechTier() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(UpgradeTechBuilding other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_ResearchTimeMs(long value) { }

	public void set_TechBuilding(uint value) { }

	public void set_TechTier(uint value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

