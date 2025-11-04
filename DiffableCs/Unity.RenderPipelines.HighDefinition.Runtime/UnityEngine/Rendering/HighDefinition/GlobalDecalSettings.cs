namespace UnityEngine.Rendering.HighDefinition;

public struct GlobalDecalSettings
{
	public int drawDistance; //Field offset: 0x0
	public int atlasWidth; //Field offset: 0x4
	public int atlasHeight; //Field offset: 0x8
	public bool perChannelMask; //Field offset: 0xC

	internal static GlobalDecalSettings NewDefault() { }

}

