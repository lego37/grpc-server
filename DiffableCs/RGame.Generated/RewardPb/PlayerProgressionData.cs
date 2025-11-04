namespace RewardPb;

public sealed class PlayerProgressionData : IMessage<PlayerProgressionData>, IMessage, IEquatable<PlayerProgressionData>, IDeepCloneable<PlayerProgressionData>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal PlayerProgressionData <.cctor>b__47_0() { }

	}

	private static readonly MessageParser<PlayerProgressionData> _parser; //Field offset: 0x0
	public const int PlayerHandleFieldNumber = 1; //Field offset: 0x0
	public const int PlayerProgressionFieldNumber = 2; //Field offset: 0x0
	public const int NewRewardsFieldNumber = 3; //Field offset: 0x0
	public const int FeatureFlagsFieldNumber = 4; //Field offset: 0x0
	public const int PlayerSpecificErrorFieldNumber = 5; //Field offset: 0x0
	private static readonly FieldCodec<GrantedNewReward> _repeated_newRewards_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private PlayerGameHandle playerHandle_; //Field offset: 0x18
	private PlayerProgression playerProgression_; //Field offset: 0x20
	private readonly RepeatedField<GrantedNewReward> newRewards_; //Field offset: 0x28
	private ulong featureFlags_; //Field offset: 0x30
	private Error playerSpecificError_; //Field offset: 0x38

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
	public static MessageParser<PlayerProgressionData> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public PlayerGameHandle PlayerHandle
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public PlayerProgression PlayerProgression
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public Error PlayerSpecificError
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	private static PlayerProgressionData() { }

	[DebuggerNonUserCode]
	public PlayerProgressionData() { }

	[DebuggerNonUserCode]
	public PlayerProgressionData(PlayerProgressionData other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override PlayerProgressionData Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(PlayerProgressionData other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public ulong get_FeatureFlags() { }

	public RepeatedField<GrantedNewReward> get_NewRewards() { }

	public static MessageParser<PlayerProgressionData> get_Parser() { }

	public PlayerGameHandle get_PlayerHandle() { }

	public PlayerProgression get_PlayerProgression() { }

	public Error get_PlayerSpecificError() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(PlayerProgressionData other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_FeatureFlags(ulong value) { }

	public void set_PlayerHandle(PlayerGameHandle value) { }

	public void set_PlayerProgression(PlayerProgression value) { }

	public void set_PlayerSpecificError(Error value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

