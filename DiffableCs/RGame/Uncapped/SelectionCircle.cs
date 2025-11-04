namespace Uncapped;

public class SelectionCircle : BaseSelectionCircle
{
	[HideInInspector]
	public float TargetBeingConfirmedStartTime; //Field offset: 0x78
	[HideInInspector]
	public bool WasTargeted; //Field offset: 0x7C
	[HideInInspector]
	public bool WasSelected; //Field offset: 0x7D

	public float ConfirmationCirclePlayDuration
	{
		 get { } //Length: 28
	}

	public SelectionCircle() { }

	public float get_ConfirmationCirclePlayDuration() { }

}

