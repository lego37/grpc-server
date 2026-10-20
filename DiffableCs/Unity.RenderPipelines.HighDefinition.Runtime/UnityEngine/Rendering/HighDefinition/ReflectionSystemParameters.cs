namespace UnityEngine.Rendering.HighDefinition;

internal struct ReflectionSystemParameters
{
	public static ReflectionSystemParameters Default; //Field offset: 0x0
	public int maxPlanarReflectionProbePerCamera; //Field offset: 0x0
	public int maxActivePlanarReflectionProbe; //Field offset: 0x4
	public int planarReflectionProbeSize; //Field offset: 0x8
	public int maxActiveEnvReflectionProbe; //Field offset: 0xC

	private static ReflectionSystemParameters() { }

}

