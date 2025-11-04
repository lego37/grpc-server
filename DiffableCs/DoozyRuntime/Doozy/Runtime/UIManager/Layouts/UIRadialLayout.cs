namespace Doozy.Runtime.UIManager.Layouts;

[AddComponentMenu("UI/Layouts/UI RadialLayout")]
[DisallowMultipleComponent]
[ExecuteAlways]
[RequireComponent(typeof(RectTransform))]
public class UIRadialLayout : UILayoutGroup
{
	public const bool k_AutoRebuildDefaultValue = True; //Field offset: 0x0
	public const float k_SpacingDefaultValue = 0; //Field offset: 0x0
	public const float k_RadiusWidthFactorDefaultValue = 1; //Field offset: 0x0
	public const float k_RadiusHeightFactorDefaultValue = 1; //Field offset: 0x0
	public const float k_RadiusDefaultValue = 100; //Field offset: 0x0
	public const float k_MINAngleDefaultValue = 0; //Field offset: 0x0
	public const float k_MINAngle = 0; //Field offset: 0x0
	public const float k_MAXRadiusDefaultValue = 1000; //Field offset: 0x0
	public const float k_MAXAngleDefaultValue = 360; //Field offset: 0x0
	public const float k_MAXAngle = 360; //Field offset: 0x0
	public const float k_StartAngleDefaultValue = 180; //Field offset: 0x0
	public const float k_ChildRotationDefaultValue = 0; //Field offset: 0x0
	public const float k_ChildHeightDefaultValue = 100; //Field offset: 0x0
	public const bool k_RotateChildrenDefaultValue = False; //Field offset: 0x0
	public const bool k_RadiusControlsWidthDefaultValue = False; //Field offset: 0x0
	public const bool k_RadiusControlsHeightDefaultValue = False; //Field offset: 0x0
	public const bool k_ControlChildWidthDefaultValue = False; //Field offset: 0x0
	public const bool k_ControlChildHeightDefaultValue = False; //Field offset: 0x0
	public const bool k_ClockwiseDefaultValue = True; //Field offset: 0x0
	public const float k_ChildWidthDefaultValue = 100; //Field offset: 0x0
	[SerializeField]
	protected bool AutoRebuild; //Field offset: 0x60
	[SerializeField]
	protected float ChildHeight; //Field offset: 0x64
	[SerializeField]
	protected float ChildRotation; //Field offset: 0x68
	[SerializeField]
	protected float ChildWidth; //Field offset: 0x6C
	[SerializeField]
	protected bool Clockwise; //Field offset: 0x70
	[SerializeField]
	protected bool ControlChildHeight; //Field offset: 0x71
	[SerializeField]
	protected bool ControlChildWidth; //Field offset: 0x72
	[Range(0, 360)]
	[SerializeField]
	protected float MaxAngle; //Field offset: 0x74
	[SerializeField]
	protected float MaxRadius; //Field offset: 0x78
	[Range(0, 360)]
	[SerializeField]
	protected float MinAngle; //Field offset: 0x7C
	[SerializeField]
	protected float Radius; //Field offset: 0x80
	[SerializeField]
	protected bool RadiusControlsHeight; //Field offset: 0x84
	[SerializeField]
	protected bool RadiusControlsWidth; //Field offset: 0x85
	[SerializeField]
	protected float RadiusHeightFactor; //Field offset: 0x88
	[SerializeField]
	protected float RadiusWidthFactor; //Field offset: 0x8C
	[SerializeField]
	protected bool RotateChildren; //Field offset: 0x90
	[SerializeField]
	protected float Spacing; //Field offset: 0x94
	[Range(0, 360)]
	[SerializeField]
	protected float StartAngle; //Field offset: 0x98
	private List<RectTransform> m_ChildList; //Field offset: 0xA0
	[CompilerGenerated]
	private bool <runUpdateAnimatorsStartPosition>k__BackingField; //Field offset: 0xA8

	public bool autoRebuild
	{
		 get { } //Length: 5
		 set { } //Length: 20
	}

	public float childHeight
	{
		 get { } //Length: 6
		 set { } //Length: 62
	}

	public float childRotation
	{
		 get { } //Length: 6
		 set { } //Length: 62
	}

	public float childWidth
	{
		 get { } //Length: 6
		 set { } //Length: 62
	}

	public bool clockwise
	{
		 get { } //Length: 5
		 set { } //Length: 22
	}

	public bool controlChildHeight
	{
		 get { } //Length: 5
		 set { } //Length: 17
	}

	public bool controlChildWidth
	{
		 get { } //Length: 5
		 set { } //Length: 17
	}

	public float maxAngle
	{
		 get { } //Length: 6
		 set { } //Length: 62
	}

	public float minAngle
	{
		 get { } //Length: 6
		 set { } //Length: 62
	}

	public float radius
	{
		 get { } //Length: 9
		 set { } //Length: 68
	}

	public bool radiusControlsHeight
	{
		 get { } //Length: 8
		 set { } //Length: 20
	}

	public bool radiusControlsWidth
	{
		 get { } //Length: 8
		 set { } //Length: 20
	}

	public float radiusHeightFactor
	{
		 get { } //Length: 9
		 set { } //Length: 68
	}

	public float radiusWidthFactor
	{
		 get { } //Length: 9
		 set { } //Length: 68
	}

	public bool rotateChildren
	{
		 get { } //Length: 8
		 set { } //Length: 20
	}

	private bool runUpdateAnimatorsStartPosition
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public float spacing
	{
		 get { } //Length: 9
		 set { } //Length: 68
	}

	public float startAngle
	{
		 get { } //Length: 9
		 set { } //Length: 68
	}

	public UIRadialLayout() { }

	public virtual void CalculateLayoutInputHorizontal() { }

	public virtual void CalculateLayoutInputVertical() { }

	public void CalculateRadial() { }

	public bool get_autoRebuild() { }

	public float get_childHeight() { }

	public float get_childRotation() { }

	public float get_childWidth() { }

	public bool get_clockwise() { }

	public bool get_controlChildHeight() { }

	public bool get_controlChildWidth() { }

	public float get_maxAngle() { }

	public float get_minAngle() { }

	public float get_radius() { }

	public bool get_radiusControlsHeight() { }

	public bool get_radiusControlsWidth() { }

	public float get_radiusHeightFactor() { }

	public float get_radiusWidthFactor() { }

	public bool get_rotateChildren() { }

	[CompilerGenerated]
	private bool get_runUpdateAnimatorsStartPosition() { }

	public float get_spacing() { }

	public float get_startAngle() { }

	protected virtual void OnEnable() { }

	private void OnValueChanged() { }

	public void set_autoRebuild(bool value) { }

	public void set_childHeight(float value) { }

	public void set_childRotation(float value) { }

	public void set_childWidth(float value) { }

	public void set_clockwise(bool value) { }

	public void set_controlChildHeight(bool value) { }

	public void set_controlChildWidth(bool value) { }

	public void set_maxAngle(float value) { }

	public void set_minAngle(float value) { }

	public void set_radius(float value) { }

	public void set_radiusControlsHeight(bool value) { }

	public void set_radiusControlsWidth(bool value) { }

	public void set_radiusHeightFactor(float value) { }

	public void set_radiusWidthFactor(float value) { }

	public void set_rotateChildren(bool value) { }

	[CompilerGenerated]
	private void set_runUpdateAnimatorsStartPosition(bool value) { }

	public void set_spacing(float value) { }

	public void set_startAngle(float value) { }

	public virtual void SetLayoutHorizontal() { }

	public virtual void SetLayoutVertical() { }

	private void UpdateAnimatorsStartValues() { }

}

