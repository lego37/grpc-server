namespace UnityEngine.Rendering.HighDefinition;

public class HDCachedShadowManager
{
	private static HDCachedShadowManager s_Instance; //Field offset: 0x0
	private const int m_MaxShadowCascades = 4; //Field offset: 0x0
	internal const int k_MinSlotSize = 64; //Field offset: 0x0
	private Boolean[] m_DirectionalShadowPendingUpdate; //Field offset: 0x10
	private Boolean[] m_DirectionalShadowHasRendered; //Field offset: 0x18
	private Vector3 m_CachedDirectionalForward; //Field offset: 0x20
	private Vector3 m_CachedDirectionalAngles; //Field offset: 0x2C
	private bool m_AllowDirectionalMixedCached; //Field offset: 0x38
	private ValueTuple<Int32, Int32>[] m_TempFilled; //Field offset: 0x40
	internal HDCachedShadowAtlas punctualShadowAtlas; //Field offset: 0x48
	internal HDCachedShadowAtlas areaShadowAtlas; //Field offset: 0x50
	internal HDShadowAtlas directionalLightAtlas; //Field offset: 0x58
	private int m_DirectionalLightCacheSize; //Field offset: 0x60
	private HDShadowInitParameters m_InitParams; //Field offset: 0x68

	public static HDCachedShadowManager instance
	{
		 get { } //Length: 83
	}

	private static HDCachedShadowManager() { }

	private HDCachedShadowManager() { }

	internal void AssignSlotsInAtlases() { }

	internal void Cleanup(RenderGraph renderGraph) { }

	internal void ClearShadowRequests() { }

	public void DefragAtlas(HDLightType lightType) { }

	internal bool DirectionalHasCachedAtlas() { }

	internal void EvictLight(HDAdditionalLightData lightData) { }

	public void ForceEvictLight(HDAdditionalLightData lightData) { }

	public void ForceRegisterLight(HDAdditionalLightData lightData) { }

	public static HDCachedShadowManager get_instance() { }

	internal void InitAreaLightShadowAtlas(HDShadowAtlasInitParameters atlasInitParams) { }

	internal void InitDirectionalState(HDShadowAtlasInitParameters atlasInitParams, bool allowMixedCachedShadows) { }

	internal void InitPunctualShadowAtlas(HDShadowAtlasInitParameters atlasInitParams) { }

	public bool LightHasBeenPlaceAndRenderedAtLeastOnce(HDAdditionalLightData lightData, int numberOfCascades = 0) { }

	public bool LightHasBeenPlacedInAtlas(HDAdditionalLightData lightData) { }

	internal bool LightIsPendingPlacement(HDAdditionalLightData light, ShadowMapType shadowMapType) { }

	private void MarkAllDirectionalShadowsForUpdate() { }

	internal void MarkShadowAsRendered(int shadowIdx, ShadowMapType shadowMapType) { }

	internal bool NeedRenderingDueToTransformChange(HDAdditionalLightData lightData, HDLightType lightType) { }

	internal void RegisterLight(HDAdditionalLightData lightData) { }

	internal void RegisterTransformToCache(HDAdditionalLightData lightData) { }

	internal void RemoveTransformFromCache(HDAdditionalLightData lightData) { }

	internal void ScheduleShadowUpdate(HDAdditionalLightData light) { }

	internal void ScheduleShadowUpdate(HDAdditionalLightData light, int subShadowIndex) { }

	public bool ShadowHasBeenPlaceAndRenderedAtLeastOnce(HDAdditionalLightData lightData, int shadowIndex) { }

	internal bool ShadowIsPendingUpdate(int shadowIdx, ShadowMapType shadowMapType) { }

	internal void UpdateDebugSettings(LightingDebugSettings lightingDebugSettings) { }

	internal void UpdateDirectionalCacheTexture(RenderGraph renderGraph) { }

	internal void UpdateResolutionRequest(ref HDShadowResolutionRequest request, int shadowIdx, ShadowMapType shadowMapType) { }

	public bool WouldFitInAtlas(HDAdditionalLightData lightData) { }

	public bool WouldFitInAtlas(int shadowResolution, HDLightType lightType) { }

}

