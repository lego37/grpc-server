namespace UnityEngine.VFX;

[NativeHeader("Modules/VFX/Public/VisualEffectAsset.h")]
[NativeHeader("VFXScriptingClasses.h")]
[UsedByNativeCode]
public class VisualEffectAsset : VisualEffectObject
{
	public const string PlayEventName = "OnPlay"; //Field offset: 0x0
	public const string StopEventName = "OnStop"; //Field offset: 0x0
	public static readonly int PlayEventID; //Field offset: 0x0
	public static readonly int StopEventID; //Field offset: 0x4

	private static VisualEffectAsset() { }

	public VisualEffectAsset() { }

	[FreeFunction(Name = "VisualEffectAssetBindings::GetEvents", HasExplicitThis = True)]
	public void GetEvents(List<String> names) { }

	[FreeFunction(Name = "VisualEffectAssetBindings::GetExposedProperties", HasExplicitThis = True)]
	public void GetExposedProperties(List<VFXExposedProperty> exposedProperties) { }

	[FreeFunction(Name = "VisualEffectAssetBindings::GetOutputEventNamesFromScript", HasExplicitThis = True)]
	internal void GetOutputEventNames(List<String> names) { }

	[FreeFunction(Name = "VisualEffectAssetBindings::GetParticleSystemNamesFromScript", HasExplicitThis = True)]
	internal void GetParticleSystemNames(List<String> names) { }

	[FreeFunction(Name = "VisualEffectAssetBindings::GetSpawnSystemNamesFromScript", HasExplicitThis = True)]
	internal void GetSpawnSystemNames(List<String> names) { }

	[FreeFunction(Name = "VisualEffectAssetBindings::GetSystemNamesFromScript", HasExplicitThis = True)]
	internal void GetSystemNames(List<String> names) { }

	[FreeFunction(Name = "VisualEffectAssetBindings::GetTextureDimension", HasExplicitThis = True)]
	public TextureDimension GetTextureDimension(int nameID) { }

	public TextureDimension GetTextureDimension(string name) { }

	[FreeFunction(Name = "VisualEffectAssetBindings::HasSystemFromScript", HasExplicitThis = True)]
	internal bool HasSystem(int nameID) { }

}

