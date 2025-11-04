namespace Uncapped;

public class AimingRotationComponent : MonoBehaviour
{
	internal struct InitialRotationData
	{
		public Quaternion Local; //Field offset: 0x0
		public Quaternion World; //Field offset: 0x10

	}

	[FilterByLocalPrefab]
	public IntKey<TransformLabel> HorizontalAimingLabel; //Field offset: 0x20
	[FilterByLocalPrefab]
	public IntKey<TransformLabel> VerticalAimingLabel; //Field offset: 0x24
	private List<Transform> _horizontalAimingTransforms; //Field offset: 0x28
	private List<Transform> _verticalAimingTransforms; //Field offset: 0x30
	private List<InitialRotationData> _initialHorizontalWorldRotations; //Field offset: 0x38
	private List<InitialRotationData> _initialVerticalWorldRotations; //Field offset: 0x40
	[SerializeField]
	[Tooltip("Whether or not this turret can VISUALLY rotate to any direction or it has a restricted aiming range.")]
	private bool _visualTurret; //Field offset: 0x48
	[SerializeField]
	[Tooltip("How much can the turret rotate from it's initial position")]
	private float _rangeHalfAngle; //Field offset: 0x4C
	[SerializeField]
	[Tooltip("Rotation speed in degrees per second to tween aiming transform to target position")]
	private float _verticalRotationSpeed; //Field offset: 0x50

	public List<Transform> HorizontalAimingTransforms
	{
		 get { } //Length: 5
	}

	public List<InitialRotationData> InitialHorizontalWorldRotations
	{
		 get { } //Length: 5
	}

	public List<InitialRotationData> InitialVerticalWorldRotations
	{
		 get { } //Length: 5
	}

	public float RangeHalfAngle
	{
		 get { } //Length: 6
	}

	public List<Transform> VerticalAimingTransforms
	{
		 get { } //Length: 5
	}

	public float VerticalRotationSpeed
	{
		 get { } //Length: 6
	}

	public bool VisualTurret
	{
		 get { } //Length: 5
	}

	public AimingRotationComponent() { }

	public List<Transform> get_HorizontalAimingTransforms() { }

	public List<InitialRotationData> get_InitialHorizontalWorldRotations() { }

	public List<InitialRotationData> get_InitialVerticalWorldRotations() { }

	public float get_RangeHalfAngle() { }

	public List<Transform> get_VerticalAimingTransforms() { }

	public float get_VerticalRotationSpeed() { }

	public bool get_VisualTurret() { }

	public void PopulateData() { }

}

