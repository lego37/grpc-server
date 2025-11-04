namespace Uncapped.UI;

public abstract class PagerVM : ViewModel<PagerModelT>, IInjectMenuDependencies
{
	protected FrontServerIntegration _frontServerIntegration; //Field offset: 0x0
	[CompilerGenerated]
	private List<VMT> <CurrentPageVMs>k__BackingField; //Field offset: 0x0
	public Action PageChanged; //Field offset: 0x0
	private IUIObjectPool _pool; //Field offset: 0x0
	protected int _currentPage; //Field offset: 0x0
	protected int _pageCount; //Field offset: 0x0
	protected int _pageCapacity; //Field offset: 0x0

	public int CurrentPage
	{
		 get { } //Length: 4
		 set { } //Length: 248
	}

	public private List<VMT> CurrentPageVMs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public bool HasPages
	{
		 get { } //Length: 8
	}

	public bool IsFirstPage
	{
		 get { } //Length: 8
	}

	public bool IsLastPage
	{
		 get { } //Length: 10
	}

	public int PageCapacity
	{
		 get { } //Length: 7
		 set { } //Length: 157
	}

	public int PageCount
	{
		 get { } //Length: 4
		 set { } //Length: 248
	}

	protected PagerVM`3() { }

	private void ClearCurrentPage() { }

	public int get_CurrentPage() { }

	[CompilerGenerated]
	public List<VMT> get_CurrentPageVMs() { }

	public bool get_HasPages() { }

	public bool get_IsFirstPage() { }

	public bool get_IsLastPage() { }

	public int get_PageCapacity() { }

	public int get_PageCount() { }

	public void GoToNextPage(bool loop) { }

	public void GoToPreviousPage(bool loop) { }

	protected virtual void OnModelSourceChanged() { }

	protected virtual void RefreshViewModel() { }

	public virtual void Release() { }

	protected void set_CurrentPage(int value) { }

	[CompilerGenerated]
	private void set_CurrentPageVMs(List<VMT> value) { }

	protected void set_PageCapacity(int value) { }

	protected void set_PageCount(int value) { }

	public void TravelToGivenPageIndex(int pageIndex) { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider dependencies) { }

	protected void UpdateCurrentPageViewModels() { }

}

