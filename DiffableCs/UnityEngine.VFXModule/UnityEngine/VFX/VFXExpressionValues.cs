namespace UnityEngine.VFX;

[NativeType(Header = "Modules/VFX/Public/VFXExpressionValues.h")]
[RequiredByNativeCode]
public class VFXExpressionValues
{
	internal IntPtr m_Ptr; //Field offset: 0x10

	private VFXExpressionValues() { }

	[RequiredByNativeCode]
	internal static VFXExpressionValues CreateExpressionValuesWrapper(IntPtr ptr) { }

	[NativeName("GetValueFromScript<bool>")]
	[NativeThrows]
	public bool GetBool(int nameID) { }

	[NativeName("GetValueFromScript<float>")]
	[NativeThrows]
	public float GetFloat(int nameID) { }

	[NativeName("GetValueFromScript<int>")]
	[NativeThrows]
	public int GetInt(int nameID) { }

	[NativeName("GetValueFromScript<UInt32>")]
	[NativeThrows]
	public uint GetUInt(int nameID) { }

	[NativeName("GetValueFromScript<Vector3f>")]
	[NativeThrows]
	public Vector3 GetVector3(int nameID) { }

	private void GetVector3_Injected(int nameID, out Vector3 ret) { }

}

