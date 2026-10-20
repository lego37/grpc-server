namespace UnityEngine.Rendering.HighDefinition;

[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
public abstract class WindParameter : VolumeParameter<WindParamaterValue>
{
	internal enum WindOverrideMode
	{
		Custom = 0,
		Global = 1,
		Additive = 2,
		Multiply = 3,
	}

	internal struct WindParamaterValue
	{
		public WindOverrideMode mode; //Field offset: 0x0
		public float customValue; //Field offset: 0x4
		public float additiveValue; //Field offset: 0x8
		public float multiplyValue; //Field offset: 0xC

		public virtual string ToString() { }

	}


	public WindParameter(float value = 0, WindOverrideMode mode = 1, bool overrideState = false) { }

	protected abstract float GetGlobalValue(HDCamera camera) { }

	public virtual int GetHashCode() { }

	public override float GetValue(HDCamera camera) { }

	public virtual void Interp(WindParamaterValue from, WindParamaterValue to, float t) { }

}

