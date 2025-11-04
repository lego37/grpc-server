namespace UnityEngine.Rendering.HighDefinition;

public struct WaterSpectrumParameters
{
	internal int numActiveBands; //Field offset: 0x0
	internal Vector4 patchSizes; //Field offset: 0x4
	internal Vector4 patchWindSpeed; //Field offset: 0x14
	internal Vector4 patchWindDirDampener; //Field offset: 0x24
	internal Vector4 patchWindOrientation; //Field offset: 0x34

	public virtual bool Equals(object o) { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(WaterSpectrumParameters a, WaterSpectrumParameters b) { }

	public static bool op_Inequality(WaterSpectrumParameters a, WaterSpectrumParameters b) { }

}

