namespace CommonPb;

public sealed class ReconcileProgressionResponse : IMessage<ReconcileProgressionResponse>, IMessage, IEquatable<ReconcileProgressionResponse>, IDeepCloneable<ReconcileProgressionResponse>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ReconcileProgressionResponse <.cctor>b__37_0() { }

	}

	private static readonly MessageParser<ReconcileProgressionResponse> _parser; //Field offset: 0x0
	public const int PlayerProgressionFieldNumber = 1; //Field offset: 0x0
	public const int NewRewardsFieldNumber = 2; //Field offset: 0x0
	public const int FeatureFlagsFieldNumber = 3; //Field offset: 0x0
	private static readonly FieldCodec<GrantedNewReward> _repeated_newRewards_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private PlayerProgression playerProgression_; //Field offset: 0x18
	private readonly RepeatedField<GrantedNewReward> newRewards_; //Field offset: 0x20
	private ulong featureFlags_; //Field offset: 0x28

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public ulong FeatureFlags
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public RepeatedField<GrantedNewReward> NewRewards
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageParser<ReconcileProgressionResponse> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public PlayerProgression PlayerProgression
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	private static ReconcileProgressionResponse() { }

	[DebuggerNonUserCode]
	public ReconcileProgressionResponse() { }

	[DebuggerNonUserCode]
	public ReconcileProgressionResponse(ReconcileProgressionResponse other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override ReconcileProgressionResponse Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(ReconcileProgressionResponse other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public ulong get_FeatureFlags() { }

	public RepeatedField<GrantedNewReward> get_NewRewards() { }

	public static MessageParser<ReconcileProgressionResponse> get_Parser() { }

	public PlayerProgression get_PlayerProgression() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(ReconcileProgressionResponse other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_FeatureFlags(ulong value) { }

	public void set_PlayerProgression(PlayerProgression value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

