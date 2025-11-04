namespace UnityEngine.Rendering.HighDefinition;

public sealed class DiffusionProfileSettingsParameter : VolumeParameter<DiffusionProfileSettings[]>
{
	private static ArrayPool<DiffusionProfileSettings> s_ArrayPool; //Field offset: 0x0
	internal DiffusionProfileSettings[] accumulatedArray; //Field offset: 0x20
	internal int accumulatedCount; //Field offset: 0x28

	private static DiffusionProfileSettingsParameter() { }

	public DiffusionProfileSettingsParameter(DiffusionProfileSettings[] value, bool overrideState = true) { }

	private void AddProfile(DiffusionProfileSettings profile) { }

	public virtual void Interp(DiffusionProfileSettings[] from, DiffusionProfileSettings[] to, float t) { }

	public virtual void Release() { }

}

