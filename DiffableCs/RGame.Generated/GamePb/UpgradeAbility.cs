namespace GamePb;

public sealed class UpgradeAbility : IMessage<UpgradeAbility>, IMessage, IEquatable<UpgradeAbility>, IDeepCloneable<UpgradeAbility>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal UpgradeAbility <.cctor>b__32_0() { }

	}

	internal enum UpgradeOneofCase
	{
		None = 0,
		UpgradeTechBuilding = 1,
	}

	private static readonly MessageParser<UpgradeAbility> _parser; //Field offset: 0x0
	public const int UpgradeTechBuildingFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private object upgrade_; //Field offset: 0x18
	private UpgradeOneofCase upgradeCase_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<UpgradeAbility> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public UpgradeOneofCase UpgradeCase
	{
		 get { } //Length: 4
	}

	[DebuggerNonUserCode]
	public UpgradeTechBuilding UpgradeTechBuilding
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	private static UpgradeAbility() { }

	[DebuggerNonUserCode]
	public UpgradeAbility() { }

	[DebuggerNonUserCode]
	public UpgradeAbility(UpgradeAbility other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public void ClearUpgrade() { }

	[DebuggerNonUserCode]
	public override UpgradeAbility Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(UpgradeAbility other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<UpgradeAbility> get_Parser() { }

	public UpgradeOneofCase get_UpgradeCase() { }

	public UpgradeTechBuilding get_UpgradeTechBuilding() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(UpgradeAbility other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_UpgradeTechBuilding(UpgradeTechBuilding value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

