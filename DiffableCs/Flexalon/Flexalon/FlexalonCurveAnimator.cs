namespace Flexalon;

[AddComponentMenu("Flexalon/Flexalon Curve Animator")]
[HelpURL("https://www.flexalon.com/docs/animators")]
public class FlexalonCurveAnimator : MonoBehaviour, TransformUpdater
{
	private FlexalonNode _node; //Field offset: 0x20
	private RectTransform _rectTransform; //Field offset: 0x28
	private bool _animateInWorldSpace; //Field offset: 0x30
	[SerializeField]
	private AnimationCurve _curve; //Field offset: 0x38
	[SerializeField]
	private bool _animatePosition; //Field offset: 0x40
	[SerializeField]
	private bool _animateRotation; //Field offset: 0x41
	[SerializeField]
	private bool _animateScale; //Field offset: 0x42
	private Vector3 _startPosition; //Field offset: 0x44
	private Quaternion _startRotation; //Field offset: 0x50
	private Vector3 _startScale; //Field offset: 0x60
	private Vector2 _startRectSize; //Field offset: 0x6C
	private Vector3 _endPosition; //Field offset: 0x74
	private Quaternion _endRotation; //Field offset: 0x80
	private Vector3 _endScale; //Field offset: 0x90
	private Vector2 _endRectSize; //Field offset: 0x9C
	private float _positionTime; //Field offset: 0xA4
	private float _rotationTime; //Field offset: 0xA8
	private float _scaleTime; //Field offset: 0xAC
	private float _rectSizeTime; //Field offset: 0xB0
	private Vector3 _fromPosition; //Field offset: 0xB4
	private Quaternion _fromRotation; //Field offset: 0xC0
	private Vector3 _fromScale; //Field offset: 0xD0
	private Vector2 _fromRectSize; //Field offset: 0xDC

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

	public AnimationCurve Curve
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	public FlexalonCurveAnimator() { }

	public bool get_AnimateInWorldSpace() { }

	public bool get_AnimatePosition() { }

	public bool get_AnimateRotation() { }

	public bool get_AnimateScale() { }

	public AnimationCurve get_Curve() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public override void PreUpdate(FlexalonNode node) { }

	public void set_AnimateInWorldSpace(bool value) { }

	public void set_AnimatePosition(bool value) { }

	public void set_AnimateRotation(bool value) { }

	public void set_AnimateScale(bool value) { }

	public void set_Curve(AnimationCurve value) { }

	public override bool UpdatePosition(FlexalonNode node, Vector3 position) { }

	public override bool UpdateRectSize(FlexalonNode node, Vector2 size) { }

	public override bool UpdateRotation(FlexalonNode node, Quaternion rotation) { }

	public override bool UpdateScale(FlexalonNode node, Vector3 scale) { }

}

