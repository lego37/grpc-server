namespace Flexalon;

[AddComponentMenu("Flexalon/Flexalon Rigid Body Animator")]
[HelpURL("https://www.flexalon.com/docs/animators")]
public class FlexalonRigidBodyAnimator : MonoBehaviour, TransformUpdater
{
	private FlexalonNode _node; //Field offset: 0x20
	private Rigidbody _rigidBody; //Field offset: 0x28
	private Rigidbody2D _rigidBody2D; //Field offset: 0x30
	[SerializeField]
	private float _positionForce; //Field offset: 0x38
	[SerializeField]
	private float _rotationForce; //Field offset: 0x3C
	[SerializeField]
	private float _scaleInterpolationSpeed; //Field offset: 0x40
	private Vector3 _targetPosition; //Field offset: 0x44
	private Quaternion _targetRotation; //Field offset: 0x50
	private Vector3 _fromScale; //Field offset: 0x60
	private RectTransform _rectTransform; //Field offset: 0x70

	public float PositionForce
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	public float RotationForce
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	public float ScaleInterpolationSpeed
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	public FlexalonRigidBodyAnimator() { }

	private void FixedUpdate() { }

	public float get_PositionForce() { }

	public float get_RotationForce() { }

	public float get_ScaleInterpolationSpeed() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public override void PreUpdate(FlexalonNode node) { }

	public void set_PositionForce(float value) { }

	public void set_RotationForce(float value) { }

	public void set_ScaleInterpolationSpeed(float value) { }

	public override bool UpdatePosition(FlexalonNode node, Vector3 position) { }

	public override bool UpdateRectSize(FlexalonNode node, Vector2 size) { }

	public override bool UpdateRotation(FlexalonNode node, Quaternion rotation) { }

	public override bool UpdateScale(FlexalonNode node, Vector3 scale) { }

}

