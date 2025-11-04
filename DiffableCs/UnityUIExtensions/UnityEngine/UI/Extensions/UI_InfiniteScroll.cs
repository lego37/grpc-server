namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/UI Infinite Scroll")]
public class UI_InfiniteScroll : MonoBehaviour
{
	[Tooltip("If false, will Init automatically, otherwise you need to call Init() method")]
	public bool InitByUser; //Field offset: 0x20
	protected ScrollRect _scrollRect; //Field offset: 0x28
	private ContentSizeFitter _contentSizeFitter; //Field offset: 0x30
	private VerticalLayoutGroup _verticalLayoutGroup; //Field offset: 0x38
	private HorizontalLayoutGroup _horizontalLayoutGroup; //Field offset: 0x40
	private GridLayoutGroup _gridLayoutGroup; //Field offset: 0x48
	protected bool _isVertical; //Field offset: 0x50
	protected bool _isHorizontal; //Field offset: 0x51
	private bool _hasDisabledGridComponents; //Field offset: 0x52
	protected List<RectTransform> items; //Field offset: 0x58
	private Vector2 _newAnchoredPosition; //Field offset: 0x60
	private Vector2 _threshold; //Field offset: 0x68
	private int _itemCount; //Field offset: 0x70

	public UI_InfiniteScroll() { }

	protected override void Awake() { }

	private void DisableGridComponents() { }

	public void Init() { }

	public void OnScroll(Vector2 pos) { }

	private void SetItems() { }

	public override void SetNewItems(ref List<Transform>& newItems) { }

}

