namespace MagicaCloth2;

public class CurveSerializeData
{
	public float value; //Field offset: 0x10
	public bool useCurve; //Field offset: 0x14
	public AnimationCurve curve; //Field offset: 0x18

	public CurveSerializeData() { }

	public CurveSerializeData(float value) { }

	public CurveSerializeData(float value, float curveStart, float curveEnd, bool useCurve = true) { }

	public CurveSerializeData(float value, AnimationCurve curve) { }

	public CurveSerializeData Clone() { }

	public float4x4 ConvertFloatArray() { }

	public void DataValidate(float min, float max) { }

	public float Evaluate(float time) { }

	public void SetValue(float value) { }

	public void SetValue(float value, float curveStart, float curveEnd, bool useCurve = true) { }

	public void SetValue(float value, AnimationCurve curve) { }

}

