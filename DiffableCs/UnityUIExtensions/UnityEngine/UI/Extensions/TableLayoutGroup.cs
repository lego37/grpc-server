namespace UnityEngine.UI.Extensions;

[AddComponentMenu("Layout/Extensions/Table Layout Group")]
public class TableLayoutGroup : LayoutGroup
{
	internal enum Corner
	{
		UpperLeft = 0,
		UpperRight = 1,
		LowerLeft = 2,
		LowerRight = 3,
	}

	[SerializeField]
	protected Corner startCorner; //Field offset: 0x60
	[SerializeField]
	protected Single[] columnWidths; //Field offset: 0x68
	[SerializeField]
	protected float minimumRowHeight; //Field offset: 0x70
	[SerializeField]
	protected bool flexibleRowHeight; //Field offset: 0x74
	[SerializeField]
	protected float columnSpacing; //Field offset: 0x78
	[SerializeField]
	protected float rowSpacing; //Field offset: 0x7C
	private Single[] preferredRowHeights; //Field offset: 0x80

	public float ColumnSpacing
	{
		 get { } //Length: 6
		 set { } //Length: 75
	}

	public Single[] ColumnWidths
	{
		 get { } //Length: 5
		 set { } //Length: 81
	}

	public bool FlexibleRowHeight
	{
		 get { } //Length: 5
		 set { } //Length: 75
	}

	public float MinimumRowHeight
	{
		 get { } //Length: 6
		 set { } //Length: 75
	}

	public float RowSpacing
	{
		 get { } //Length: 6
		 set { } //Length: 75
	}

	public Corner StartCorner
	{
		 get { } //Length: 4
		 set { } //Length: 80
	}

	public TableLayoutGroup() { }

	public virtual void CalculateLayoutInputHorizontal() { }

	public virtual void CalculateLayoutInputVertical() { }

	public float get_ColumnSpacing() { }

	public Single[] get_ColumnWidths() { }

	public bool get_FlexibleRowHeight() { }

	public float get_MinimumRowHeight() { }

	public float get_RowSpacing() { }

	public Corner get_StartCorner() { }

	protected virtual void OnDisable() { }

	public void set_ColumnSpacing(float value) { }

	public void set_ColumnWidths(Single[] value) { }

	public void set_FlexibleRowHeight(bool value) { }

	public void set_MinimumRowHeight(float value) { }

	public void set_RowSpacing(float value) { }

	public void set_StartCorner(Corner value) { }

	public virtual void SetLayoutHorizontal() { }

	public virtual void SetLayoutVertical() { }

}

