namespace FrontPb;

public sealed class TutorialPartCompleteNotification : IMessage<TutorialPartCompleteNotification>, IMessage, IEquatable<TutorialPartCompleteNotification>, IDeepCloneable<TutorialPartCompleteNotification>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal TutorialPartCompleteNotification <.cctor>b__36_0() { }

	}

	internal enum TutorialPartOneofCase
	{
		None = 0,
		Tutorial01Complete = 10,
		Tutorial02Complete = 11,
	}

	private static readonly MessageParser<TutorialPartCompleteNotification> _parser; //Field offset: 0x0
	public const int Tutorial01CompleteFieldNumber = 10; //Field offset: 0x0
	public const int Tutorial02CompleteFieldNumber = 11; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private object tutorialPart_; //Field offset: 0x18
	private TutorialPartOneofCase tutorialPartCase_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<TutorialPartCompleteNotification> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public Tutorial01Complete Tutorial01Complete
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public Tutorial02Complete Tutorial02Complete
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public TutorialPartOneofCase TutorialPartCase
	{
		 get { } //Length: 4
	}

	private static TutorialPartCompleteNotification() { }

	[DebuggerNonUserCode]
	public TutorialPartCompleteNotification(TutorialPartCompleteNotification other) { }

	[DebuggerNonUserCode]
	public TutorialPartCompleteNotification() { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public void ClearTutorialPart() { }

	[DebuggerNonUserCode]
	public override TutorialPartCompleteNotification Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(TutorialPartCompleteNotification other) { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<TutorialPartCompleteNotification> get_Parser() { }

	public Tutorial01Complete get_Tutorial01Complete() { }

	public Tutorial02Complete get_Tutorial02Complete() { }

	public TutorialPartOneofCase get_TutorialPartCase() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(TutorialPartCompleteNotification other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_Tutorial01Complete(Tutorial01Complete value) { }

	public void set_Tutorial02Complete(Tutorial02Complete value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

