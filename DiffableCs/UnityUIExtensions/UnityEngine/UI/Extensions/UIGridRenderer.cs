namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/Primitives/UIGridRenderer")]
public class UIGridRenderer : UILineRenderer
{
	[SerializeField]
	private int m_GridColumns; //Field offset: 0x130
	[SerializeField]
	private int m_GridRows; //Field offset: 0x134

	public int GridColumns
	{
		 get { } //Length: 7
		 set { } //Length: 32
	}

	public int GridRows
	{
		 get { } //Length: 7
		 set { } //Length: 32
	}

	public UIGridRenderer() { }

	public int get_GridColumns() { }

	public int get_GridRows() { }

	protected virtual void OnPopulateMesh(VertexHelper vh) { }

	public void set_GridColumns(int value) { }

	public void set_GridRows(int value) { }

}

