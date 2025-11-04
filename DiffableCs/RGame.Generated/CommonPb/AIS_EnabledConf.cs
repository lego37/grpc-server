namespace CommonPb;

public sealed class AIS_EnabledConf : IMessage<AIS_EnabledConf>, IMessage, IEquatable<AIS_EnabledConf>, IDeepCloneable<AIS_EnabledConf>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal AIS_EnabledConf <.cctor>b__42_0() { }

	}

	private static readonly MessageParser<AIS_EnabledConf> _parser; //Field offset: 0x0
	public const int TimeLimitFieldNumber = 1; //Field offset: 0x0
	public const int PayLimitFieldNumber = 2; //Field offset: 0x0
	public const int TrackingReportFieldNumber = 3; //Field offset: 0x0
	public const int SocialAuthZFieldNumber = 4; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private bool timeLimit_; //Field offset: 0x18
	private bool payLimit_; //Field offset: 0x19
	private bool trackingReport_; //Field offset: 0x1A
	private bool socialAuthZ_; //Field offset: 0x1B

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<AIS_EnabledConf> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	public bool PayLimit
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public bool SocialAuthZ
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public bool TimeLimit
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public bool TrackingReport
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	private static AIS_EnabledConf() { }

	[DebuggerNonUserCode]
	public AIS_EnabledConf() { }

	[DebuggerNonUserCode]
	public AIS_EnabledConf(AIS_EnabledConf other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override AIS_EnabledConf Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(AIS_EnabledConf other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<AIS_EnabledConf> get_Parser() { }

	public bool get_PayLimit() { }

	public bool get_SocialAuthZ() { }

	public bool get_TimeLimit() { }

	public bool get_TrackingReport() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(AIS_EnabledConf other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_PayLimit(bool value) { }

	public void set_SocialAuthZ(bool value) { }

	public void set_TimeLimit(bool value) { }

	public void set_TrackingReport(bool value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

