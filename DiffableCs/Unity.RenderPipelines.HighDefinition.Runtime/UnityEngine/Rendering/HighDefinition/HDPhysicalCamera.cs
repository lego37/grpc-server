namespace UnityEngine.Rendering.HighDefinition;

[Obsolete("Properties have been migrated to Camera class", False)]
public struct HDPhysicalCamera
{
	public const float kMinAperture = 0,7; //Field offset: 0x0
	public const float kMaxAperture = 32; //Field offset: 0x0
	public const int kMinBladeCount = 3; //Field offset: 0x0
	public const int kMaxBladeCount = 11; //Field offset: 0x0
	[Min(1)]
	[SerializeField]
	private int m_Iso; //Field offset: 0x0
	[Min(0)]
	[SerializeField]
	private float m_ShutterSpeed; //Field offset: 0x4
	[Range(0.7, 32)]
	[SerializeField]
	private float m_Aperture; //Field offset: 0x8
	[Min(0.1)]
	[SerializeField]
	private float m_FocusDistance; //Field offset: 0xC
	[Range(3, 11)]
	[SerializeField]
	private int m_BladeCount; //Field offset: 0x10
	[SerializeField]
	private Vector2 m_Curvature; //Field offset: 0x14
	[Range(0, 1)]
	[SerializeField]
	private float m_BarrelClipping; //Field offset: 0x1C
	[Range(-1, 1)]
	[SerializeField]
	private float m_Anamorphism; //Field offset: 0x20

	public float anamorphism
	{
		 get { } //Length: 6
		 set { } //Length: 38
	}

	public float aperture
	{
		 get { } //Length: 6
		 set { } //Length: 38
	}

	public float barrelClipping
	{
		 get { } //Length: 6
		 set { } //Length: 33
	}

	public int bladeCount
	{
		 get { } //Length: 112
		 set { } //Length: 30
	}

	public Vector2 curvature
	{
		 get { } //Length: 19
		 set { } //Length: 44
	}

	public float focusDistance
	{
		 get { } //Length: 6
		 set { } //Length: 16
	}

	public int iso
	{
		 get { } //Length: 3
		 set { } //Length: 15
	}

	public float shutterSpeed
	{
		 get { } //Length: 6
		 set { } //Length: 15
	}

	[Obsolete("The CopyTo method is obsolete and does not work anymore. Use the assignement operator instead to get a copy of the HDPhysicalCamera parameters.", True)]
	public void CopyTo(HDPhysicalCamera c) { }

	public float get_anamorphism() { }

	public float get_aperture() { }

	public float get_barrelClipping() { }

	public int get_bladeCount() { }

	public Vector2 get_curvature() { }

	public float get_focusDistance() { }

	public int get_iso() { }

	public float get_shutterSpeed() { }

	public static HDPhysicalCamera GetDefaults() { }

	public void set_anamorphism(float value) { }

	public void set_aperture(float value) { }

	public void set_barrelClipping(float value) { }

	public void set_bladeCount(int value) { }

	public void set_curvature(Vector2 value) { }

	public void set_focusDistance(float value) { }

	public void set_iso(int value) { }

	public void set_shutterSpeed(float value) { }

}

