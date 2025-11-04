namespace Uncapped.ObjectiveFramework;

public class HighlightStyles : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		public float width; //Field offset: 0x10
		public float height; //Field offset: 0x14
		public Vector3 position; //Field offset: 0x18

		public <>c__DisplayClass5_0() { }

		internal void <StartHighLight>b__0(AsyncOperationHandle<GameObject> obj) { }

	}

	private UIContainer _highLighterContainer; //Field offset: 0x20
	private List<AsyncOperationHandle`1<GameObject>> _activeHighlights; //Field offset: 0x28

	public RectTransform Root
	{
		 get { } //Length: 29
	}

	public HighlightStyles() { }

	public void EndHighLight() { }

	public RectTransform get_Root() { }

	public void Hide() { }

	public void Init() { }

	public void Show() { }

	public void StartHighLight(AssetReference highlightAsset, float width, float height, Vector3 position) { }

}

