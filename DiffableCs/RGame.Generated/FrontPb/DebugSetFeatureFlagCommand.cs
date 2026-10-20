namespace FrontPb;

public sealed class DebugSetFeatureFlagCommand : IMessage<DebugSetFeatureFlagCommand>, IMessage, IEquatable<DebugSetFeatureFlagCommand>, IDeepCloneable<DebugSetFeatureFlagCommand>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal DebugSetFeatureFlagCommand <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<DebugSetFeatureFlagCommand> _parser; //Field offset: 0x0
	public const int FeatureFlagFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private FeatureUnlockBit featureFlag_; //Field offset: 0x18

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public FeatureUnlockBit FeatureFlag
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageParser<DebugSetFeatureFlagCommand> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static DebugSetFeatureFlagCommand() { }

	[DebuggerNonUserCode]
	public DebugSetFeatureFlagCommand() { }

	[DebuggerNonUserCode]
	public DebugSetFeatureFlagCommand(DebugSetFeatureFlagCommand other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override DebugSetFeatureFlagCommand Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(DebugSetFeatureFlagCommand other) { }

	public static MessageDescriptor get_Descriptor() { }

	public FeatureUnlockBit get_FeatureFlag() { }

	public static MessageParser<DebugSetFeatureFlagCommand> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(DebugSetFeatureFlagCommand other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_FeatureFlag(FeatureUnlockBit value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

