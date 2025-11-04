namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/ComboBox/Dropdown List")]
[RequireComponent(typeof(RectTransform))]
public class DropDownList : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass54_0
	{
		public int ii; //Field offset: 0x10
		public DropDownListItem item; //Field offset: 0x18
		public DropDownList <>4__this; //Field offset: 0x20

		public <>c__DisplayClass54_0() { }

		internal void <RebuildPanel>b__0() { }

	}

	internal class ControlDisabledEvent : UnityEvent<Boolean>
	{

		public ControlDisabledEvent() { }

	}

	internal class SelectionChangedEvent : UnityEvent<Int32>
	{

		public SelectionChangedEvent() { }

	}

	public Color disabledTextColor; //Field offset: 0x20
	[CompilerGenerated]
	private DropDownListItem <SelectedItem>k__BackingField; //Field offset: 0x30
	[Header("Dropdown List Items")]
	public List<DropDownListItem> Items; //Field offset: 0x38
	[Header("Properties")]
	[SerializeField]
	private bool isActive; //Field offset: 0x40
	public bool OverrideHighlighted; //Field offset: 0x41
	private bool _isPanelActive; //Field offset: 0x42
	private bool _hasDrawnOnce; //Field offset: 0x43
	private DropDownListButton _mainButton; //Field offset: 0x48
	private RectTransform _rectTransform; //Field offset: 0x50
	private RectTransform _overlayRT; //Field offset: 0x58
	private RectTransform _scrollPanelRT; //Field offset: 0x60
	private RectTransform _scrollBarRT; //Field offset: 0x68
	private RectTransform _slidingAreaRT; //Field offset: 0x70
	private RectTransform _scrollHandleRT; //Field offset: 0x78
	private RectTransform _itemsPanelRT; //Field offset: 0x80
	private Canvas _canvas; //Field offset: 0x88
	private RectTransform _canvasRT; //Field offset: 0x90
	private ScrollRect _scrollRect; //Field offset: 0x98
	private List<DropDownListButton> _panelItems; //Field offset: 0xA0
	private GameObject _itemTemplate; //Field offset: 0xA8
	private bool _initialized; //Field offset: 0xB0
	[SerializeField]
	private float _scrollBarWidth; //Field offset: 0xB4
	private int _selectedIndex; //Field offset: 0xB8
	[SerializeField]
	private int _itemsToDisplay; //Field offset: 0xBC
	[SerializeField]
	private float dropdownOffset; //Field offset: 0xC0
	[SerializeField]
	private bool _displayPanelAbove; //Field offset: 0xC4
	public bool SelectFirstItemOnStart; //Field offset: 0xC5
	[SerializeField]
	private int selectItemIndexOnStart; //Field offset: 0xC8
	[Header("Events")]
	public SelectionChangedEvent OnSelectionChanged; //Field offset: 0xD0
	public ControlDisabledEvent OnControlDisabled; //Field offset: 0xD8

	public int ItemsToDisplay
	{
		 get { } //Length: 7
		 set { } //Length: 13
	}

	public float ScrollBarWidth
	{
		 get { } //Length: 9
		 set { } //Length: 15
	}

	public private DropDownListItem SelectedItem
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	private bool shouldSelectItemOnStart
	{
		private get { } //Length: 23
	}

	public DropDownList() { }

	public void AddItem(Sprite item) { }

	public void AddItem(DropDownListItem item) { }

	public void AddItem(string item) { }

	public int get_ItemsToDisplay() { }

	public float get_ScrollBarWidth() { }

	[CompilerGenerated]
	public DropDownListItem get_SelectedItem() { }

	private bool get_shouldSelectItemOnStart() { }

	private bool Initialize() { }

	private void OnItemClicked(int indx) { }

	private void RebuildPanel() { }

	private void RedrawPanel() { }

	public void RefreshItems(Object[] list) { }

	public void RemoveItem(string item) { }

	public void RemoveItem(Sprite item) { }

	public void RemoveItem(DropDownListItem item) { }

	public void ResetItems() { }

	public void SelectItemIndex(int index) { }

	public void set_ItemsToDisplay(int value) { }

	public void set_ScrollBarWidth(float value) { }

	[CompilerGenerated]
	private void set_SelectedItem(DropDownListItem value) { }

	public void SetActive(bool status) { }

	public void Start() { }

	public void ToggleDropdownPanel(bool directClick) { }

	private void UpdateSelected() { }

}

