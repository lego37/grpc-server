namespace GamePb;

public sealed class WorkerLocationsComponent : IMessage<WorkerLocationsComponent>, IMessage, IEquatable<WorkerLocationsComponent>, IDeepCloneable<WorkerLocationsComponent>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal WorkerLocationsComponent <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<WorkerLocationsComponent> _parser; //Field offset: 0x0
	public const int SpawnLocationsFieldNumber = 1; //Field offset: 0x0
	private static readonly FieldCodec<Hardpoint> _repeated_spawnLocations_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private readonly RepeatedField<Hardpoint> spawnLocations_; //Field offset: 0x18

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<WorkerLocationsComponent> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public RepeatedField<Hardpoint> SpawnLocations
	{
		 get { } //Length: 5
	}

	private static WorkerLocationsComponent() { }

	[DebuggerNonUserCode]
	public WorkerLocationsComponent() { }

	[DebuggerNonUserCode]
	public WorkerLocationsComponent(WorkerLocationsComponent other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override WorkerLocationsComponent Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(WorkerLocationsComponent other) { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<WorkerLocationsComponent> get_Parser() { }

	public RepeatedField<Hardpoint> get_SpawnLocations() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(WorkerLocationsComponent other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

