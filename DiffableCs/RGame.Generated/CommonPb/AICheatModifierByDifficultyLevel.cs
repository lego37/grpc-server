namespace CommonPb;

public sealed class AICheatModifierByDifficultyLevel : IMessage<AICheatModifierByDifficultyLevel>, IMessage, IEquatable<AICheatModifierByDifficultyLevel>, IDeepCloneable<AICheatModifierByDifficultyLevel>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal AICheatModifierByDifficultyLevel <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<AICheatModifierByDifficultyLevel> _parser; //Field offset: 0x0
	public const int DifficultyLevelFieldNumber = 1; //Field offset: 0x0
	public const int CheatModifierFieldNumber = 3; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private int difficultyLevel_; //Field offset: 0x18
	private AICheatModifier cheatModifier_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public AICheatModifier CheatModifier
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
	public int DifficultyLevel
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageParser<AICheatModifierByDifficultyLevel> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static AICheatModifierByDifficultyLevel() { }

	[DebuggerNonUserCode]
	public AICheatModifierByDifficultyLevel() { }

	[DebuggerNonUserCode]
	public AICheatModifierByDifficultyLevel(AICheatModifierByDifficultyLevel other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override AICheatModifierByDifficultyLevel Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(AICheatModifierByDifficultyLevel other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public AICheatModifier get_CheatModifier() { }

	public static MessageDescriptor get_Descriptor() { }

	public int get_DifficultyLevel() { }

	public static MessageParser<AICheatModifierByDifficultyLevel> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(AICheatModifierByDifficultyLevel other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_CheatModifier(AICheatModifier value) { }

	public void set_DifficultyLevel(int value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

