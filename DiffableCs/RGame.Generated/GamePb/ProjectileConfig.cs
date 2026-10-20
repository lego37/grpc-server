namespace GamePb;

public sealed class ProjectileConfig : IMessage<ProjectileConfig>, IMessage, IEquatable<ProjectileConfig>, IDeepCloneable<ProjectileConfig>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ProjectileConfig <.cctor>b__72_0() { }

	}

	private static readonly MessageParser<ProjectileConfig> _parser; //Field offset: 0x0
	public const int PreIgnitionLabelFieldNumber = 9; //Field offset: 0x0
	public const int GravityFieldNumber = 8; //Field offset: 0x0
	public const int IgnitionTimerFieldNumber = 7; //Field offset: 0x0
	public const int SalvoCountFieldNumber = 6; //Field offset: 0x0
	public const int LeadLagFactorFieldNumber = 10; //Field offset: 0x0
	public const int HomeAbilityFieldNumber = 4; //Field offset: 0x0
	public const int VisualRotationFactorFieldNumber = 5; //Field offset: 0x0
	public const int LaunchSpeedFieldNumber = 3; //Field offset: 0x0
	public const int AccelerationFieldNumber = 2; //Field offset: 0x0
	public const int ProjectileTypeFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private uint projectileType_; //Field offset: 0x18
	private long acceleration_; //Field offset: 0x20
	private long launchSpeed_; //Field offset: 0x28
	private long homeAbility_; //Field offset: 0x30
	private long visualRotationFactor_; //Field offset: 0x38
	private int salvoCount_; //Field offset: 0x40
	private long ignitionTimer_; //Field offset: 0x48
	private long gravity_; //Field offset: 0x50
	private uint preIgnitionLabel_; //Field offset: 0x58
	private long leadLagFactor_; //Field offset: 0x60

	[DebuggerNonUserCode]
	public long Acceleration
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public long Gravity
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public long HomeAbility
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public long IgnitionTimer
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public long LaunchSpeed
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public long LeadLagFactor
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageParser<ProjectileConfig> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public uint PreIgnitionLabel
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public uint ProjectileType
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public int SalvoCount
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public long VisualRotationFactor
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	private static ProjectileConfig() { }

	[DebuggerNonUserCode]
	public ProjectileConfig() { }

	[DebuggerNonUserCode]
	public ProjectileConfig(ProjectileConfig other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override ProjectileConfig Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(ProjectileConfig other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public long get_Acceleration() { }

	public static MessageDescriptor get_Descriptor() { }

	public long get_Gravity() { }

	public long get_HomeAbility() { }

	public long get_IgnitionTimer() { }

	public long get_LaunchSpeed() { }

	public long get_LeadLagFactor() { }

	public static MessageParser<ProjectileConfig> get_Parser() { }

	public uint get_PreIgnitionLabel() { }

	public uint get_ProjectileType() { }

	public int get_SalvoCount() { }

	public long get_VisualRotationFactor() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(ProjectileConfig other) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_Acceleration(long value) { }

	public void set_Gravity(long value) { }

	public void set_HomeAbility(long value) { }

	public void set_IgnitionTimer(long value) { }

	public void set_LaunchSpeed(long value) { }

	public void set_LeadLagFactor(long value) { }

	public void set_PreIgnitionLabel(uint value) { }

	public void set_ProjectileType(uint value) { }

	public void set_SalvoCount(int value) { }

	public void set_VisualRotationFactor(long value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

