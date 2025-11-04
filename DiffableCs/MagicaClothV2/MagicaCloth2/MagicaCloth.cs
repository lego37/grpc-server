namespace MagicaCloth2;

[AddComponentMenu("MagicaCloth2/MagicaCloth")]
[HelpURL("https://magicasoft.jp/en/mc2_magicaclothcomponent/")]
public class MagicaCloth : ClothBehaviour, IValid
{
	[SerializeField]
	private ClothSerializeData serializeData; //Field offset: 0x20
	[SerializeField]
	internal ClothSerializeData2 serializeData2; //Field offset: 0x28
	private ClothProcess process; //Field offset: 0x30
	public Action<Boolean> OnBuildComplete; //Field offset: 0x38

	public Transform ClothTransform
	{
		 get { } //Length: 78
	}

	public ClothProcess Process
	{
		 get { } //Length: 111
	}

	public ClothSerializeData SerializeData
	{
		 get { } //Length: 5
	}

	public MagicaCloth SyncCloth
	{
		 get { } //Length: 52
	}

	public MagicaCloth() { }

	public void AddForce(Vector3 forceDirection, float forceVelocity, ClothForceMode fmode = 1) { }

	private void Awake() { }

	public bool BuildAndRun() { }

	public void DisableAutoBuild() { }

	public Transform get_ClothTransform() { }

	public ClothProcess get_Process() { }

	public ClothSerializeData get_SerializeData() { }

	public MagicaCloth get_SyncCloth() { }

	public Vector3 GetCenterPosition() { }

	public virtual int GetMagicaHashCode() { }

	public ClothSerializeData2 GetSerializeData2() { }

	public float GetTimeScale() { }

	public void Initialize() { }

	public override bool IsValid() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnValidate() { }

	public void ReplaceTransform(Dictionary<String, Transform> targetTransformDict) { }

	public void ResetCloth(bool keepPose = false) { }

	public void SetParameterChange() { }

	public void SetTimeScale(float timeScale) { }

	private void Start() { }

}

