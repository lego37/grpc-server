namespace Uncapped.ObjectiveFramework;

[Inspectable]
public class ObjectiveUIController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass37_0
	{
		public int indexContext; //Field offset: 0x10
		public ObjectiveUIController <>4__this; //Field offset: 0x18

		public <>c__DisplayClass37_0() { }

		internal Vector2 <SetPointerPosition>b__0() { }

		internal void <SetPointerPosition>b__1(Vector2 x) { }

	}

	internal enum HighlightArrowDirection
	{
		None = 0,
		LeftSide_LeftArrow = 1,
		LeftSide_RightArrow = 2,
		RightSide_LeftArrow = 3,
		RightSide_RightArrow = 4,
	}

	public UIContainer FaderContainer; //Field offset: 0x20
	private HighlightStyles _highlighter; //Field offset: 0x28
	public UIContainer PointerContainer; //Field offset: 0x30
	private UILineRenderer _pointerLineRenderer; //Field offset: 0x38
	private Vector2[] _originalLines; //Field offset: 0x40
	private Vector2[] _tweenGoalLines; //Field offset: 0x48
	protected UIElementFlag _elementFlag; //Field offset: 0x50
	private bool _enableFader; //Field offset: 0x58
	public UIContainer UIOnLocationRoot; //Field offset: 0x60
	public UIContainer ObjectiveBox; //Field offset: 0x68
	public ReactorController ObjectiveRefreshAnimation; //Field offset: 0x70
	public TextMeshProUGUI Title; //Field offset: 0x78
	public RectTransform Pointer; //Field offset: 0x80
	public AssetReference TaskPrefab; //Field offset: 0x88
	public RectTransform TaskStackTarget; //Field offset: 0x90
	public UIButton ReadyButton; //Field offset: 0x98
	[CompilerGenerated]
	private Action ReadyAcknowledged; //Field offset: 0xA0
	public PlayableDirector Director; //Field offset: 0xA8
	public GameObject CounterUI; //Field offset: 0xB0
	private CounterUIController _counterUIController; //Field offset: 0xB8
	public GameObject ResourceUIHighlight; //Field offset: 0xC0
	public GameObject HighlightArrowLeftLeft; //Field offset: 0xC8
	public GameObject HighlightArrowLeftRight; //Field offset: 0xD0
	public GameObject HighlightArrowRightLeft; //Field offset: 0xD8
	public GameObject HighlightArrowRightRight; //Field offset: 0xE0
	public UITutorialTipController TutorialTipController; //Field offset: 0xE8
	protected bool _forceHideElements; //Field offset: 0xF0
	public UIDirectionalIndicator UIIndicator; //Field offset: 0xF8
	private Sequence _pointerLineSequence; //Field offset: 0x100
	private HighlightArrowDirection _highlightArrowDirection; //Field offset: 0x108

	public event Action ReadyAcknowledged
	{
		[CompilerGenerated]
		 add { } //Length: 235
		[CompilerGenerated]
		 remove { } //Length: 235
	}

	public ObjectiveUIController() { }

	[CompilerGenerated]
	public void add_ReadyAcknowledged(Action value) { }

	public ValueTuple<Single, Single, Vector3> CalculateFocusParams(RectTransform reactToFocus) { }

	public void ClearTutorialTips() { }

	public void EnableReadyButton() { }

	public void EndFocus() { }

	public override void ForceHideAllElementsExceptFader() { }

	public AsyncOperationHandle<GameObject> GetTaskHandle() { }

	public void HideAllElementExceptFader() { }

	public void HideCounterHighlight() { }

	public void HideFader() { }

	public void HideHightLight() { }

	public void HideObjective() { }

	public void HidePointer() { }

	public void HideTutorialTip() { }

	public void HighlightCounter(UICounterSquareEnum side) { }

	public void Init(Camera uicamera, Camera sceneCamera, CanvasScaler canvasScaler, bool enableFader) { }

	public void RaiseReadyAcknowledged() { }

	[CompilerGenerated]
	public void remove_ReadyAcknowledged(Action value) { }

	public void SetElementFlag(UIElementFlag flag) { }

	public void SetHighLight(TutorialTipHighlightElement element) { }

	public void SetHighLight(AbilityButtonMapping button) { }

	public void SetHighlightResources(bool active) { }

	public void SetPointerArrowDirection(HighlightArrowDirection direction) { }

	public void SetPointerArrowPoisition(RectTransform transform) { }

	public void SetPointerPosition(Vector3 position) { }

	public void SetTutorialTip(LocalizedString text) { }

	public void ShowAllElements() { }

	public void ShowFader() { }

	public void ShowHighLight() { }

	public void ShowObjective() { }

	public void ShowPoint() { }

	public void ShowTutorialTip() { }

	public void StartFocus(UIFocusContextValues focusInfo) { }

	protected void Update() { }

}

