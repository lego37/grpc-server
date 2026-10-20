namespace Steamworks.Ugc;

internal struct SteamParamStringArray : IDisposable
{
	public SteamParamStringArray_t Value; //Field offset: 0x0
	private IntPtr[] NativeStrings; //Field offset: 0x10
	private IntPtr NativeArray; //Field offset: 0x18

	public override void Dispose() { }

	public static SteamParamStringArray From(String[] array) { }

}

