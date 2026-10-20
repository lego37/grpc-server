namespace MagicaCloth2;

public class GridMap : IDisposable
{
	internal struct GridEnumerator : IEnumerator<int3>, IEnumerator, IDisposable
	{
		internal NativeParallelMultiHashMap<int3, T> gridMap; //Field offset: 0x0
		internal int3 startGrid; //Field offset: 0x0
		internal int3 endGrid; //Field offset: 0x0
		internal int3 currentGrid; //Field offset: 0x0
		internal bool isFirst; //Field offset: 0x0

		public override int3 Current
		{
			 get { } //Length: 19
		}

		private override object System.Collections.IEnumerator.Current
		{
			private get { } //Length: 113
		}

		public override void Dispose() { }

		public override int3 get_Current() { }

		public GridEnumerator<T> GetEnumerator() { }

		public override bool MoveNext() { }

		public override void Reset() { }

		private override object System.Collections.IEnumerator.get_Current() { }

	}

	private NativeParallelMultiHashMap<int3, T> gridMap; //Field offset: 0x0

	public int DataCount
	{
		 get { } //Length: 82
	}

	public GridMap`1(int capacity = 0) { }

	public static void AddGrid(int3 grid, T data, NativeParallelMultiHashMap<int3, T> gridMap) { }

	public static int3 AddGrid(float3 pos, T data, NativeParallelMultiHashMap<int3, T> gridMap, float gridSize) { }

	public static int3 AddGrid(float3 pos, T data, ParallelWriter<int3, T> gridMap, float gridSize) { }

	public override void Dispose() { }

	public int get_DataCount() { }

	public static GridEnumerator<T> GetArea(int3 startGrid, int3 endGrid, NativeParallelMultiHashMap<int3, T> gridMap) { }

	public static GridEnumerator<T> GetArea(float3 pos, float radius, NativeParallelMultiHashMap<int3, T> gridMap, float gridSize) { }

	public static int3 GetGrid(float3 pos, float gridSize) { }

	public NativeParallelMultiHashMap<int3, T> GetMultiHashMap() { }

	public static bool MoveGrid(int3 fromGrid, int3 toGrid, T data, NativeParallelMultiHashMap<int3, T> gridMap) { }

	public static bool RemoveGrid(int3 grid, T data, NativeParallelMultiHashMap<int3, T> gridMap) { }

}

