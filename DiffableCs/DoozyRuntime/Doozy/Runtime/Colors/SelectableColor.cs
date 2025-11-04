namespace Doozy.Runtime.Colors;

public class SelectableColor
{
	private bool m_IsDarkTheme; //Field offset: 0x10
	[CompilerGenerated]
	private SelectionState <currentState>k__BackingField; //Field offset: 0x14
	public readonly ColorEvent onStateChanged; //Field offset: 0x18
	public readonly ThemeColor Normal; //Field offset: 0x20
	public readonly ThemeColor Highlighted; //Field offset: 0x28
	public readonly ThemeColor Pressed; //Field offset: 0x30
	public readonly ThemeColor Selected; //Field offset: 0x38
	public readonly ThemeColor Disabled; //Field offset: 0x40

	public Color currentColor
	{
		 get { } //Length: 37
	}

	public private SelectionState currentState
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public Color disabledColor
	{
		 get { } //Length: 95
	}

	public Color highlightedColor
	{
		 get { } //Length: 95
	}

	public bool isDarkTheme
	{
		 get { } //Length: 5
		 set { } //Length: 274
	}

	public Color normalColor
	{
		 get { } //Length: 95
	}

	public Color pressedColor
	{
		 get { } //Length: 95
	}

	public Color selectedColor
	{
		 get { } //Length: 95
	}

	public SelectableColor(ColorEvent onStateChanged = null) { }

	public Color get_currentColor() { }

	[CompilerGenerated]
	public SelectionState get_currentState() { }

	public Color get_disabledColor() { }

	public Color get_highlightedColor() { }

	public bool get_isDarkTheme() { }

	public Color get_normalColor() { }

	public Color get_pressedColor() { }

	public Color get_selectedColor() { }

	private Color GetCurrentColor() { }

	internal void SelectionStateChanged(Color color) { }

	[CompilerGenerated]
	private void set_currentState(SelectionState value) { }

	public void set_isDarkTheme(bool value) { }

	internal void SetSelectionState(SelectionState state) { }

}

