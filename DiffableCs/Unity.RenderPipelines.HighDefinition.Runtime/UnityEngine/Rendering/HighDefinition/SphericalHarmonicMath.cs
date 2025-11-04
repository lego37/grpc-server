namespace UnityEngine.Rendering.HighDefinition;

internal class SphericalHarmonicMath
{
	private const float c0 = 0,2820948; //Field offset: 0x0
	private const float c1 = 0,325735; //Field offset: 0x0
	private const float c2 = 0,27313712; //Field offset: 0x0
	private const float c3 = 0,07884789; //Field offset: 0x0
	private const float c4 = 0,13656856; //Field offset: 0x0
	private static Single[] invNormConsts; //Field offset: 0x0
	private const float k0 = 0,2820948; //Field offset: 0x0
	private const float k1 = 0,48860252; //Field offset: 0x0
	private const float k2 = 1,0925485; //Field offset: 0x0
	private const float k3 = 0,31539157; //Field offset: 0x0
	private const float k4 = 0,54627424; //Field offset: 0x0
	private static Single[] ks; //Field offset: 0x8

	private static SphericalHarmonicMath() { }

	public SphericalHarmonicMath() { }

	public static SphericalHarmonicsL2 Convolve(SphericalHarmonicsL2 sh, ZonalHarmonicsL2 zh) { }

	public static void PackCoefficients(Vector4[] packedCoeffs, SphericalHarmonicsL2 sh) { }

	public static SphericalHarmonicsL2 PremultiplyCoefficients(SphericalHarmonicsL2 sh) { }

	public static SphericalHarmonicsL2 RescaleCoefficients(SphericalHarmonicsL2 sh, float scalar) { }

	public static SphericalHarmonicsL2 UndoCosineRescaling(SphericalHarmonicsL2 sh) { }

}

