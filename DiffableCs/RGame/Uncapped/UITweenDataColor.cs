namespace Uncapped;

[CreateAssetMenu(fileName = "UITweenDataColor", menuName = "Scriptable Objects/UI/UI Tween Color", order = 1)]
public class UITweenDataColor : UITweenDataGeneric<Color>
{
	[SerializeReference]
	public OptionalValueColor From; //Field offset: 0x38

	public UITweenDataColor() { }

}

