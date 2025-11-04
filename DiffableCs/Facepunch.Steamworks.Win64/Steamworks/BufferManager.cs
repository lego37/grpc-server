namespace Steamworks;

internal static class BufferManager
{
	[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
	private sealed class FreeFn : MulticastDelegate
	{

		public FreeFn(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(NetMsg* msg, AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		public override void Invoke(NetMsg* msg) { }

	}

	private sealed class ReferenceCounter
	{
		[CompilerGenerated]
		private IntPtr <Pointer>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private int <Size>k__BackingField; //Field offset: 0x18
		private int _count; //Field offset: 0x1C

		public private IntPtr Pointer
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 5
		}

		public private int Size
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			private set { } //Length: 4
		}

		public ReferenceCounter() { }

		public bool Decrement() { }

		[CompilerGenerated]
		public IntPtr get_Pointer() { }

		[CompilerGenerated]
		public int get_Size() { }

		public void Set(IntPtr ptr, int size, int referenceCount) { }

		[CompilerGenerated]
		private void set_Pointer(IntPtr value) { }

		[CompilerGenerated]
		private void set_Size(int value) { }

	}

	private static readonly Stack<ReferenceCounter> ReferenceCounterPool; //Field offset: 0x0
	private const int Bucket512 = 512; //Field offset: 0x0
	private const int Bucket1Kb = 1024; //Field offset: 0x0
	private const int Bucket4Kb = 4096; //Field offset: 0x0
	private const int Bucket16Kb = 16384; //Field offset: 0x0
	private const int Bucket64Kb = 65536; //Field offset: 0x0
	private const int Bucket256Kb = 262144; //Field offset: 0x0
	private static readonly Dictionary<Int32, Stack`1<IntPtr>> BufferPools; //Field offset: 0x8
	private static readonly Dictionary<IntPtr, ReferenceCounter> ReferenceCounters; //Field offset: 0x10
	private static readonly FreeFn FreeFunctionPin; //Field offset: 0x18
	public static readonly IntPtr FreeFunctionPointer; //Field offset: 0x20

	private static BufferManager() { }

	private static void AllocateBuffer(int minimumSize, out IntPtr ptr, out int size) { }

	private static ReferenceCounter AllocateReferenceCounter(IntPtr ptr, int size, int referenceCount) { }

	[MonoPInvokeCallback]
	private static void Free(NetMsg* msg) { }

	private static void FreeBuffer(IntPtr ptr, int size) { }

	private static void FreeReferenceCounter(ReferenceCounter counter) { }

	public static IntPtr Get(int size, int referenceCount) { }

	private static int GetBucketLimit(int size) { }

	private static int GetBucketSize(int size) { }

}

