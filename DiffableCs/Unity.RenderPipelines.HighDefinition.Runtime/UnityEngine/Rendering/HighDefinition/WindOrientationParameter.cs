namespace UnityEngine.Rendering.HighDefinition;

[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
public sealed class WindOrientationParameter : WindParameter
{

	public WindOrientationParameter(float value = 0, WindOverrideMode mode = 1, bool overrideState = false) { }

	protected virtual float GetGlobalValue(HDCamera camera) { }

	public virtual float GetValue(HDCamera camera) { }

	public virtual void Interp(WindParamaterValue from, WindParamaterValue to, float t) { }

}

