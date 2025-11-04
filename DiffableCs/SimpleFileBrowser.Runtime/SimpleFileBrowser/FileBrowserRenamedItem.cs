namespace SimpleFileBrowser;

public class FileBrowserRenamedItem : MonoBehaviour
{
	internal sealed class OnRenameCompleted : MulticastDelegate
	{

		public OnRenameCompleted(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(string filename, AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		public override void Invoke(string filename) { }

	}

	[SerializeField]
	private Image background; //Field offset: 0x20
	[SerializeField]
	private Image icon; //Field offset: 0x28
	[SerializeField]
	private InputField nameInputField; //Field offset: 0x30
	private OnRenameCompleted onRenameCompleted; //Field offset: 0x38
	private RectTransform m_transform; //Field offset: 0x40

	public InputField InputField
	{
		 get { } //Length: 5
	}

	public RectTransform TransformComponent
	{
		 get { } //Length: 464
	}

	public FileBrowserRenamedItem() { }

	public InputField get_InputField() { }

	public RectTransform get_TransformComponent() { }

	private void LateUpdate() { }

	public void OnInputFieldEndEdit(string filename) { }

	public void Show(string initialFilename, Color backgroundColor, Sprite icon, OnRenameCompleted onRenameCompleted) { }

}

