namespace UnityEngine.Rendering;

[NativeHeader("Runtime/Scripting/ScriptingCommonStructDefinitions.h")]
[NativeHeader("Runtime/Export/RenderPipeline/ScriptableRenderPipeline.bindings.h")]
[NativeHeader("Runtime/Graphics/ScriptableRenderLoop/ScriptableCulling.h")]
public struct CullingResults : IEquatable<CullingResults>
{
	internal IntPtr ptr; //Field offset: 0x0
	private CullingAllocationInfo* m_AllocationInfo; //Field offset: 0x8

	public NativeArray<VisibleLight> visibleLights
	{
		 get { } //Length: 137
	}

	public NativeArray<VisibleReflectionProbe> visibleReflectionProbes
	{
		 get { } //Length: 138
	}

	[FreeFunction("ScriptableRenderPipeline_Bindings::ComputeDirectionalShadowMatricesAndCullingPrimitives")]
	private static bool ComputeDirectionalShadowMatricesAndCullingPrimitives(IntPtr cullingResultsPtr, int activeLightIndex, int splitIndex, int splitCount, Vector3 splitRatio, int shadowResolution, float shadowNearPlaneOffset, out Matrix4x4 viewMatrix, out Matrix4x4 projMatrix, out ShadowSplitData shadowSplitData) { }

	public bool ComputeDirectionalShadowMatricesAndCullingPrimitives(int activeLightIndex, int splitIndex, int splitCount, Vector3 splitRatio, int shadowResolution, float shadowNearPlaneOffset, out Matrix4x4 viewMatrix, out Matrix4x4 projMatrix, out ShadowSplitData shadowSplitData) { }

	private static bool ComputeDirectionalShadowMatricesAndCullingPrimitives_Injected(IntPtr cullingResultsPtr, int activeLightIndex, int splitIndex, int splitCount, ref Vector3 splitRatio, int shadowResolution, float shadowNearPlaneOffset, out Matrix4x4 viewMatrix, out Matrix4x4 projMatrix, out ShadowSplitData shadowSplitData) { }

	public override bool Equals(CullingResults other) { }

	public virtual bool Equals(object obj) { }

	public NativeArray<VisibleLight> get_visibleLights() { }

	public NativeArray<VisibleReflectionProbe> get_visibleReflectionProbes() { }

	public virtual int GetHashCode() { }

	private NativeArray<T> GetNativeArray(Void* dataPointer, int length) { }

	[FreeFunction("ScriptableRenderPipeline_Bindings::GetShadowCasterBounds")]
	private static bool GetShadowCasterBounds(IntPtr cullingResultsPtr, int lightIndex, out Bounds bounds) { }

	public bool GetShadowCasterBounds(int lightIndex, out Bounds outBounds) { }

	public static bool op_Equality(CullingResults left, CullingResults right) { }

}

