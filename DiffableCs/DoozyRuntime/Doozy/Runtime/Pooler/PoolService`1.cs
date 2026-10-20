namespace Doozy.Runtime.Pooler;

public class PoolService
{
	[CompilerGenerated]
	private int <maxPoolSize>k__BackingField; //Field offset: 0x0
	public UnityAction OnPoolUpdate; //Field offset: 0x0
	public UnityAction<T> OnItemAddedToPool; //Field offset: 0x0
	public UnityAction<T> OnItemRetrievedFromPool; //Field offset: 0x0
	public bool CallbacksEnabled; //Field offset: 0x0
	[CompilerGenerated]
	private List<T> <pool>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private bool <initialized>k__BackingField; //Field offset: 0x0

	private bool initialized
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private int maxPoolSize
	{
		[CompilerGenerated]
		 get { } //Length: 112
		[CompilerGenerated]
		private set { } //Length: 876
	}

	private List<T> pool
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public PoolService`1() { }

	public void AddToPool(T item) { }

	public void ClearMaxPoolSize() { }

	public void ClearPool(bool clearMaxPoolSize = false) { }

	public T Get() { }

	[CompilerGenerated]
	private bool get_initialized() { }

	[CompilerGenerated]
	public int get_maxPoolSize() { }

	[CompilerGenerated]
	private List<T> get_pool() { }

	private void Initialize() { }

	public void PreloadPool(int numberOfItems) { }

	private void RemoveNulls() { }

	[CompilerGenerated]
	private void set_initialized(bool value) { }

	[CompilerGenerated]
	private void set_maxPoolSize(int value) { }

	[CompilerGenerated]
	private void set_pool(List<T> value) { }

	public void SetMaximumPoolSize(int size) { }

	public void TrimPool(int targetPoolSize) { }

}

