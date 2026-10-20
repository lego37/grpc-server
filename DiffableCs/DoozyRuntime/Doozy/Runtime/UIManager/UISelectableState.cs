namespace Doozy.Runtime.UIManager;

public struct UISelectableState
{
	[SerializeField]
	private UISelectionState StateType; //Field offset: 0x0
	[SerializeField]
	private ModyEvent StateEvent; //Field offset: 0x8

	public ModyEvent stateEvent
	{
		 get { } //Length: 5
	}

	public UISelectionState stateType
	{
		 get { } //Length: 3
	}

	public UISelectableState(UISelectionState type) { }

	public ModyEvent get_stateEvent() { }

	public UISelectionState get_stateType() { }

}

