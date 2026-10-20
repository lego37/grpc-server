namespace UnityEngine.Rendering.HighDefinition.LTC;

internal struct BRDF_Disney : IBRDF
{

	public override double Eval(ref Vector3 _tsView, ref Vector3 _tsLight, float _alpha, out double _pdf) { }

	private double F_Schlick(double _F0, double _F90, double _cosTheta) { }

	public override LTCLightingModel GetLightingModel() { }

	public override void GetSamplingDirection(ref Vector3 _tsView, float _alpha, float _U1, float _U2, ref Vector3 _direction) { }

}

