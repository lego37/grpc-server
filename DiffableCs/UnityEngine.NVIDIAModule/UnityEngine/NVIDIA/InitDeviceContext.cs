namespace UnityEngine.NVIDIA;

internal class InitDeviceContext
{
	private NativeStr m_ProjectId; //Field offset: 0x10
	private NativeStr m_EngineVersion; //Field offset: 0x18
	private NativeStr m_AppDir; //Field offset: 0x20
	private NativeData<InitDeviceCmdData> m_InitData; //Field offset: 0x28

	public InitDeviceContext(string projectId, string engineVersion, string appDir) { }

	internal IntPtr GetInitCmdPtr() { }

}

