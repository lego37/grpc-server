namespace Flexalon;

[AddComponentMenu("Flexalon/Flexalon Lerp Animator")]
[HelpURL("https://www.flexalon.com/docs/animators")]
public class FlexalonLerpAnimator : MonoBehaviour, TransformUpdater
{
	private FlexalonNode _node; //Field offset: 0x20
	private RectTransform _rectTransform; //Field offset: 0x28
	[SerializeField]
	private bool _animateInWorldSpace; //Field offset: 0x30
	[SerializeField]
	private float _interpolationSpeed; //Field offset: 0x34
	[SerializeField]
	private bool _animatePosition; //Field offset: 0x38
	[SerializeField]
	private bool _animateRotation; //Field offset: 0x39
	[SerializeField]
	private bool _animateScale; //Field offset: 0x3A
	private Vector3 _fromPosition; //Field offset: 0x3C
	private Quaternion _fromRotation; //Field offset: 0x48
	private Vector3 _fromScale; //Field offset: 0x58

	public bool AnimateInWorldSpace
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public bool AnimatePosition
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public bool AnimateRotation
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public bool AnimateScale
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public float InterpolationSpeed
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	public FlexalonLerpAnimator() { }

	public bool get_AnimateInWorldSpace() { }

	public bool get_AnimatePosition() { }

	public bool get_AnimateRotation() { }

	public bool get_AnimateScale() { }

	public float get_InterpolationSpeed() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public override void PreUpdate(FlexalonNode node) { }

	public void set_AnimateInWorldSpace(bool value) { }

	public void set_AnimatePosition(bool value) { }

	public void set_AnimateRotation(bool value) { }

	public void set_AnimateScale(bool value) { }

	public void set_InterpolationSpeed(float value) { }

	public override bool UpdatePosition(FlexalonNode node, Vector3 position) { }

	public override bool UpdateRectSize(FlexalonNode node, Vector2 size) { }

	public override bool UpdateRotation(FlexalonNode node, Quaternion rotation) { }

	public override bool UpdateScale(FlexalonNode node, Vector3 scale) { }

}

