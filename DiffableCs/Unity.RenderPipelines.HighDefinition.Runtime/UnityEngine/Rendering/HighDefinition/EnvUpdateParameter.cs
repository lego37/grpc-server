namespace UnityEngine.Rendering.HighDefinition;

[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
public sealed class EnvUpdateParameter : VolumeParameter<EnvironmentUpdateMode>
{

	public EnvUpdateParameter(EnvironmentUpdateMode value, bool overrideState = false) { }

}

