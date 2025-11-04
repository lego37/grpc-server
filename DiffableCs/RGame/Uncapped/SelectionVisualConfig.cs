namespace Uncapped;

public class SelectionVisualConfig
{
	[Range(0, 360)]
	[SerializeField]
	[Tooltip("Controls how fast does the preview selection circle spins")]
	private float _previewCircleRotationSpeed; //Field offset: 0x10
	[Range(-1, 1)]
	[SerializeField]
	[Tooltip("Additional padding to apply to the preview selection circle relative to the unit radius/selection circle size")]
	private float _previewSelectionCirclePadding; //Field offset: 0x14
	[Range(0, 720)]
	[SerializeField]
	[Tooltip("Controls how fast does the ability confirmation circle spins")]
	private float _confirmationCircleRotationSpeed; //Field offset: 0x18
	[Range(0, 360)]
	[SerializeField]
	[Tooltip("How many degrees per second does the confirmation circle slow down by from its initial speed?")]
	private float _confirmationCircleRotationDeceleration; //Field offset: 0x1C
	[FormerlySerializedAs("_previewConfirmationCirclePlayDuration")]
	[Range(0, 3)]
	[SerializeField]
	[Tooltip("Controls how long the confirmation / targeting effect plays for")]
	private float _confirmationPlayDuration; //Field offset: 0x20

	public float ConfirmationCircleRotationDeceleration
	{
		 get { } //Length: 6
	}

	public float ConfirmationCircleRotationSpeed
	{
		 get { } //Length: 6
	}

	public float ConfirmationPlayDuration
	{
		 get { } //Length: 6
	}

	public float PreviewCircleRotationSpeed
	{
		 get { } //Length: 6
	}

	public float PreviewSelectionCirclePadding
	{
		 get { } //Length: 6
	}

	public SelectionVisualConfig() { }

	public float get_ConfirmationCircleRotationDeceleration() { }

	public float get_ConfirmationCircleRotationSpeed() { }

	public float get_ConfirmationPlayDuration() { }

	public float get_PreviewCircleRotationSpeed() { }

	public float get_PreviewSelectionCirclePadding() { }

}

