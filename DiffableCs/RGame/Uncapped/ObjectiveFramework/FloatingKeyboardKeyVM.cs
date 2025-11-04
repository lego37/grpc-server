namespace Uncapped.ObjectiveFramework;

public class FloatingKeyboardKeyVM : ViewModel<FloatingKeyboardKeyModel>
{
	[SerializeField]
	[Tooltip("Key Control Path Format is <Layout>{Usage}#(DisplayName)Name, E.g. \"<Keyboard>/leftCtrl\"")]
	private string _keyControlPath; //Field offset: 0x58
	public string KeyControlPath; //Field offset: 0x60
	[SerializeField]
	private GameObject _highLight; //Field offset: 0x68
	private string _displayName; //Field offset: 0x70

	public private string DisplayName
	{
		 get { } //Length: 5
		private set { } //Length: 145
	}

	public FloatingKeyboardKeyVM() { }

	public virtual void Create() { }

	public string get_DisplayName() { }

	public void HighlightIfMatches(InputActionReference targetKey) { }

	protected virtual void RefreshViewModel() { }

	private void set_DisplayName(string value) { }

}

