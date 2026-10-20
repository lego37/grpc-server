namespace UnityEngine.VFX;

[NativeType(Header = "Modules/VFX/Public/VFXEventAttribute.h")]
[RequiredByNativeCode]
public sealed class VFXEventAttribute : IDisposable
{
	private IntPtr m_Ptr; //Field offset: 0x10
	private bool m_Owner; //Field offset: 0x18
	private VisualEffectAsset m_VfxAsset; //Field offset: 0x20

	internal VisualEffectAsset vfxAsset
	{
		internal get { } //Length: 7
	}

	private VFXEventAttribute(IntPtr ptr, bool owner, VisualEffectAsset vfxAsset) { }

	private VFXEventAttribute() { }

	internal static VFXEventAttribute CreateEventAttributeWrapper() { }

	public override void Dispose() { }

	protected virtual void Finalize() { }

	internal VisualEffectAsset get_vfxAsset() { }

	[NativeName("HasValueFromScript<bool>")]
	public bool HasBool(int nameID) { }

	[NativeName("HasValueFromScript<float>")]
	public bool HasFloat(int nameID) { }

	[NativeName("HasValueFromScript<int>")]
	public bool HasInt(int nameID) { }

	[NativeName("HasValueFromScript<UInt32>")]
	public bool HasUint(int nameID) { }

	[NativeName("HasValueFromScript<Vector2f>")]
	public bool HasVector2(int nameID) { }

	[NativeName("HasValueFromScript<Vector3f>")]
	public bool HasVector3(int nameID) { }

	[NativeName("HasValueFromScript<Vector4f>")]
	public bool HasVector4(int nameID) { }

	internal static IntPtr Internal_Create() { }

	[NativeMethod(IsThreadSafe = True)]
	internal static void Internal_Destroy(IntPtr ptr) { }

	internal void Internal_InitFromAsset(VisualEffectAsset vfxAsset) { }

	internal static VFXEventAttribute Internal_InstanciateVFXEventAttribute(VisualEffectAsset vfxAsset) { }

	private void Release() { }

	[NativeName("SetValueFromScript<bool>")]
	public void SetBool(int nameID, bool b) { }

	[NativeName("SetValueFromScript<float>")]
	public void SetFloat(int nameID, float f) { }

	[NativeName("SetValueFromScript<int>")]
	public void SetInt(int nameID, int i) { }

	[NativeName("SetValueFromScript<UInt32>")]
	public void SetUint(int nameID, uint i) { }

	[NativeName("SetValueFromScript<Vector2f>")]
	public void SetVector2(int nameID, Vector2 v) { }

	private void SetVector2_Injected(int nameID, ref Vector2 v) { }

	[NativeName("SetValueFromScript<Vector3f>")]
	public void SetVector3(int nameID, Vector3 v) { }

	private void SetVector3_Injected(int nameID, ref Vector3 v) { }

	[NativeName("SetValueFromScript<Vector4f>")]
	public void SetVector4(int nameID, Vector4 v) { }

	private void SetVector4_Injected(int nameID, ref Vector4 v) { }

	internal void SetWrapValue(IntPtr ptrToEventAttribute) { }

}

