namespace GamePb;

public sealed class ContinuesAreaDamageAbility : IMessage<ContinuesAreaDamageAbility>, IMessage, IEquatable<ContinuesAreaDamageAbility>, IDeepCloneable<ContinuesAreaDamageAbility>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ContinuesAreaDamageAbility <.cctor>b__47_0() { }

	}

	private static readonly MessageParser<ContinuesAreaDamageAbility> _parser; //Field offset: 0x0
	public const int PulseTimeGapFieldNumber = 1; //Field offset: 0x0
	public const int DamagePerSecondFieldNumber = 2; //Field offset: 0x0
	public const int AllowStackingFieldNumber = 3; //Field offset: 0x0
	public const int AreaPresentationLabelFieldNumber = 4; //Field offset: 0x0
	public const int DamagePresentationLabelFieldNumber = 5; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private long pulseTimeGap_; //Field offset: 0x18
	private long damagePerSecond_; //Field offset: 0x20
	private bool allowStacking_; //Field offset: 0x28
	private uint areaPresentationLabel_; //Field offset: 0x2C
	private uint damagePresentationLabel_; //Field offset: 0x30

	[DebuggerNonUserCode]
	public bool AllowStacking
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public uint AreaPresentationLabel
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public long DamagePerSecond
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public uint DamagePresentationLabel
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<ContinuesAreaDamageAbility> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public long PulseTimeGap
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	private static ContinuesAreaDamageAbility() { }

	[DebuggerNonUserCode]
	public ContinuesAreaDamageAbility() { }

	[DebuggerNonUserCode]
	public ContinuesAreaDamageAbility(ContinuesAreaDamageAbility other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override ContinuesAreaDamageAbility Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(ContinuesAreaDamageAbility other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public bool get_AllowStacking() { }

	public uint get_AreaPresentationLabel() { }

	public long get_DamagePerSecond() { }

	public uint get_DamagePresentationLabel() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<ContinuesAreaDamageAbility> get_Parser() { }

	public long get_PulseTimeGap() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(ContinuesAreaDamageAbility other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_AllowStacking(bool value) { }

	public void set_AreaPresentationLabel(uint value) { }

	public void set_DamagePerSecond(long value) { }

	public void set_DamagePresentationLabel(uint value) { }

	public void set_PulseTimeGap(long value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

