namespace UnityEngine.Rendering.HighDefinition;

internal struct VBufferParameters
{
	public Vector3Int viewportSize; //Field offset: 0x0
	public float voxelSize; //Field offset: 0xC
	public Vector4 depthEncodingParams; //Field offset: 0x10
	public Vector4 depthDecodingParams; //Field offset: 0x20

	public VBufferParameters(Vector3Int viewportSize, float depthExtent, float camNear, float camFar, float camVFoV, float sliceDistributionUniformity, float voxelSize) { }

	internal float ComputeLastSliceDistance(uint sliceCount) { }

	private static Vector4 ComputeLogarithmicDepthDecodingParams(float nearPlane, float farPlane, float c) { }

	private static Vector4 ComputeLogarithmicDepthEncodingParams(float nearPlane, float farPlane, float c) { }

	internal int ComputeSliceIndexFromDistance(float distance, int maxSliceCount) { }

	internal Vector3 ComputeViewportLimit(Vector3Int bufferSize) { }

	internal Vector3 ComputeViewportScale(Vector3Int bufferSize) { }

	private float DecodeLogarithmicDepthGeneralized(float d, Vector4 decodingParams) { }

	private float EncodeLogarithmicDepthGeneralized(float z, Vector4 encodingParams) { }

}

