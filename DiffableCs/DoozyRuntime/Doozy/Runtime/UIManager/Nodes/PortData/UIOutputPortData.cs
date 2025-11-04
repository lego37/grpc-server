namespace Doozy.Runtime.UIManager.Nodes.PortData;

public class UIOutputPortData
{
	internal enum TriggerCondition
	{
		TimeDelay = 0,
		Signal = 1,
		UIButton = 2,
		UIToggle = 3,
		UIView = 4,
	}

	public TriggerCondition Trigger; //Field offset: 0x10
	public float TimeDelay; //Field offset: 0x14
	public SignalPayload SignalPayload; //Field offset: 0x18
	public UIButtonId ButtonId; //Field offset: 0x20
	public UIToggleId ToggleId; //Field offset: 0x28
	public CommandToggle CommandToggle; //Field offset: 0x30
	public UIViewId ViewId; //Field offset: 0x38
	public CommandShowHide CommandShowHide; //Field offset: 0x40

	public bool allViews
	{
		 get { } //Length: 68
	}

	public bool isBackButton
	{
		 get { } //Length: 140
	}

	public bool viewsCategory
	{
		 get { } //Length: 53
	}

	public UIOutputPortData() { }

	public bool get_allViews() { }

	public bool get_isBackButton() { }

	public bool get_viewsCategory() { }

	public virtual string ToString() { }

}

