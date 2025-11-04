namespace Grpc.Core.Internal;

internal struct Timespec : IEquatable<Timespec>
{
	private const long NanosPerSecond = 1000000000; //Field offset: 0x0
	private const long NanosPerTick = 100; //Field offset: 0x0
	private const long TicksPerSecond = 10000000; //Field offset: 0x0
	private static readonly NativeMethods Native; //Field offset: 0x0
	private static readonly DateTime UnixEpoch; //Field offset: 0x8
	private long tv_sec; //Field offset: 0x0
	private int tv_nsec; //Field offset: 0x8
	private ClockType clock_type; //Field offset: 0xC

	public static Timespec InfFuture
	{
		 get { } //Length: 31
	}

	public static Timespec InfPast
	{
		 get { } //Length: 31
	}

	internal static Timespec NativeInfFuture
	{
		internal get { } //Length: 145
	}

	public static Timespec NativeInfPast
	{
		 get { } //Length: 145
	}

	internal static int NativeSize
	{
		internal get { } //Length: 119
	}

	public static Timespec Now
	{
		 get { } //Length: 145
	}

	internal static Timespec PreciseNow
	{
		internal get { } //Length: 145
	}

	public int TimevalNanos
	{
		 get { } //Length: 4
	}

	public long TimevalSeconds
	{
		 get { } //Length: 4
	}

	private static Timespec() { }

	public Timespec(long tv_sec, int tv_nsec, ClockType clock_type) { }

	public Timespec(long tv_sec, int tv_nsec) { }

	public virtual bool Equals(object obj) { }

	public override bool Equals(Timespec other) { }

	public static Timespec FromDateTime(DateTime dateTime) { }

	public static Timespec get_InfFuture() { }

	public static Timespec get_InfPast() { }

	internal static Timespec get_NativeInfFuture() { }

	public static Timespec get_NativeInfPast() { }

	internal static int get_NativeSize() { }

	public static Timespec get_Now() { }

	internal static Timespec get_PreciseNow() { }

	public int get_TimevalNanos() { }

	public long get_TimevalSeconds() { }

	public virtual int GetHashCode() { }

	public Timespec ToClockType(ClockType targetClock) { }

	public DateTime ToDateTime() { }

	public virtual string ToString() { }

}

