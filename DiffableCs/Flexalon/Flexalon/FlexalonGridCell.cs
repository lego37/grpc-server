namespace Flexalon;

[AddComponentMenu("Flexalon/Flexalon Grid Cell")]
[HelpURL("https://www.flexalon.com/docs/gridLayout")]
public class FlexalonGridCell : FlexalonComponent
{
	[Min(0)]
	[SerializeField]
	private int _column; //Field offset: 0x30
	[Min(0)]
	[SerializeField]
	private int _row; //Field offset: 0x34
	[Min(0)]
	[SerializeField]
	private int _layer; //Field offset: 0x38

	public Vector3Int Cell
	{
		 get { } //Length: 21
		 set { } //Length: 57
	}

	public int Column
	{
		 get { } //Length: 4
		 set { } //Length: 19
	}

	public int Layer
	{
		 get { } //Length: 4
		 set { } //Length: 19
	}

	public int Row
	{
		 get { } //Length: 4
		 set { } //Length: 19
	}

	public FlexalonGridCell() { }

	public Vector3Int get_Cell() { }

	public int get_Column() { }

	public int get_Layer() { }

	public int get_Row() { }

	public void set_Cell(Vector3Int value) { }

	public void set_Column(int value) { }

	public void set_Layer(int value) { }

	public void set_Row(int value) { }

}

