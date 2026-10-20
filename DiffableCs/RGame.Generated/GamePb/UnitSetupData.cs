namespace GamePb;

public sealed class UnitSetupData : IMessage<UnitSetupData>, IMessage, IEquatable<UnitSetupData>, IDeepCloneable<UnitSetupData>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal UnitSetupData <.cctor>b__40_0() { }

	}

	internal enum UnitSetupDataOneofCase
	{
		None = 0,
		Expansion = 1,
		FundSource = 2,
		WorkerLocations = 3,
	}

	private static readonly MessageParser<UnitSetupData> _parser; //Field offset: 0x0
	public const int ExpansionFieldNumber = 1; //Field offset: 0x0
	public const int FundSourceFieldNumber = 2; //Field offset: 0x0
	public const int WorkerLocationsFieldNumber = 3; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private object unitSetupData_; //Field offset: 0x18
	private UnitSetupDataOneofCase unitSetupDataCase_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public ExpansionComponent Expansion
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public FundSourceComponent FundSource
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public static MessageParser<UnitSetupData> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public UnitSetupDataOneofCase UnitSetupDataCase
	{
		 get { } //Length: 4
	}

	[DebuggerNonUserCode]
	public WorkerLocationsComponent WorkerLocations
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	private static UnitSetupData() { }

	[DebuggerNonUserCode]
	public UnitSetupData() { }

	[DebuggerNonUserCode]
	public UnitSetupData(UnitSetupData other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public void ClearUnitSetupData() { }

	[DebuggerNonUserCode]
	public override UnitSetupData Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(UnitSetupData other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public ExpansionComponent get_Expansion() { }

	public FundSourceComponent get_FundSource() { }

	public static MessageParser<UnitSetupData> get_Parser() { }

	public UnitSetupDataOneofCase get_UnitSetupDataCase() { }

	public WorkerLocationsComponent get_WorkerLocations() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(UnitSetupData other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_Expansion(ExpansionComponent value) { }

	public void set_FundSource(FundSourceComponent value) { }

	public void set_WorkerLocations(WorkerLocationsComponent value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

