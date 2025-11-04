namespace Uncapped.UI;

public abstract class PageButtonVM : ViewModel<T>
{
	private bool _isPageSelected; //Field offset: 0x0
	private int _pageIndex; //Field offset: 0x0

	public bool IsPageSelected
	{
		 get { } //Length: 5
		 set { } //Length: 156
	}

	public int PageIndex
	{
		 get { } //Length: 4
		 set { } //Length: 154
	}

	protected PageButtonVM`1() { }

	public bool get_IsPageSelected() { }

	public int get_PageIndex() { }

	protected virtual void RefreshViewModel() { }

	public void set_IsPageSelected(bool value) { }

	public void set_PageIndex(int value) { }

}

