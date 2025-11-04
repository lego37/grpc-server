namespace MagicaCloth2;

[AddComponentMenu("MagicaCloth2/MagicaWindZone")]
[HelpURL("https://magicasoft.jp/en/mc2_windzone_component/")]
public class MagicaWindZone : ClothBehaviour
{
	internal enum Mode
	{
		GlobalDirection = 0,
		SphereDirection = 1,
		BoxDirection = 2,
		SphereRadial = 10,
	}

	public Mode mode; //Field offset: 0x20
	public Vector3 size; //Field offset: 0x24
	public float radius; //Field offset: 0x30
	[Range(0, 30)]
	public float main; //Field offset: 0x34
	[Range(0, 1)]
	public float turbulence; //Field offset: 0x38
	[Range(-180, 180)]
	public float directionAngleX; //Field offset: 0x3C
	[Range(-180, 180)]
	public float directionAngleY; //Field offset: 0x40
	public AnimationCurve attenuation; //Field offset: 0x48
	public bool isAddition; //Field offset: 0x50
	[CompilerGenerated]
	private int <WindId>k__BackingField; //Field offset: 0x54

	public private int WindId
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public MagicaWindZone() { }

	public void Awake() { }

	[CompilerGenerated]
	public int get_WindId() { }

	public Vector3 GetWindDirection(bool localSpace = false) { }

	public bool IsAddition() { }

	public bool IsDirection() { }

	public bool IsRadial() { }

	public void OnDestroy() { }

	public void OnDisable() { }

	public void OnEnable() { }

	[CompilerGenerated]
	private void set_WindId(int value) { }

	public void SetWindDirection(Vector3 dir, bool localSpace = false) { }

	public void Start() { }

}

