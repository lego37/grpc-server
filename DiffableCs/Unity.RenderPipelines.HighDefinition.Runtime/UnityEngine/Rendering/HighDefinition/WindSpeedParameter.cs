namespace UnityEngine.Rendering.HighDefinition;

[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
public sealed class WindSpeedParameter : WindParameter
{

	public WindSpeedParameter(float value = 100, WindOverrideMode mode = 1, bool overrideState = false) { }

	protected virtual float GetGlobalValue(HDCamera camera) { }

}

