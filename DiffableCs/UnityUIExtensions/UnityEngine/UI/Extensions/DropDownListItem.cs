namespace UnityEngine.UI.Extensions;

public class DropDownListItem
{
	[SerializeField]
	private string _caption; //Field offset: 0x10
	[SerializeField]
	private Sprite _image; //Field offset: 0x18
	[SerializeField]
	private bool _isDisabled; //Field offset: 0x20
	[SerializeField]
	private string _id; //Field offset: 0x28
	public UnityAction OnSelect; //Field offset: 0x30
	internal UnityAction OnUpdate; //Field offset: 0x38

	public string Caption
	{
		 get { } //Length: 5
		 set { } //Length: 103
	}

	public string ID
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	public Sprite Image
	{
		 get { } //Length: 5
		 set { } //Length: 103
	}

	public bool IsDisabled
	{
		 get { } //Length: 5
		 set { } //Length: 25
	}

	public DropDownListItem(string caption = "", string inId = "", Sprite image = null, bool disabled = false, UnityAction onSelect = null) { }

	public string get_Caption() { }

	public string get_ID() { }

	public Sprite get_Image() { }

	public bool get_IsDisabled() { }

	public void set_Caption(string value) { }

	public void set_ID(string value) { }

	public void set_Image(Sprite value) { }

	public void set_IsDisabled(bool value) { }

}

