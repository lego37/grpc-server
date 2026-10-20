namespace UnityEngine.NVIDIA;

internal struct InitDeviceCmdData
{
	private IntPtr m_ProjectId; //Field offset: 0x0
	private IntPtr m_EngineVersion; //Field offset: 0x8
	private IntPtr m_AppDir; //Field offset: 0x10

	public IntPtr appDir
	{
		 set { } //Length: 5
	}

	public IntPtr engineVersion
	{
		 set { } //Length: 5
	}

	public IntPtr projectId
	{
		 set { } //Length: 4
	}

	public void set_appDir(IntPtr value) { }

	public void set_engineVersion(IntPtr value) { }

	public void set_projectId(IntPtr value) { }

}

