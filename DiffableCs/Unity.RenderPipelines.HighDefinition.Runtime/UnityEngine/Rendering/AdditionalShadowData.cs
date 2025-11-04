namespace UnityEngine.Rendering;

[ExecuteAlways]
[Obsolete("This component will be removed in the future, it's content have been moved to HDAdditionalLightData.")]
[RequireComponent(typeof(Light))]
internal class AdditionalShadowData : MonoBehaviour
{
	[FormerlySerializedAs("shadowResolution")]
	[Obsolete("Obsolete, use HDAdditionalLightData.customResolution instead.")]
	[SerializeField]
	internal int customResolution; //Field offset: 0x20
	[Obsolete("Obsolete, use HDAdditionalLightData.shadowDimmer instead.")]
	[Range(0, 1)]
	[SerializeField]
	internal float shadowDimmer; //Field offset: 0x24
	[Obsolete("Obsolete, use HDAdditionalLightData.volumetricShadowDimmer instead.")]
	[Range(0, 1)]
	[SerializeField]
	internal float volumetricShadowDimmer; //Field offset: 0x28
	[Obsolete("Obsolete, use HDAdditionalLightData.shadowFadeDistance instead.")]
	[SerializeField]
	internal float shadowFadeDistance; //Field offset: 0x2C
	[Obsolete("Obsolete, use HDAdditionalLightData.contactShadows instead.")]
	[SerializeField]
	internal bool contactShadows; //Field offset: 0x30
	[Obsolete("Obsolete, use HDAdditionalLightData.shadowTint instead.")]
	[SerializeField]
	internal Color shadowTint; //Field offset: 0x34
	[Obsolete("Obsolete, use HDAdditionalLightData.normalBias instead.")]
	[SerializeField]
	internal float normalBias; //Field offset: 0x44
	[Obsolete("Obsolete, use HDAdditionalLightData.shadowUpdateMode instead.")]
	[SerializeField]
	internal ShadowUpdateMode shadowUpdateMode; //Field offset: 0x48
	[HideInInspector]
	[Obsolete("Obsolete, use HDAdditionalLightData.shadowCascadeRatios instead.")]
	[SerializeField]
	internal Single[] shadowCascadeRatios; //Field offset: 0x50
	[HideInInspector]
	[Obsolete("Obsolete, use HDAdditionalLightData.shadowCascadeBorders instead.")]
	[SerializeField]
	internal Single[] shadowCascadeBorders; //Field offset: 0x58
	[HideInInspector]
	[Obsolete("Obsolete, use HDAdditionalLightData.shadowAlgorithm instead.")]
	[SerializeField]
	internal int shadowAlgorithm; //Field offset: 0x60
	[HideInInspector]
	[Obsolete("Obsolete, use HDAdditionalLightData.shadowVariant instead.")]
	[SerializeField]
	internal int shadowVariant; //Field offset: 0x64
	[HideInInspector]
	[Obsolete("Obsolete, use HDAdditionalLightData.shadowPrecision instead.")]
	[SerializeField]
	internal int shadowPrecision; //Field offset: 0x68

	public AdditionalShadowData() { }

}

