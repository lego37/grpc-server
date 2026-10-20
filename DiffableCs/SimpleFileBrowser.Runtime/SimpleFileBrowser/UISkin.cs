namespace SimpleFileBrowser;

[CreateAssetMenu(fileName = "UI Skin", menuName = "yasirkula/SimpleFileBrowser/UI Skin", order = 111)]
public class UISkin : ScriptableObject
{
	private int m_version; //Field offset: 0x18
	[Header("General")]
	[SerializeField]
	private Font m_font; //Field offset: 0x20
	[SerializeField]
	private int m_fontSize; //Field offset: 0x28
	[Header("File Browser Window")]
	[SerializeField]
	private Color m_windowColor; //Field offset: 0x2C
	[SerializeField]
	private Color m_filesListColor; //Field offset: 0x3C
	[SerializeField]
	private Color m_filesVerticalSeparatorColor; //Field offset: 0x4C
	[SerializeField]
	private Color m_titleBackgroundColor; //Field offset: 0x5C
	[SerializeField]
	private Color m_titleTextColor; //Field offset: 0x6C
	[SerializeField]
	private Color m_windowResizeGizmoColor; //Field offset: 0x7C
	[SerializeField]
	private Color m_headerButtonsColor; //Field offset: 0x8C
	[SerializeField]
	private Sprite m_windowResizeGizmo; //Field offset: 0xA0
	[SerializeField]
	private Sprite m_headerBackButton; //Field offset: 0xA8
	[SerializeField]
	private Sprite m_headerForwardButton; //Field offset: 0xB0
	[SerializeField]
	private Sprite m_headerUpButton; //Field offset: 0xB8
	[SerializeField]
	private Sprite m_headerContextMenuButton; //Field offset: 0xC0
	[Header("Input Fields")]
	[SerializeField]
	private Color m_inputFieldNormalBackgroundColor; //Field offset: 0xC8
	[SerializeField]
	private Color m_inputFieldInvalidBackgroundColor; //Field offset: 0xD8
	[SerializeField]
	private Color m_inputFieldTextColor; //Field offset: 0xE8
	[SerializeField]
	private Color m_inputFieldPlaceholderTextColor; //Field offset: 0xF8
	[SerializeField]
	private Color m_inputFieldSelectedTextColor; //Field offset: 0x108
	[SerializeField]
	private Color m_inputFieldCaretColor; //Field offset: 0x118
	[SerializeField]
	private Sprite m_inputFieldBackground; //Field offset: 0x128
	[Header("Buttons")]
	[SerializeField]
	private Color m_buttonColor; //Field offset: 0x130
	[SerializeField]
	private Color m_buttonTextColor; //Field offset: 0x140
	[SerializeField]
	private Sprite m_buttonBackground; //Field offset: 0x150
	[Header("Dropdowns")]
	[SerializeField]
	private Color m_dropdownColor; //Field offset: 0x158
	[SerializeField]
	private Color m_dropdownTextColor; //Field offset: 0x168
	[SerializeField]
	private Color m_dropdownArrowColor; //Field offset: 0x178
	[SerializeField]
	private Color m_dropdownCheckmarkColor; //Field offset: 0x188
	[SerializeField]
	private Sprite m_dropdownBackground; //Field offset: 0x198
	[SerializeField]
	private Sprite m_dropdownArrow; //Field offset: 0x1A0
	[SerializeField]
	private Sprite m_dropdownCheckmark; //Field offset: 0x1A8
	[Header("Toggles")]
	[SerializeField]
	private Color m_toggleColor; //Field offset: 0x1B0
	[SerializeField]
	private Color m_toggleTextColor; //Field offset: 0x1C0
	[SerializeField]
	private Color m_toggleCheckmarkColor; //Field offset: 0x1D0
	[SerializeField]
	private Sprite m_toggleBackground; //Field offset: 0x1E0
	[SerializeField]
	private Sprite m_toggleCheckmark; //Field offset: 0x1E8
	[Header("Scrollbars")]
	[SerializeField]
	private Color m_scrollbarBackgroundColor; //Field offset: 0x1F0
	[SerializeField]
	private Color m_scrollbarColor; //Field offset: 0x200
	[Header("Files")]
	[SerializeField]
	private float m_fileHeight; //Field offset: 0x210
	[SerializeField]
	private float m_fileIconsPadding; //Field offset: 0x214
	[SerializeField]
	private Color m_fileNormalBackgroundColor; //Field offset: 0x218
	[SerializeField]
	private Color m_fileAlternatingBackgroundColor; //Field offset: 0x228
	[SerializeField]
	private Color m_fileHoveredBackgroundColor; //Field offset: 0x238
	[SerializeField]
	private Color m_fileSelectedBackgroundColor; //Field offset: 0x248
	[SerializeField]
	private Color m_fileNormalTextColor; //Field offset: 0x258
	[SerializeField]
	private Color m_fileSelectedTextColor; //Field offset: 0x268
	[Header("File Icons")]
	[SerializeField]
	private Sprite m_folderIcon; //Field offset: 0x278
	[SerializeField]
	private Sprite m_driveIcon; //Field offset: 0x280
	[SerializeField]
	private Sprite m_defaultFileIcon; //Field offset: 0x288
	[SerializeField]
	private FiletypeIcon[] m_filetypeIcons; //Field offset: 0x290
	private bool initializedFiletypeIcons; //Field offset: 0x298
	private Dictionary<String, Sprite> filetypeToIcon; //Field offset: 0x2A0
	private bool m_allIconExtensionsHaveSingleSuffix; //Field offset: 0x2A8
	[SerializeField]
	private Sprite m_fileMultiSelectionToggleOffIcon; //Field offset: 0x2B0
	[SerializeField]
	private Sprite m_fileMultiSelectionToggleOnIcon; //Field offset: 0x2B8
	[Header("Context Menu")]
	[SerializeField]
	private Color m_contextMenuBackgroundColor; //Field offset: 0x2C0
	[SerializeField]
	private Color m_contextMenuTextColor; //Field offset: 0x2D0
	[SerializeField]
	private Color m_contextMenuSeparatorColor; //Field offset: 0x2E0
	[Header("Delete Confirmation Panel")]
	[SerializeField]
	private Color m_deletePanelBackgroundColor; //Field offset: 0x2F0
	[SerializeField]
	private Color m_deletePanelTextColor; //Field offset: 0x300
	[SerializeField]
	private Sprite m_deletePanelBackground; //Field offset: 0x310

	public bool AllIconExtensionsHaveSingleSuffix
	{
		 get { } //Length: 51
	}

	public Sprite ButtonBackground
	{
		 get { } //Length: 8
		 set { } //Length: 382
	}

	public Color ButtonColor
	{
		 get { } //Length: 14
		 set { } //Length: 120
	}

	public Color ButtonTextColor
	{
		 get { } //Length: 14
		 set { } //Length: 120
	}

	public Color ContextMenuBackgroundColor
	{
		 get { } //Length: 14
		 set { } //Length: 120
	}

	public Color ContextMenuSeparatorColor
	{
		 get { } //Length: 14
		 set { } //Length: 120
	}

	public Color ContextMenuTextColor
	{
		 get { } //Length: 14
		 set { } //Length: 120
	}

	public Sprite DefaultFileIcon
	{
		 get { } //Length: 8
		 set { } //Length: 382
	}

	public Sprite DeletePanelBackground
	{
		 get { } //Length: 8
		 set { } //Length: 382
	}

	public Color DeletePanelBackgroundColor
	{
		 get { } //Length: 14
		 set { } //Length: 120
	}

	public Color DeletePanelTextColor
	{
		 get { } //Length: 14
		 set { } //Length: 120
	}

	public Sprite DriveIcon
	{
		 get { } //Length: 8
		 set { } //Length: 382
	}

	public Sprite DropdownArrow
	{
		 get { } //Length: 8
		 set { } //Length: 382
	}

	public Color DropdownArrowColor
	{
		 get { } //Length: 14
		 set { } //Length: 120
	}

	public Sprite DropdownBackground
	{
		 get { } //Length: 8
		 set { } //Length: 382
	}

	public Sprite DropdownCheckmark
	{
		 get { } //Length: 8
		 set { } //Length: 382
	}

	public Color DropdownCheckmarkColor
	{
		 get { } //Length: 14
		 set { } //Length: 120
	}

	public Color DropdownColor
	{
		 get { } //Length: 14
		 set { } //Length: 120
	}

	public Color DropdownTextColor
	{
		 get { } //Length: 14
		 set { } //Length: 120
	}

	public Color FileAlternatingBackgroundColor
	{
		 get { } //Length: 14
		 set { } //Length: 120
	}

	public float FileHeight
	{
		 get { } //Length: 9
		 set { } //Length: 27
	}

	public Color FileHoveredBackgroundColor
	{
		 get { } //Length: 14
		 set { } //Length: 120
	}

	public float FileIconsPadding
	{
		 get { } //Length: 9
		 set { } //Length: 27
	}

	public Sprite FileMultiSelectionToggleOffIcon
	{
		 get { } //Length: 8
		 set { } //Length: 382
	}

	public Sprite FileMultiSelectionToggleOnIcon
	{
		 get { } //Length: 8
		 set { } //Length: 382
	}

	public Color FileNormalBackgroundColor
	{
		 get { } //Length: 14
		 set { } //Length: 120
	}

	public Color FileNormalTextColor
	{
		 get { } //Length: 14
		 set { } //Length: 120
	}

	public Color FileSelectedBackgroundColor
	{
		 get { } //Length: 14
		 set { } //Length: 120
	}

	public Color FileSelectedTextColor
	{
		 get { } //Length: 14
		 set { } //Length: 120
	}

	public Color FilesListColor
	{
		 get { } //Length: 11
		 set { } //Length: 114
	}

	public Color FilesVerticalSeparatorColor
	{
		 get { } //Length: 11
		 set { } //Length: 114
	}

	public FiletypeIcon[] FiletypeIcons
	{
		 get { } //Length: 8
		 set { } //Length: 94
	}

	public Sprite FolderIcon
	{
		 get { } //Length: 8
		 set { } //Length: 382
	}

	public Font Font
	{
		 get { } //Length: 5
		 set { } //Length: 366
	}

	public int FontSize
	{
		 get { } //Length: 4
		 set { } //Length: 12
	}

	public Sprite HeaderBackButton
	{
		 get { } //Length: 8
		 set { } //Length: 382
	}

	public Color HeaderButtonsColor
	{
		 get { } //Length: 14
		 set { } //Length: 120
	}

	public Sprite HeaderContextMenuButton
	{
		 get { } //Length: 8
		 set { } //Length: 382
	}

	public Sprite HeaderForwardButton
	{
		 get { } //Length: 8
		 set { } //Length: 382
	}

	public Sprite HeaderUpButton
	{
		 get { } //Length: 8
		 set { } //Length: 382
	}

	public Sprite InputFieldBackground
	{
		 get { } //Length: 8
		 set { } //Length: 382
	}

	public Color InputFieldCaretColor
	{
		 get { } //Length: 14
		 set { } //Length: 120
	}

	public Color InputFieldInvalidBackgroundColor
	{
		 get { } //Length: 14
		 set { } //Length: 120
	}

	public Color InputFieldNormalBackgroundColor
	{
		 get { } //Length: 14
		 set { } //Length: 120
	}

	public Color InputFieldPlaceholderTextColor
	{
		 get { } //Length: 14
		 set { } //Length: 120
	}

	public Color InputFieldSelectedTextColor
	{
		 get { } //Length: 14
		 set { } //Length: 120
	}

	public Color InputFieldTextColor
	{
		 get { } //Length: 14
		 set { } //Length: 120
	}

	public Color ScrollbarBackgroundColor
	{
		 get { } //Length: 14
		 set { } //Length: 120
	}

	public Color ScrollbarColor
	{
		 get { } //Length: 14
		 set { } //Length: 120
	}

	public Color TitleBackgroundColor
	{
		 get { } //Length: 11
		 set { } //Length: 114
	}

	public Color TitleTextColor
	{
		 get { } //Length: 11
		 set { } //Length: 114
	}

	public Sprite ToggleBackground
	{
		 get { } //Length: 8
		 set { } //Length: 382
	}

	public Sprite ToggleCheckmark
	{
		 get { } //Length: 8
		 set { } //Length: 382
	}

	public Color ToggleCheckmarkColor
	{
		 get { } //Length: 14
		 set { } //Length: 120
	}

	public Color ToggleColor
	{
		 get { } //Length: 14
		 set { } //Length: 120
	}

	public Color ToggleTextColor
	{
		 get { } //Length: 14
		 set { } //Length: 120
	}

	public int Version
	{
		 get { } //Length: 4
	}

	public Color WindowColor
	{
		 get { } //Length: 11
		 set { } //Length: 114
	}

	public Sprite WindowResizeGizmo
	{
		 get { } //Length: 8
		 set { } //Length: 382
	}

	public Color WindowResizeGizmoColor
	{
		 get { } //Length: 11
		 set { } //Length: 114
	}

	public UISkin() { }

	public void ApplyTo(Scrollbar scrollbar) { }

	public void ApplyTo(Text text, Color textColor) { }

	public void ApplyTo(Toggle toggle) { }

	public void ApplyTo(InputField inputField) { }

	public void ApplyTo(Dropdown dropdown) { }

	public void ApplyTo(Button button) { }

	public bool get_AllIconExtensionsHaveSingleSuffix() { }

	public Sprite get_ButtonBackground() { }

	public Color get_ButtonColor() { }

	public Color get_ButtonTextColor() { }

	public Color get_ContextMenuBackgroundColor() { }

	public Color get_ContextMenuSeparatorColor() { }

	public Color get_ContextMenuTextColor() { }

	public Sprite get_DefaultFileIcon() { }

	public Sprite get_DeletePanelBackground() { }

	public Color get_DeletePanelBackgroundColor() { }

	public Color get_DeletePanelTextColor() { }

	public Sprite get_DriveIcon() { }

	public Sprite get_DropdownArrow() { }

	public Color get_DropdownArrowColor() { }

	public Sprite get_DropdownBackground() { }

	public Sprite get_DropdownCheckmark() { }

	public Color get_DropdownCheckmarkColor() { }

	public Color get_DropdownColor() { }

	public Color get_DropdownTextColor() { }

	public Color get_FileAlternatingBackgroundColor() { }

	public float get_FileHeight() { }

	public Color get_FileHoveredBackgroundColor() { }

	public float get_FileIconsPadding() { }

	public Sprite get_FileMultiSelectionToggleOffIcon() { }

	public Sprite get_FileMultiSelectionToggleOnIcon() { }

	public Color get_FileNormalBackgroundColor() { }

	public Color get_FileNormalTextColor() { }

	public Color get_FileSelectedBackgroundColor() { }

	public Color get_FileSelectedTextColor() { }

	public Color get_FilesListColor() { }

	public Color get_FilesVerticalSeparatorColor() { }

	public FiletypeIcon[] get_FiletypeIcons() { }

	public Sprite get_FolderIcon() { }

	public Font get_Font() { }

	public int get_FontSize() { }

	public Sprite get_HeaderBackButton() { }

	public Color get_HeaderButtonsColor() { }

	public Sprite get_HeaderContextMenuButton() { }

	public Sprite get_HeaderForwardButton() { }

	public Sprite get_HeaderUpButton() { }

	public Sprite get_InputFieldBackground() { }

	public Color get_InputFieldCaretColor() { }

	public Color get_InputFieldInvalidBackgroundColor() { }

	public Color get_InputFieldNormalBackgroundColor() { }

	public Color get_InputFieldPlaceholderTextColor() { }

	public Color get_InputFieldSelectedTextColor() { }

	public Color get_InputFieldTextColor() { }

	public Color get_ScrollbarBackgroundColor() { }

	public Color get_ScrollbarColor() { }

	public Color get_TitleBackgroundColor() { }

	public Color get_TitleTextColor() { }

	public Sprite get_ToggleBackground() { }

	public Sprite get_ToggleCheckmark() { }

	public Color get_ToggleCheckmarkColor() { }

	public Color get_ToggleColor() { }

	public Color get_ToggleTextColor() { }

	public int get_Version() { }

	public Color get_WindowColor() { }

	public Sprite get_WindowResizeGizmo() { }

	public Color get_WindowResizeGizmoColor() { }

	public Sprite GetIconForFileEntry(FileSystemEntry fileInfo, bool extensionMayHaveMultipleSuffixes) { }

	private void InitializeFiletypeIcons() { }

	[ContextMenu("Refresh UI")]
	private void Invalidate() { }

	public void set_ButtonBackground(Sprite value) { }

	public void set_ButtonColor(Color value) { }

	public void set_ButtonTextColor(Color value) { }

	public void set_ContextMenuBackgroundColor(Color value) { }

	public void set_ContextMenuSeparatorColor(Color value) { }

	public void set_ContextMenuTextColor(Color value) { }

	public void set_DefaultFileIcon(Sprite value) { }

	public void set_DeletePanelBackground(Sprite value) { }

	public void set_DeletePanelBackgroundColor(Color value) { }

	public void set_DeletePanelTextColor(Color value) { }

	public void set_DriveIcon(Sprite value) { }

	public void set_DropdownArrow(Sprite value) { }

	public void set_DropdownArrowColor(Color value) { }

	public void set_DropdownBackground(Sprite value) { }

	public void set_DropdownCheckmark(Sprite value) { }

	public void set_DropdownCheckmarkColor(Color value) { }

	public void set_DropdownColor(Color value) { }

	public void set_DropdownTextColor(Color value) { }

	public void set_FileAlternatingBackgroundColor(Color value) { }

	public void set_FileHeight(float value) { }

	public void set_FileHoveredBackgroundColor(Color value) { }

	public void set_FileIconsPadding(float value) { }

	public void set_FileMultiSelectionToggleOffIcon(Sprite value) { }

	public void set_FileMultiSelectionToggleOnIcon(Sprite value) { }

	public void set_FileNormalBackgroundColor(Color value) { }

	public void set_FileNormalTextColor(Color value) { }

	public void set_FileSelectedBackgroundColor(Color value) { }

	public void set_FileSelectedTextColor(Color value) { }

	public void set_FilesListColor(Color value) { }

	public void set_FilesVerticalSeparatorColor(Color value) { }

	public void set_FiletypeIcons(FiletypeIcon[] value) { }

	public void set_FolderIcon(Sprite value) { }

	public void set_Font(Font value) { }

	public void set_FontSize(int value) { }

	public void set_HeaderBackButton(Sprite value) { }

	public void set_HeaderButtonsColor(Color value) { }

	public void set_HeaderContextMenuButton(Sprite value) { }

	public void set_HeaderForwardButton(Sprite value) { }

	public void set_HeaderUpButton(Sprite value) { }

	public void set_InputFieldBackground(Sprite value) { }

	public void set_InputFieldCaretColor(Color value) { }

	public void set_InputFieldInvalidBackgroundColor(Color value) { }

	public void set_InputFieldNormalBackgroundColor(Color value) { }

	public void set_InputFieldPlaceholderTextColor(Color value) { }

	public void set_InputFieldSelectedTextColor(Color value) { }

	public void set_InputFieldTextColor(Color value) { }

	public void set_ScrollbarBackgroundColor(Color value) { }

	public void set_ScrollbarColor(Color value) { }

	public void set_TitleBackgroundColor(Color value) { }

	public void set_TitleTextColor(Color value) { }

	public void set_ToggleBackground(Sprite value) { }

	public void set_ToggleCheckmark(Sprite value) { }

	public void set_ToggleCheckmarkColor(Color value) { }

	public void set_ToggleColor(Color value) { }

	public void set_ToggleTextColor(Color value) { }

	public void set_WindowColor(Color value) { }

	public void set_WindowResizeGizmo(Sprite value) { }

	public void set_WindowResizeGizmoColor(Color value) { }

}

