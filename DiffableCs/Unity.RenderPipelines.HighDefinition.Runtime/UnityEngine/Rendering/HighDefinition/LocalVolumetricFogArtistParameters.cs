namespace UnityEngine.Rendering.HighDefinition;

public struct LocalVolumetricFogArtistParameters
{
	internal const float kMinFogDistance = 0,05; //Field offset: 0x0
	[ColorUsage(False)]
	public Color albedo; //Field offset: 0x0
	public float meanFreePath; //Field offset: 0x10
	public LocalVolumetricFogBlendingMode blendingMode; //Field offset: 0x14
	public int priority; //Field offset: 0x18
	[FormerlySerializedAs("asymmetry")]
	public float anisotropy; //Field offset: 0x1C
	public Texture volumeMask; //Field offset: 0x20
	public Vector3 textureScrollingSpeed; //Field offset: 0x28
	public Vector3 textureTiling; //Field offset: 0x34
	[FormerlySerializedAs("m_PositiveFade")]
	public Vector3 positiveFade; //Field offset: 0x40
	[FormerlySerializedAs("m_NegativeFade")]
	public Vector3 negativeFade; //Field offset: 0x4C
	[FormerlySerializedAs("m_UniformFade")]
	[SerializeField]
	internal float m_EditorUniformFade; //Field offset: 0x58
	[SerializeField]
	internal Vector3 m_EditorPositiveFade; //Field offset: 0x5C
	[SerializeField]
	internal Vector3 m_EditorNegativeFade; //Field offset: 0x68
	[FormerlySerializedAs("advancedFade")]
	[FormerlySerializedAs("m_AdvancedFade")]
	[SerializeField]
	internal bool m_EditorAdvancedFade; //Field offset: 0x74
	public Vector3 size; //Field offset: 0x78
	public bool invertFade; //Field offset: 0x84
	public float distanceFadeStart; //Field offset: 0x88
	public float distanceFadeEnd; //Field offset: 0x8C
	[FormerlySerializedAs("volumeScrollingAmount")]
	[SerializeField]
	public Vector3 textureOffset; //Field offset: 0x90
	public LocalVolumetricFogFalloffMode falloffMode; //Field offset: 0x9C
	public LocalVolumetricFogMaskMode maskMode; //Field offset: 0xA0
	public Material materialMask; //Field offset: 0xA8

	[Obsolete("Never worked correctly due to having engine working in percent. Will be removed soon.")]
	public bool advancedFade
	{
		 get { } //Length: 3
	}

	public LocalVolumetricFogArtistParameters(Color color, float _meanFreePath, float _anisotropy) { }

	internal void Constrain() { }

	internal LocalVolumetricFogEngineData ConvertToEngineData() { }

	public bool get_advancedFade() { }

	internal void MigrateToFixUniformBlendDistanceToBeMetric() { }

	internal void Update(float time) { }

}

