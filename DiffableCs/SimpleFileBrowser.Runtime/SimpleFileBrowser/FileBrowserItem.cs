namespace SimpleFileBrowser;

public class FileBrowserItem : ListItem, IPointerClickHandler, IEventSystemHandler, IPointerDownHandler, IPointerUpHandler, IPointerEnterHandler, IPointerExitHandler
{
	private const float DOUBLE_CLICK_TIME = 0,5; //Field offset: 0x0
	private const float TOGGLE_MULTI_SELECTION_HOLD_TIME = 0,5; //Field offset: 0x0
	protected FileBrowser fileBrowser; //Field offset: 0x38
	[SerializeField]
	private Image background; //Field offset: 0x40
	[SerializeField]
	private Image icon; //Field offset: 0x48
	[SerializeField]
	private Image multiSelectionToggle; //Field offset: 0x50
	[SerializeField]
	private Text nameText; //Field offset: 0x58
	private bool isSelected; //Field offset: 0x60
	private bool isHidden; //Field offset: 0x61
	private UISkin skin; //Field offset: 0x68
	private float pressTime; //Field offset: 0x70
	private float prevClickTime; //Field offset: 0x74
	private RectTransform m_transform; //Field offset: 0x78
	[CompilerGenerated]
	private bool <IsDirectory>k__BackingField; //Field offset: 0x80

	public Image Icon
	{
		 get { } //Length: 5
	}

	public private bool IsDirectory
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public string Name
	{
		 get { } //Length: 42
	}

	public RectTransform TransformComponent
	{
		 get { } //Length: 464
	}

	public FileBrowserItem() { }

	public Image get_Icon() { }

	[CompilerGenerated]
	public bool get_IsDirectory() { }

	public string get_Name() { }

	public RectTransform get_TransformComponent() { }

	public override void OnPointerClick(PointerEventData eventData) { }

	public override void OnPointerDown(PointerEventData eventData) { }

	public override void OnPointerEnter(PointerEventData eventData) { }

	public override void OnPointerExit(PointerEventData eventData) { }

	public override void OnPointerUp(PointerEventData eventData) { }

	public void OnSkinRefreshed(UISkin skin, bool isInitialized = true) { }

	[CompilerGenerated]
	private void set_IsDirectory(bool value) { }

	public void SetFile(Sprite icon, string name, bool isDirectory) { }

	public void SetFileBrowser(FileBrowser fileBrowser, UISkin skin) { }

	public void SetHidden(bool isHidden) { }

	public void SetSelected(bool isSelected) { }

	private void Update() { }

}

