namespace SimpleFileBrowser;

[RequireComponent(typeof(RectTransform))]
public class ListItem : MonoBehaviour
{
	[CompilerGenerated]
	private object <Tag>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private int <Position>k__BackingField; //Field offset: 0x28
	private IListViewAdapter adapter; //Field offset: 0x30

	public int Position
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public object Tag
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public ListItem() { }

	[CompilerGenerated]
	public int get_Position() { }

	[CompilerGenerated]
	public object get_Tag() { }

	public void OnClick() { }

	[CompilerGenerated]
	public void set_Position(int value) { }

	[CompilerGenerated]
	public void set_Tag(object value) { }

	internal void SetAdapter(IListViewAdapter listView) { }

}

