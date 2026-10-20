namespace Flexalon;

[AddComponentMenu("Flexalon/Flexalon Grid Layout")]
[HelpURL("https://www.flexalon.com/docs/gridLayout")]
public class FlexalonGridLayout : LayoutBase
{
	private class CellDict : FlexalonDict<Vector3Int, TransformList>
	{

		public CellDict() { }

	}

	internal enum CellSizeTypes
	{
		Fill = 0,
		Fixed = 1,
	}

	internal enum CellTypes
	{
		Rectangle = 0,
		Hexagonal = 1,
	}

	private class TransformList
	{
		public List<Transform> Items; //Field offset: 0x10

		public TransformList() { }

	}

	[SerializeField]
	private CellTypes _cellType; //Field offset: 0x30
	[Min(1)]
	[SerializeField]
	private uint _columns; //Field offset: 0x34
	[Min(1)]
	[SerializeField]
	private uint _rows; //Field offset: 0x38
	[Min(1)]
	[SerializeField]
	private uint _layers; //Field offset: 0x3C
	[SerializeField]
	private Direction _columnDirection; //Field offset: 0x40
	[SerializeField]
	private Direction _rowDirection; //Field offset: 0x44
	[SerializeField]
	private Direction _layerDirection; //Field offset: 0x48
	[SerializeField]
	private CellSizeTypes _columnSizeType; //Field offset: 0x4C
	[Min(0)]
	[SerializeField]
	private float _columnSize; //Field offset: 0x50
	[SerializeField]
	private CellSizeTypes _rowSizeType; //Field offset: 0x54
	[Min(0)]
	[SerializeField]
	private float _rowSize; //Field offset: 0x58
	[SerializeField]
	private CellSizeTypes _layerSizeType; //Field offset: 0x5C
	[Min(0)]
	[SerializeField]
	private float _layerSize; //Field offset: 0x60
	[SerializeField]
	private float _columnSpacing; //Field offset: 0x64
	[SerializeField]
	private float _rowSpacing; //Field offset: 0x68
	[SerializeField]
	private float _layerSpacing; //Field offset: 0x6C
	[SerializeField]
	private Align _horizontalAlign; //Field offset: 0x70
	[SerializeField]
	private Align _verticalAlign; //Field offset: 0x74
	[SerializeField]
	private Align _depthAlign; //Field offset: 0x78
	[HideInInspector]
	[SerializeField]
	private CellDict _cellToChildren; //Field offset: 0x80
	private Dictionary<Transform, Vector3Int> _childToCell; //Field offset: 0x88

	public CellTypes CellType
	{
		 get { } //Length: 4
		 set { } //Length: 92
	}

	public Direction ColumnDirection
	{
		 get { } //Length: 4
		 set { } //Length: 92
	}

	public uint Columns
	{
		 get { } //Length: 4
		 set { } //Length: 135
	}

	public float ColumnSize
	{
		 get { } //Length: 6
		 set { } //Length: 110
	}

	public CellSizeTypes ColumnSizeType
	{
		 get { } //Length: 4
		 set { } //Length: 92
	}

	public float ColumnSpacing
	{
		 get { } //Length: 6
		 set { } //Length: 96
	}

	public Align DepthAlign
	{
		 get { } //Length: 4
		 set { } //Length: 92
	}

	public Align HorizontalAlign
	{
		 get { } //Length: 4
		 set { } //Length: 92
	}

	public Direction LayerDirection
	{
		 get { } //Length: 4
		 set { } //Length: 92
	}

	public uint Layers
	{
		 get { } //Length: 4
		 set { } //Length: 135
	}

	public float LayerSizeSize
	{
		 get { } //Length: 6
		 set { } //Length: 110
	}

	public CellSizeTypes LayerSizeType
	{
		 get { } //Length: 4
		 set { } //Length: 92
	}

	public float LayerSpacing
	{
		 get { } //Length: 6
		 set { } //Length: 96
	}

	public Direction RowDirection
	{
		 get { } //Length: 4
		 set { } //Length: 92
	}

	public uint Rows
	{
		 get { } //Length: 4
		 set { } //Length: 135
	}

	public float RowSize
	{
		 get { } //Length: 6
		 set { } //Length: 110
	}

	public CellSizeTypes RowSizeType
	{
		 get { } //Length: 4
		 set { } //Length: 92
	}

	public float RowSpacing
	{
		 get { } //Length: 6
		 set { } //Length: 96
	}

	public Align VerticalAlign
	{
		 get { } //Length: 4
		 set { } //Length: 92
	}

	public FlexalonGridLayout() { }

	public virtual void Arrange(FlexalonNode node, Vector3 layoutSize) { }

	private void DrawHexagon(Vector3 position, Vector3Int axes, Vector3 cellSize) { }

	private void DrawRectangle(Vector3 position, Vector3Int axes, Vector3 cellSize) { }

	public CellTypes get_CellType() { }

	public Direction get_ColumnDirection() { }

	public uint get_Columns() { }

	public float get_ColumnSize() { }

	public CellSizeTypes get_ColumnSizeType() { }

	public float get_ColumnSpacing() { }

	public Align get_DepthAlign() { }

	public Align get_HorizontalAlign() { }

	public Direction get_LayerDirection() { }

	public uint get_Layers() { }

	public float get_LayerSizeSize() { }

	public CellSizeTypes get_LayerSizeType() { }

	public float get_LayerSpacing() { }

	public Direction get_RowDirection() { }

	public uint get_Rows() { }

	public float get_RowSize() { }

	public CellSizeTypes get_RowSizeType() { }

	public float get_RowSpacing() { }

	public Align get_VerticalAlign() { }

	private Vector3Int GetAxes() { }

	private Vector3 GetCellSize(Vector3Int axes, Vector3 layoutSize) { }

	private CellSizeTypes[] GetCellSizeTypes() { }

	public Transform GetChildAt(int column, int row, int layer = 0) { }

	public Transform[] GetChildrenAt(int column, int row, int layer = 0) { }

	private float GetColumnSize(float availableColumnSize) { }

	private Vector3 GetGridSize(Vector3Int axes, Vector3 cellSize) { }

	private float GetLayerSize(float availableColumnSize) { }

	private Vector3 GetPosition(Vector3Int cell, Vector3Int axes, Vector3 cellSize, Vector3 gridSize) { }

	private float GetRowSize(float availableRowSize) { }

	public virtual Bounds Measure(FlexalonNode node, Vector3 size, Vector3 min, Vector3 max) { }

	private void OnDrawGizmosSelected() { }

	private void PositionChild(FlexalonNode child, Vector3Int cell, Vector3Int axes, Vector3 cellSize, Vector3 gridSize) { }

	public void set_CellType(CellTypes value) { }

	public void set_ColumnDirection(Direction value) { }

	public void set_Columns(uint value) { }

	public void set_ColumnSize(float value) { }

	public void set_ColumnSizeType(CellSizeTypes value) { }

	public void set_ColumnSpacing(float value) { }

	public void set_DepthAlign(Align value) { }

	public void set_HorizontalAlign(Align value) { }

	public void set_LayerDirection(Direction value) { }

	public void set_Layers(uint value) { }

	public void set_LayerSizeSize(float value) { }

	public void set_LayerSizeType(CellSizeTypes value) { }

	public void set_LayerSpacing(float value) { }

	public void set_RowDirection(Direction value) { }

	public void set_Rows(uint value) { }

	public void set_RowSize(float value) { }

	public void set_RowSizeType(CellSizeTypes value) { }

	public void set_RowSpacing(float value) { }

	public void set_VerticalAlign(Align value) { }

	private void SetCell(Vector3Int cell, Transform child) { }

	private void UpdateCells() { }

}

