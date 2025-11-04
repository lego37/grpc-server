namespace Uncapped;

[CreateAssetMenu(fileName = "UICompassColorData", menuName = "Scriptable Objects/UI/UI Compass Color", order = 1)]
public class UICompassColorData : ScriptableObject
{
	public Color HiddenColor; //Field offset: 0x18
	public Color ShownColor; //Field offset: 0x28
	public AnimationCurve ShowCurve; //Field offset: 0x38

	public UICompassColorData() { }

}

