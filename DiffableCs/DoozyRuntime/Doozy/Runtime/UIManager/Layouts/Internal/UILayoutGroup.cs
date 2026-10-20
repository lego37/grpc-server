namespace Doozy.Runtime.UIManager.Layouts.Internal;

[DisallowMultipleComponent]
[ExecuteAlways]
[RequireComponent(typeof(RectTransform))]
public abstract class UILayoutGroup : LayoutGroup
{

	public static UIManagerInputSettings inputSettings
	{
		 get { } //Length: 53
	}

	protected UILayoutGroup() { }

	public static UIManagerInputSettings get_inputSettings() { }

}

