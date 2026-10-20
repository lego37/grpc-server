namespace Vuplex.WebView;

public interface IPointerInputDetector
{

	public event EventHandler<EventArgs`1<Vector2>> BeganDrag
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event EventHandler<EventArgs`1<Vector2>> Dragged
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event EventHandler<PointerEventArgs> PointerDown
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event EventHandler PointerEntered
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event EventHandler<EventArgs`1<Vector2>> PointerExited
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event EventHandler<EventArgs`1<Vector2>> PointerMoved
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event EventHandler<PointerEventArgs> PointerUp
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event EventHandler<ScrolledEventArgs> Scrolled
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public bool PointerMovedEnabled
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	[CompilerGenerated]
	public void add_BeganDrag(EventHandler<EventArgs`1<Vector2>> value) { }

	[CompilerGenerated]
	public void add_Dragged(EventHandler<EventArgs`1<Vector2>> value) { }

	[CompilerGenerated]
	public void add_PointerDown(EventHandler<PointerEventArgs> value) { }

	[CompilerGenerated]
	public void add_PointerEntered(EventHandler value) { }

	[CompilerGenerated]
	public void add_PointerExited(EventHandler<EventArgs`1<Vector2>> value) { }

	[CompilerGenerated]
	public void add_PointerMoved(EventHandler<EventArgs`1<Vector2>> value) { }

	[CompilerGenerated]
	public void add_PointerUp(EventHandler<PointerEventArgs> value) { }

	[CompilerGenerated]
	public void add_Scrolled(EventHandler<ScrolledEventArgs> value) { }

	public bool get_PointerMovedEnabled() { }

	[CompilerGenerated]
	public void remove_BeganDrag(EventHandler<EventArgs`1<Vector2>> value) { }

	[CompilerGenerated]
	public void remove_Dragged(EventHandler<EventArgs`1<Vector2>> value) { }

	[CompilerGenerated]
	public void remove_PointerDown(EventHandler<PointerEventArgs> value) { }

	[CompilerGenerated]
	public void remove_PointerEntered(EventHandler value) { }

	[CompilerGenerated]
	public void remove_PointerExited(EventHandler<EventArgs`1<Vector2>> value) { }

	[CompilerGenerated]
	public void remove_PointerMoved(EventHandler<EventArgs`1<Vector2>> value) { }

	[CompilerGenerated]
	public void remove_PointerUp(EventHandler<PointerEventArgs> value) { }

	[CompilerGenerated]
	public void remove_Scrolled(EventHandler<ScrolledEventArgs> value) { }

	public void set_PointerMovedEnabled(bool value) { }

}

