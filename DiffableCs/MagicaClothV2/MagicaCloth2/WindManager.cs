namespace MagicaCloth2;

public class WindManager : IManager, IDisposable, IValid
{
	internal struct WindData
	{
		public BitField32 flag; //Field offset: 0x0
		public Mode mode; //Field offset: 0x4
		public float3 size; //Field offset: 0x8
		public float main; //Field offset: 0x14
		public float turbulence; //Field offset: 0x18
		public float zoneVolume; //Field offset: 0x1C
		public float3 worldWindDirection; //Field offset: 0x20
		public float3 worldPositin; //Field offset: 0x2C
		public quaternion worldRotation; //Field offset: 0x38
		public float3 worldScale; //Field offset: 0x48
		public float4x4 worldToLocalMatrix; //Field offset: 0x54
		public float4x4 attenuation; //Field offset: 0x94

		public bool IsAddition() { }

		public bool IsEnable() { }

		public bool IsValid() { }

	}

	public const int Flag_Valid = 0; //Field offset: 0x0
	public const int Flag_Enable = 1; //Field offset: 0x0
	public const int Flag_Addition = 2; //Field offset: 0x0
	public ExNativeArray<WindData> windDataArray; //Field offset: 0x10
	private bool isValid; //Field offset: 0x18
	private Dictionary<Int32, MagicaWindZone> windZoneDict; //Field offset: 0x20

	public int WindCount
	{
		 get { } //Length: 66
	}

	public WindManager() { }

	public int AddWind(MagicaWindZone windZone) { }

	internal void AlwaysWindUpdate() { }

	public override void Dispose() { }

	public override void EnterdEditMode() { }

	public int get_WindCount() { }

	public override void InformationLog(StringBuilder allsb) { }

	public override void Initialize() { }

	public override bool IsValid() { }

	public void RemoveWind(int windId) { }

	public void SetEnable(int windId, bool sw) { }

}

