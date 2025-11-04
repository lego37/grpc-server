namespace UnityEngine.Rendering.HighDefinition;

public struct RenderOutputProperties
{
	public readonly Vector2Int outputSize; //Field offset: 0x0
	public readonly Matrix4x4 cameraToWorldMatrixRHS; //Field offset: 0x8
	public readonly Matrix4x4 projectionMatrix; //Field offset: 0x48

	public RenderOutputProperties(Vector2Int outputSize, Matrix4x4 cameraToWorldMatrixRhs, Matrix4x4 projectionMatrix) { }

	internal static RenderOutputProperties From(HDCamera hdCamera) { }

}

