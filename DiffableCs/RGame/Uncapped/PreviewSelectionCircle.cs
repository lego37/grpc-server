namespace Uncapped;

public class PreviewSelectionCircle : BaseSelectionCircle
{
	[HideInInspector]
	public bool WasPreviewed; //Field offset: 0x78
	[HideInInspector]
	public float TargetConfirmedTime; //Field offset: 0x7C
	[HideInInspector]
	public float LastTargetConfirmedTime; //Field offset: 0x80
	[HideInInspector]
	public float CurrentConfirmationCircleSpeed; //Field offset: 0x84

	public float ConfirmationCircleRotationDeceleration
	{
		 get { } //Length: 28
	}

	public float ConfirmationCircleRotationSpeed
	{
		 get { } //Length: 28
	}

	public float PreviewCircleRotationSpeed
	{
		 get { } //Length: 28
	}

	protected virtual Vector3 ProjectorSize
	{
		 get { } //Length: 82
	}

	public PreviewSelectionCircle() { }

	public float get_ConfirmationCircleRotationDeceleration() { }

	public float get_ConfirmationCircleRotationSpeed() { }

	public float get_PreviewCircleRotationSpeed() { }

	protected virtual Vector3 get_ProjectorSize() { }

}

