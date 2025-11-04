namespace UnityEngine.Rendering.HighDefinition;

public class BuiltinSkyParameters
{
	public static RenderTargetIdentifier nullRT; //Field offset: 0x0
	public HDCamera hdCamera; //Field offset: 0x10
	public Matrix4x4 pixelCoordToViewDirMatrix; //Field offset: 0x18
	public Vector3 worldSpaceCameraPos; //Field offset: 0x58
	public Matrix4x4 viewMatrix; //Field offset: 0x64
	public Vector4 screenSize; //Field offset: 0xA4
	public CommandBuffer commandBuffer; //Field offset: 0xB8
	public Light sunLight; //Field offset: 0xC0
	public RTHandle colorBuffer; //Field offset: 0xC8
	public RTHandle depthBuffer; //Field offset: 0xD0
	public RTHandle cloudOpacity; //Field offset: 0xD8
	public ComputeBuffer cloudAmbientProbe; //Field offset: 0xE0
	public int frameIndex; //Field offset: 0xE8
	public SkySettings skySettings; //Field offset: 0xF0
	public CloudSettings cloudSettings; //Field offset: 0xF8
	public VolumetricClouds volumetricClouds; //Field offset: 0x100
	public DebugDisplaySettings debugSettings; //Field offset: 0x108
	public CubemapFace cubemapFace; //Field offset: 0x110

	private static BuiltinSkyParameters() { }

	public BuiltinSkyParameters() { }

	public void CopyTo(BuiltinSkyParameters other) { }

}

