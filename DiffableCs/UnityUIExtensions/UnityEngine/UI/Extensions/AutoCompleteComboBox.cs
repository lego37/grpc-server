namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/ComboBox/AutoComplete ComboBox")]
[RequireComponent(typeof(RectTransform))]
public class AutoCompleteComboBox : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass70_0
	{
		public string textOfItem; //Field offset: 0x10
		public AutoCompleteComboBox <>4__this; //Field offset: 0x18

		public <>c__DisplayClass70_0() { }

		internal void <RebuildPanel>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass78_0
	{
		public string currText; //Field offset: 0x10

		public <>c__DisplayClass78_0() { }

		internal bool <PruneItemsLinq>b__0(string x) { }

		internal bool <PruneItemsLinq>b__1(string x) { }

	}

	internal class ControlDisabledEvent : UnityEvent<Boolean>
	{

		public ControlDisabledEvent() { }

	}

	internal class SelectionChangedEvent : UnityEvent<String, Boolean>
	{

		public SelectionChangedEvent() { }

	}

	internal class SelectionTextChangedEvent : UnityEvent<String>
	{

		public SelectionTextChangedEvent() { }

	}

	internal class SelectionValidityChangedEvent : UnityEvent<Boolean>
	{

		public SelectionValidityChangedEvent() { }

	}

	[CompilerGenerated]
	private DropDownListItem <SelectedItem>k__BackingField; //Field offset: 0x20
	[Header("AutoComplete Box Items")]
	public List<String> AvailableOptions; //Field offset: 0x28
	private bool _isPanelActive; //Field offset: 0x30
	private bool _hasDrawnOnce; //Field offset: 0x31
	private InputField _mainInput; //Field offset: 0x38
	private RectTransform _inputRT; //Field offset: 0x40
	private RectTransform _rectTransform; //Field offset: 0x48
	private RectTransform _overlayRT; //Field offset: 0x50
	private RectTransform _scrollPanelRT; //Field offset: 0x58
	private RectTransform _scrollBarRT; //Field offset: 0x60
	private RectTransform _slidingAreaRT; //Field offset: 0x68
	private RectTransform _scrollHandleRT; //Field offset: 0x70
	private RectTransform _itemsPanelRT; //Field offset: 0x78
	private Canvas _canvas; //Field offset: 0x80
	private RectTransform _canvasRT; //Field offset: 0x88
	private ScrollRect _scrollRect; //Field offset: 0x90
	private List<String> _panelItems; //Field offset: 0x98
	private List<String> _prunedPanelItems; //Field offset: 0xA0
	private Dictionary<String, GameObject> panelObjects; //Field offset: 0xA8
	private GameObject itemTemplate; //Field offset: 0xB0
	private bool _initialized; //Field offset: 0xB8
	[CompilerGenerated]
	private string <Text>k__BackingField; //Field offset: 0xC0
	[Header("Properties")]
	[SerializeField]
	private bool isActive; //Field offset: 0xC8
	[SerializeField]
	private float _scrollBarWidth; //Field offset: 0xCC
	[SerializeField]
	private int _itemsToDisplay; //Field offset: 0xD0
	[SerializeField]
	[Tooltip("Change input text color based on matching items")]
	private bool _ChangeInputTextColorBasedOnMatchingItems; //Field offset: 0xD4
	public float DropdownOffset; //Field offset: 0xD8
	public Color ValidSelectionTextColor; //Field offset: 0xDC
	public Color MatchingItemsRemainingTextColor; //Field offset: 0xEC
	public Color NoItemsRemainingTextColor; //Field offset: 0xFC
	public AutoCompleteSearchType autocompleteSearchType; //Field offset: 0x10C
	[SerializeField]
	private float dropdownOffset; //Field offset: 0x110
	[SerializeField]
	private bool _displayPanelAbove; //Field offset: 0x114
	public bool SelectFirstItemOnStart; //Field offset: 0x115
	[SerializeField]
	private int selectItemIndexOnStart; //Field offset: 0x118
	private bool _selectionIsValid; //Field offset: 0x11C
	[Header("Events")]
	public SelectionTextChangedEvent OnSelectionTextChanged; //Field offset: 0x120
	public SelectionValidityChangedEvent OnSelectionValidityChanged; //Field offset: 0x128
	public SelectionChangedEvent OnSelectionChanged; //Field offset: 0x130
	public ControlDisabledEvent OnControlDisabled; //Field offset: 0x138

	public bool InputColorMatching
	{
		 get { } //Length: 8
		 set { } //Length: 18
	}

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

	public private string Text
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public AutoCompleteComboBox() { }

	public void AddItem(string item) { }

	public void Awake() { }

	public bool get_InputColorMatching() { }

	public int get_ItemsToDisplay() { }

	public float get_ScrollBarWidth() { }

	[CompilerGenerated]
	public DropDownListItem get_SelectedItem() { }

	private bool get_shouldSelectItemOnStart() { }

	[CompilerGenerated]
	public string get_Text() { }

	private bool Initialize() { }

	private void OnItemClicked(string item) { }

	public void OnValueChanged(string currText) { }

	private void PruneItems(string currText) { }

	private void PruneItemsArray(string currText) { }

	private void PruneItemsLinq(string currText) { }

	private void RebuildPanel() { }

	private void RedrawPanel() { }

	public void RemoveItem(string item) { }

	public void ResetItems() { }

	public void SelectItemIndex(int index) { }

	public void set_InputColorMatching(bool value) { }

	public void set_ItemsToDisplay(int value) { }

	public void set_ScrollBarWidth(float value) { }

	[CompilerGenerated]
	private void set_SelectedItem(DropDownListItem value) { }

	[CompilerGenerated]
	private void set_Text(string value) { }

	public void SetActive(bool status) { }

	public void SetAvailableOptions(List<String> newOptions) { }

	public void SetAvailableOptions(String[] newOptions) { }

	private void SetInputTextColor() { }

	public void Start() { }

	public void ToggleDropdownPanel(bool directClick = false) { }

}

