namespace UnityEngine.UI.Extensions;

[AddComponentMenu("Layout/Extensions/Tile Size Fitter")]
[ExecuteInEditMode]
[Obsolete("TileSizeFitter will be deprecated in next version as Unity has disabled this feature")]
[RequireComponent(typeof(RectTransform))]
public class TileSizeFitter : UIBehaviour, ILayoutSelfController, ILayoutController
{
	[SerializeField]
	private Vector2 m_Border; //Field offset: 0x20
	[SerializeField]
	private Vector2 m_TileSize; //Field offset: 0x28
	private RectTransform m_Rect; //Field offset: 0x30
	private DrivenRectTransformTracker m_Tracker; //Field offset: 0x38

	public Vector2 Border
	{
		 get { } //Length: 19
		 set { } //Length: 117
	}

	private RectTransform rectTransform
	{
		private get { } //Length: 325
	}

	public Vector2 TileSize
	{
		 get { } //Length: 19
		 set { } //Length: 117
	}

	public TileSizeFitter() { }

	public Vector2 get_Border() { }

	private RectTransform get_rectTransform() { }

	public Vector2 get_TileSize() { }

	private Vector2 GetParentSize() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	protected virtual void OnRectTransformDimensionsChange() { }

	public void set_Border(Vector2 value) { }

	public void set_TileSize(Vector2 value) { }

	protected void SetDirty() { }

	public override void SetLayoutHorizontal() { }

	public override void SetLayoutVertical() { }

	private void UpdateRect() { }

}

