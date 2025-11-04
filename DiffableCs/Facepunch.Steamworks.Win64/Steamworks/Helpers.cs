namespace Steamworks;

internal static class Helpers
{
	public struct Memory : IDisposable
	{
		private const int MaxBagSize = 4; //Field offset: 0x0
		private static readonly Queue<IntPtr> BufferBag; //Field offset: 0x0
		[CompilerGenerated]
		private IntPtr <Ptr>k__BackingField; //Field offset: 0x0

		public private IntPtr Ptr
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 4
			[CompilerGenerated]
			private set { } //Length: 4
		}

		private static Memory() { }

		public override void Dispose() { }

		[CompilerGenerated]
		[IsReadOnly]
		public IntPtr get_Ptr() { }

		public static IntPtr op_Implicit(in Memory m) { }

		[CompilerGenerated]
		private void set_Ptr(IntPtr value) { }

		internal static Memory Take() { }

	}

	public const int MemoryBufferSize = 32768; //Field offset: 0x0
	private static Byte[][] BufferPool; //Field offset: 0x0
	private static int BufferPoolIndex; //Field offset: 0x8

	private static Helpers() { }

	internal static string MemoryToString(IntPtr ptr) { }

	public static Byte[] TakeBuffer(int minSize) { }

	public static Memory TakeMemory() { }

}

