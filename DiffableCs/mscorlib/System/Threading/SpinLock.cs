namespace System.Threading;

[ComVisible(False)]
[DebuggerDisplay("IsHeld = {IsHeld}")]
[DebuggerTypeProxy(typeof(SystemThreading_SpinLockDebugView))]
public struct SpinLock
{
	public class SystemThreading_SpinLockDebugView
	{

	}

	private const int SPINNING_FACTOR = 100; //Field offset: 0x0
	private const int SLEEP_ONE_FREQUENCY = 40; //Field offset: 0x0
	private const int SLEEP_ZERO_FREQUENCY = 10; //Field offset: 0x0
	private const int TIMEOUT_CHECK_FREQUENCY = 10; //Field offset: 0x0
	private const int LOCK_ID_DISABLE_MASK = -2147483648; //Field offset: 0x0
	private const int LOCK_ANONYMOUS_OWNED = 1; //Field offset: 0x0
	private const int WAITERS_MASK = 2147483646; //Field offset: 0x0
	private const int ID_DISABLED_AND_ANONYMOUS_OWNED = -2147483647; //Field offset: 0x0
	private const int LOCK_UNOWNED = 0; //Field offset: 0x0
	private static int MAXIMUM_WAITERS; //Field offset: 0x0
	private int m_owner; //Field offset: 0x0

	public bool IsHeldByCurrentThread
	{
		[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
		 get { } //Length: 280
	}

	public bool IsThreadOwnerTrackingEnabled
	{
		[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
		 get { } //Length: 13
	}

	private static SpinLock() { }

	public SpinLock(bool enableThreadOwnerTracking) { }

	private void ContinueTryEnter(int millisecondsTimeout, ref bool lockTaken) { }

	private void ContinueTryEnterWithThreadTracking(int millisecondsTimeout, uint startTime, ref bool lockTaken) { }

	private void DecrementWaiters() { }

	public void Enter(ref bool lockTaken) { }

	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	public void Exit() { }

	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	public void Exit(bool useMemoryBarrier) { }

	private void ExitSlowPath(bool useMemoryBarrier) { }

	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	public bool get_IsHeldByCurrentThread() { }

	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	public bool get_IsThreadOwnerTrackingEnabled() { }

	public void TryEnter(int millisecondsTimeout, ref bool lockTaken) { }

}

