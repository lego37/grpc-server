namespace UnityEngine.NVIDIA;

public class GraphicsDeviceDebugView
{
	internal uint m_ViewId; //Field offset: 0x10
	internal uint m_DeviceVersion; //Field offset: 0x14
	internal uint m_NgxVersion; //Field offset: 0x18
	internal DLSSDebugFeatureInfos[] m_DlssDebugFeatures; //Field offset: 0x20

	public uint deviceVersion
	{
		 get { } //Length: 6
	}

	public IEnumerable<DLSSDebugFeatureInfos> dlssFeatureInfos
	{
		 get { } //Length: 155
	}

	public uint ngxVersion
	{
		 get { } //Length: 6
	}

	internal GraphicsDeviceDebugView(uint viewId) { }

	public uint get_deviceVersion() { }

	public IEnumerable<DLSSDebugFeatureInfos> get_dlssFeatureInfos() { }

	public uint get_ngxVersion() { }

}

