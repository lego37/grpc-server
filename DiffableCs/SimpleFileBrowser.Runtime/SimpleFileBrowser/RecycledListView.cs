namespace SimpleFileBrowser;

[RequireComponent(typeof(ScrollRect))]
public class RecycledListView : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
{
	[SerializeField]
	private FileBrowser fileBrowser; //Field offset: 0x20
	[SerializeField]
	private RectTransform viewportTransform; //Field offset: 0x28
	[SerializeField]
	private RectTransform contentTransform; //Field offset: 0x30
	private float itemHeight; //Field offset: 0x38
	private float _1OverItemHeight; //Field offset: 0x3C
	private float viewportHeight; //Field offset: 0x40
	private readonly Dictionary<Int32, ListItem> items; //Field offset: 0x48
	private readonly Stack<ListItem> pooledItems; //Field offset: 0x50
	private IListViewAdapter adapter; //Field offset: 0x58
	private int currentTopIndex; //Field offset: 0x60
	private int currentBottomIndex; //Field offset: 0x64

	public RecycledListView() { }

	[CompilerGenerated]
	private void <Start>b__11_0(Vector2 pos) { }

	private void CreateItemAtIndex(int index) { }

	private void CreateItemsBetweenIndices(int topIndex, int bottomIndex) { }

	private void DestroyItemsBetweenIndices(int topIndex, int bottomIndex) { }

	public override void OnPointerClick(PointerEventData eventData) { }

	public void OnSkinRefreshed() { }

	public void OnViewportDimensionsChanged() { }

	public void SetAdapter(IListViewAdapter adapter) { }

	private void Start() { }

	private void UpdateItemContentsBetweenIndices(int topIndex, int bottomIndex) { }

	private void UpdateItemsInTheList(bool updateAllVisibleItems = false) { }

	public void UpdateList() { }

}

