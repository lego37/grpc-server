namespace UnityEngine.Rendering.HighDefinition.LTC;

internal class BRDF_GGX : IBRDF
{

	public BRDF_GGX() { }

	public override double Eval(ref Vector3 _tsView, ref Vector3 _tsLight, float _alpha, out double _pdf) { }

	public override LTCLightingModel GetLightingModel() { }

	public override void GetSamplingDirection(ref Vector3 _tsView, float _alpha, float _U1, float _U2, ref Vector3 _direction) { }

	private double Lambda(float _cosTheta, float _alpha) { }

}

