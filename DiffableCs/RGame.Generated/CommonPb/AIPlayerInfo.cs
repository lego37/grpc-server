namespace CommonPb;

public sealed class AIPlayerInfo : IMessage<AIPlayerInfo>, IMessage, IEquatable<AIPlayerInfo>, IDeepCloneable<AIPlayerInfo>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal AIPlayerInfo <.cctor>b__52_0() { }

	}

	private static readonly MessageParser<AIPlayerInfo> _parser; //Field offset: 0x0
	public const int AiProfileIdFieldNumber = 1; //Field offset: 0x0
	public const int IsLosingAiFieldNumber = 2; //Field offset: 0x0
	public const int AiReasonFieldNumber = 3; //Field offset: 0x0
	public const int AiMmrFieldNumber = 4; //Field offset: 0x0
	public const int AiVarianceFieldNumber = 5; //Field offset: 0x0
	public const int AiCheatModifierFieldNumber = 6; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private uint aiProfileId_; //Field offset: 0x18
	private bool isLosingAi_; //Field offset: 0x1C
	private int aiReason_; //Field offset: 0x20
	private double aiMmr_; //Field offset: 0x28
	private double aiVariance_; //Field offset: 0x30
	private AICheatModifier aiCheatModifier_; //Field offset: 0x38

	[DebuggerNonUserCode]
	public AICheatModifier AiCheatModifier
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public double AiMmr
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	[DebuggerNonUserCode]
	public uint AiProfileId
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public int AiReason
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public double AiVariance
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public bool IsLosingAi
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageParser<AIPlayerInfo> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static AIPlayerInfo() { }

	[DebuggerNonUserCode]
	public AIPlayerInfo() { }

	[DebuggerNonUserCode]
	public AIPlayerInfo(AIPlayerInfo other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override AIPlayerInfo Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(AIPlayerInfo other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public AICheatModifier get_AiCheatModifier() { }

	public double get_AiMmr() { }

	public uint get_AiProfileId() { }

	public int get_AiReason() { }

	public double get_AiVariance() { }

	public static MessageDescriptor get_Descriptor() { }

	public bool get_IsLosingAi() { }

	public static MessageParser<AIPlayerInfo> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(AIPlayerInfo other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_AiCheatModifier(AICheatModifier value) { }

	public void set_AiMmr(double value) { }

	public void set_AiProfileId(uint value) { }

	public void set_AiReason(int value) { }

	public void set_AiVariance(double value) { }

	public void set_IsLosingAi(bool value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

