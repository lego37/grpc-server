namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/TextPic")]
[ExecuteInEditMode]
public class TextPic : TMP_Text, IPointerClickHandler, IEventSystemHandler, IPointerExitHandler, IPointerEnterHandler, ISelectHandler
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<Image> <>9__48_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <UpdateQuadImage>b__48_0(Image image) { }

	}

	internal class HrefClickEvent : UnityEvent<String>
	{

		public HrefClickEvent() { }

	}

	internal class HrefInfo
	{
		public int startIndex; //Field offset: 0x10
		public int endIndex; //Field offset: 0x14
		public string name; //Field offset: 0x18
		public readonly List<Rect> boxes; //Field offset: 0x20

		public HrefInfo() { }

	}

	internal struct IconName
	{
		public string name; //Field offset: 0x0
		public Sprite sprite; //Field offset: 0x8
		public Vector2 offset; //Field offset: 0x10
		public Vector2 scale; //Field offset: 0x18

	}

	private static readonly Regex s_Regex; //Field offset: 0x0
	private static readonly Regex s_HrefRegex; //Field offset: 0x8
	private static readonly StringBuilder s_TextBuilder; //Field offset: 0x10
	private static readonly Regex remove_Regex; //Field offset: 0x18
	public IconName[] inspectorIconList; //Field offset: 0x6D0
	[Tooltip("Global scaling factor for all images")]
	public float ImageScalingFactor; //Field offset: 0x6D8
	public string hyperlinkColor; //Field offset: 0x6E0
	public Vector2 imageOffset; //Field offset: 0x6E8
	public bool isCreating_m_HrefInfos; //Field offset: 0x6F0
	[SerializeField]
	private HrefClickEvent m_OnHrefClick; //Field offset: 0x6F8
	private readonly List<Image> m_ImagesPool; //Field offset: 0x700
	private readonly List<GameObject> culled_ImagesPool; //Field offset: 0x708
	private bool clearImages; //Field offset: 0x710
	private object thisLock; //Field offset: 0x718
	private readonly List<Int32> m_ImagesVertexIndex; //Field offset: 0x720
	private string fixedString; //Field offset: 0x728
	private bool updateQuad; //Field offset: 0x730
	private string m_OutputText; //Field offset: 0x738
	private Button button; //Field offset: 0x740
	private bool selected; //Field offset: 0x748
	private List<Vector2> positions; //Field offset: 0x750
	private string previousText; //Field offset: 0x758
	private readonly List<HrefInfo> m_HrefInfos; //Field offset: 0x760
	private MatchCollection matches; //Field offset: 0x768
	private MatchCollection href_matches; //Field offset: 0x770
	private MatchCollection removeCharacters; //Field offset: 0x778
	private int picIndex; //Field offset: 0x780
	private int vertIndex; //Field offset: 0x784
	private bool usesNewRendering; //Field offset: 0x788
	private List<Int32> indexes; //Field offset: 0x790
	private int charactersRemoved; //Field offset: 0x798
	private int startCharactersRemoved; //Field offset: 0x79C
	private int endCharactersRemoved; //Field offset: 0x7A0
	private int count; //Field offset: 0x7A4
	private int indexText; //Field offset: 0x7A8
	private string originalText; //Field offset: 0x7B0
	private UIVertex vert; //Field offset: 0x7B8
	private Vector2 lp; //Field offset: 0x824

	public HrefClickEvent onHrefClick
	{
		 get { } //Length: 8
		 set { } //Length: 82
	}

	public bool Selected
	{
		 get { } //Length: 8
		 set { } //Length: 7
	}

	private static TextPic() { }

	public TextPic() { }

	public HrefClickEvent get_onHrefClick() { }

	public bool get_Selected() { }

	protected string GetOutputText() { }

	private void LateUpdate() { }

	public void OnDeselect(BaseEventData eventData) { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	public override void OnHrefClick(string hrefName) { }

	public override void OnPointerClick(PointerEventData eventData) { }

	public override void OnPointerEnter(PointerEventData eventData) { }

	public override void OnPointerExit(PointerEventData eventData) { }

	protected virtual void OnPopulateMesh(VertexHelper toFill) { }

	public override void OnSelect(BaseEventData eventData) { }

	private void Reset_m_HrefInfos() { }

	public void ResetIconList() { }

	public void set_onHrefClick(HrefClickEvent value) { }

	public void set_Selected(bool value) { }

	public virtual void SetVerticesDirty() { }

	private void Start() { }

	protected void UpdateQuadImage() { }

}

