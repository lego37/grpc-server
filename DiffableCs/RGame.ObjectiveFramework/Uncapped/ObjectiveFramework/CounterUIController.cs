namespace Uncapped.ObjectiveFramework;

[Inspectable]
public class CounterUIController : MonoBehaviour
{
	public GameObject HighlightSmallAntiBig; //Field offset: 0x20
	public GameObject HighlightBigSplash; //Field offset: 0x28
	public GameObject HighlightSplashSmall; //Field offset: 0x30
	public GameObject HighlightAntiBigBig; //Field offset: 0x38

	public CounterUIController() { }

	public void Highlight(UICounterSquareEnum side) { }

	public void ResetAll() { }

}

