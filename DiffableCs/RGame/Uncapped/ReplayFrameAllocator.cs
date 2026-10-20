namespace Uncapped;

[DefaultMember("Item")]
public class ReplayFrameAllocator : IDisposable
{
	[DebuggerDisplay("Frames = {FrameCount}, Size = {_nextFrameOffset} bytes")]
	[DefaultMember("Item")]
	private class PagedAllocator : IDisposable
	{
		private NativeByteArrayAllocator _allocator; //Field offset: 0x10
		private List<NativeSlice`1<Byte>> _frames; //Field offset: 0x18
		private int _nextFrameOffset; //Field offset: 0x20
		private bool _disposed; //Field offset: 0x24
		[CompilerGenerated]
		private int <FrameCount>k__BackingField; //Field offset: 0x28

		public private int FrameCount
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			private set { } //Length: 4
		}

		public NativeSlice<Byte> Item
		{
			 get { } //Length: 533
		}

		public int TotalSize
		{
			 get { } //Length: 26
		}

		public int UtilizedSize
		{
			 get { } //Length: 4
		}

		public PagedAllocator(int reservedPageSize) { }

		public NativeSlice<Byte> AllocateNext(int frameSize) { }

		public bool CanAllocate(int frameSize) { }

		public void Clear() { }

		public override void Dispose() { }

		[CompilerGenerated]
		public int get_FrameCount() { }

		public NativeSlice<Byte> get_Item(int index) { }

		public int get_TotalSize() { }

		public int get_UtilizedSize() { }

		[CompilerGenerated]
		private void set_FrameCount(int value) { }

		[Conditional("UNITY_EDITOR")]
		private void ThrowIfDisposed() { }

	}

	public const int ReservedFrameSize = 32768; //Field offset: 0x0
	private bool _disposed; //Field offset: 0x10
	private LinkedList<PagedAllocator> _allocators; //Field offset: 0x18
	[CompilerGenerated]
	private int <FrameCount>k__BackingField; //Field offset: 0x20
	private int _pageSize; //Field offset: 0x24

	public private int FrameCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public NativeSlice<Byte> Item
	{
		 get { } //Length: 774
	}

	public ReplayFrameAllocator(int pageSize) { }

	public NativeSlice<Byte> AllocateNext(int frameSize) { }

	public void Clear() { }

	public override void Dispose() { }

	private void DumpToDebugLog() { }

	[CompilerGenerated]
	public int get_FrameCount() { }

	public NativeSlice<Byte> get_Item(int frame) { }

	[CompilerGenerated]
	private void set_FrameCount(int value) { }

	[Conditional("UNITY_EDITOR")]
	private void ThrowIfDisposed() { }

}

