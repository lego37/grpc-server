namespace Uncapped.ObjectiveFramework;

public class UITutorialTipController : MonoBehaviour
{
	public GameObject HighlightButton_Core; //Field offset: 0x20
	public GameObject HighlightButton_SelectAll; //Field offset: 0x28
	public GameObject HighlightFunds; //Field offset: 0x30
	public GameObject TutorialTip; //Field offset: 0x38
	public LocalizeStringEvent TutorialTipText; //Field offset: 0x40
	public List<GameObject> HighlightButton_Abilities; //Field offset: 0x48
	private List<GameObject> _currentHighlights; //Field offset: 0x50

	public UITutorialTipController() { }

	public void ClearAll() { }

	public void HideHighlights() { }

	public void HideTutorialTip() { }

	public void SetHighlightBuildMenu() { }

	public void SetHighlightButton(AbilityButtonMapping button) { }

	public void SetHighlightSelectAll() { }

	public void SetHighlightTarget(TutorialTipHighlightElement element) { }

	public void SetTutorialTip(LocalizedString text) { }

	private void SetTutorialTipPosition(TutorialTipPosition position) { }

	public void ShowHighlights() { }

	public void ShowTutorialTip() { }

}

