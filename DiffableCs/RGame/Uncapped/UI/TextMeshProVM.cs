namespace Uncapped.UI;

[RequireComponent(typeof(TMP_Text))]
public class TextMeshProVM : ViewModel
{
	private TMP_Text _textComponent; //Field offset: 0x50
	private bool _isTextTruncated; //Field offset: 0x58
	private string _text; //Field offset: 0x60

	public private bool IsTextTruncated
	{
		 get { } //Length: 5
		private set { } //Length: 146
	}

	public private string Text
	{
		 get { } //Length: 5
		private set { } //Length: 145
	}

	public TextMeshProVM() { }

	public virtual void Create() { }

	public bool get_IsTextTruncated() { }

	public string get_Text() { }

	public virtual void Initialize() { }

	private void OnTextChanged(object obj) { }

	private void RefreshViewModel() { }

	public virtual void Release() { }

	private void set_IsTextTruncated(bool value) { }

	private void set_Text(string value) { }

}

