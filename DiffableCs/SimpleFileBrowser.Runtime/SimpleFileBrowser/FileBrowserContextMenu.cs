namespace SimpleFileBrowser;

public class FileBrowserContextMenu : MonoBehaviour
{
	[SerializeField]
	private FileBrowser fileBrowser; //Field offset: 0x20
	[SerializeField]
	private RectTransform rectTransform; //Field offset: 0x28
	[SerializeField]
	private Button selectAllButton; //Field offset: 0x30
	[SerializeField]
	private Button deselectAllButton; //Field offset: 0x38
	[SerializeField]
	private Button createFolderButton; //Field offset: 0x40
	[SerializeField]
	private Button deleteButton; //Field offset: 0x48
	[SerializeField]
	private Button renameButton; //Field offset: 0x50
	[SerializeField]
	private GameObject selectAllButtonSeparator; //Field offset: 0x58
	[SerializeField]
	private Text[] allButtonTexts; //Field offset: 0x60
	[SerializeField]
	private Image[] allButtonSeparators; //Field offset: 0x68
	[SerializeField]
	private float minDistanceToEdges; //Field offset: 0x70

	public FileBrowserContextMenu() { }

	internal void Hide() { }

	public void OnCreateFolderButtonClicked() { }

	public void OnDeleteButtonClicked() { }

	public void OnDeselectAllButtonClicked() { }

	public void OnRenameButtonClicked() { }

	public void OnSelectAllButtonClicked() { }

	internal void RefreshSkin(UISkin skin) { }

	internal void Show(bool selectAllButtonVisible, bool deselectAllButtonVisible, bool deleteButtonVisible, bool renameButtonVisible, Vector2 position, bool isMoreOptionsMenu) { }

}

