namespace SimpleFileBrowser;

public class FileBrowserDeleteConfirmationPanel : MonoBehaviour
{
	internal sealed class OnDeletionConfirmed : MulticastDelegate
	{

		public OnDeletionConfirmed(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		public override void Invoke() { }

	}

	[SerializeField]
	private Text titleLabel; //Field offset: 0x20
	[SerializeField]
	private GameObject[] deletedItems; //Field offset: 0x28
	[SerializeField]
	private Image[] deletedItemIcons; //Field offset: 0x30
	[SerializeField]
	private Text[] deletedItemNames; //Field offset: 0x38
	[SerializeField]
	private GameObject deletedItemsRest; //Field offset: 0x40
	[SerializeField]
	private Text deletedItemsRestLabel; //Field offset: 0x48
	[SerializeField]
	private RectTransform yesButtonTransform; //Field offset: 0x50
	[SerializeField]
	private RectTransform noButtonTransform; //Field offset: 0x58
	[SerializeField]
	private float narrowScreenWidth; //Field offset: 0x60
	private OnDeletionConfirmed onDeletionConfirmed; //Field offset: 0x68

	public FileBrowserDeleteConfirmationPanel() { }

	private void LateUpdate() { }

	public void NoButtonClicked() { }

	internal void OnCanvasDimensionsChanged(Vector2 size) { }

	internal void RefreshSkin(UISkin skin) { }

	internal void Show(FileBrowser fileBrowser, List<FileSystemEntry> items, List<Int32> selectedItemIndices, OnDeletionConfirmed onDeletionConfirmed) { }

	public void YesButtonClicked() { }

}

