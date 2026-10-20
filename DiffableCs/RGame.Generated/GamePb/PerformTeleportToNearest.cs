namespace GamePb;

public sealed class PerformTeleportToNearest : IMessage<PerformTeleportToNearest>, IMessage, IEquatable<PerformTeleportToNearest>, IDeepCloneable<PerformTeleportToNearest>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal PerformTeleportToNearest <.cctor>b__42_0() { }

	}

	private static readonly MessageParser<PerformTeleportToNearest> _parser; //Field offset: 0x0
	public const int FindUnitTypesFieldNumber = 1; //Field offset: 0x0
	public const int ArmyFilterFieldNumber = 2; //Field offset: 0x0
	public const int BiasTowardOriginFieldNumber = 3; //Field offset: 0x0
	public const int PresentationLabelOnTargetFieldNumber = 4; //Field offset: 0x0
	private static readonly FieldCodec<UInt32> _repeated_findUnitTypes_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private readonly RepeatedField<UInt32> findUnitTypes_; //Field offset: 0x18
	private uint armyFilter_; //Field offset: 0x20
	private long biasTowardOrigin_; //Field offset: 0x28
	private uint presentationLabelOnTarget_; //Field offset: 0x30

	[DebuggerNonUserCode]
	public uint ArmyFilter
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public long BiasTowardOrigin
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public RepeatedField<UInt32> FindUnitTypes
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageParser<PerformTeleportToNearest> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public uint PresentationLabelOnTarget
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	private static PerformTeleportToNearest() { }

	[DebuggerNonUserCode]
	public PerformTeleportToNearest() { }

	[DebuggerNonUserCode]
	public PerformTeleportToNearest(PerformTeleportToNearest other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override PerformTeleportToNearest Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(PerformTeleportToNearest other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public uint get_ArmyFilter() { }

	public long get_BiasTowardOrigin() { }

	public static MessageDescriptor get_Descriptor() { }

	public RepeatedField<UInt32> get_FindUnitTypes() { }

	public static MessageParser<PerformTeleportToNearest> get_Parser() { }

	public uint get_PresentationLabelOnTarget() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(PerformTeleportToNearest other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_ArmyFilter(uint value) { }

	public void set_BiasTowardOrigin(long value) { }

	public void set_PresentationLabelOnTarget(uint value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

