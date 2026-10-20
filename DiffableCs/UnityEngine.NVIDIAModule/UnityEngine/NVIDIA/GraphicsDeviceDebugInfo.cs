namespace UnityEngine.NVIDIA;

internal struct GraphicsDeviceDebugInfo
{
	public uint NVDeviceVersion; //Field offset: 0x0
	public uint NGXVersion; //Field offset: 0x4
	public DLSSDebugFeatureInfos* dlssInfos; //Field offset: 0x8
	public uint dlssInfosCount; //Field offset: 0x10

}

