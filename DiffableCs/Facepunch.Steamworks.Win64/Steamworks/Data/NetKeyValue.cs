namespace Steamworks.Data;

internal struct NetKeyValue
{
	internal NetConfig Value; //Field offset: 0x0
	internal NetConfigType DataType; //Field offset: 0x4
	internal long Int64Value; //Field offset: 0x8
	internal int Int32Value; //Field offset: 0x8
	internal float FloatValue; //Field offset: 0x8
	internal IntPtr PointerValue; //Field offset: 0x8

	internal static void InternalSetFloat(ref NetKeyValue self, NetConfig eVal, float data) { }

	internal static void InternalSetInt32(ref NetKeyValue self, NetConfig eVal, int data) { }

	internal static void InternalSetInt64(ref NetKeyValue self, NetConfig eVal, long data) { }

	internal static void InternalSetPtr(ref NetKeyValue self, NetConfig eVal, IntPtr data) { }

	internal static void InternalSetString(ref NetKeyValue self, NetConfig eVal, string data) { }

}

