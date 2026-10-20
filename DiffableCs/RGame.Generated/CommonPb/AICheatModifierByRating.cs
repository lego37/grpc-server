namespace CommonPb;

public sealed class AICheatModifierByRating : IMessage<AICheatModifierByRating>, IMessage, IEquatable<AICheatModifierByRating>, IDeepCloneable<AICheatModifierByRating>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal AICheatModifierByRating <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<AICheatModifierByRating> _parser; //Field offset: 0x0
	public const int RatingFieldNumber = 1; //Field offset: 0x0
	public const int CheatModifierFieldNumber = 2; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private AIRating rating_; //Field offset: 0x18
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
	public static MessageParser<AICheatModifierByRating> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public AIRating Rating
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	private static AICheatModifierByRating() { }

	[DebuggerNonUserCode]
	public AICheatModifierByRating() { }

	[DebuggerNonUserCode]
	public AICheatModifierByRating(AICheatModifierByRating other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override AICheatModifierByRating Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(AICheatModifierByRating other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public AICheatModifier get_CheatModifier() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<AICheatModifierByRating> get_Parser() { }

	public AIRating get_Rating() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(AICheatModifierByRating other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_CheatModifier(AICheatModifier value) { }

	public void set_Rating(AIRating value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

