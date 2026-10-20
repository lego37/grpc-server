namespace Steamworks;

internal class Utf8StringToNative : ICustomMarshaler
{

	public Utf8StringToNative() { }

	public override void CleanUpManagedData(object managedObj) { }

	public override void CleanUpNativeData(IntPtr pNativeData) { }

	[Preserve]
	public static ICustomMarshaler GetInstance(string cookie) { }

	public override int GetNativeDataSize() { }

	public override IntPtr MarshalManagedToNative(object managedObj) { }

	public override object MarshalNativeToManaged(IntPtr pNativeData) { }

}

