namespace UnityEngine.NVIDIA;

public class DLSSContext
{
	private NativeData<DLSSCommandInitializationData> m_InitData; //Field offset: 0x10
	private NativeData<DLSSCommandExecutionData> m_ExecData; //Field offset: 0x18

	public DLSSCommandExecutionData executeData
	{
		 get { } //Length: 27
	}

	internal uint featureSlot
	{
		internal get { } //Length: 26
	}

	[IsReadOnly]
	public DLSSCommandInitializationData initData
	{
		 get { } //Length: 27
	}

	internal DLSSContext() { }

	public DLSSCommandExecutionData get_executeData() { }

	internal uint get_featureSlot() { }

	public DLSSCommandInitializationData get_initData() { }

	internal IntPtr GetExecuteCmdPtr() { }

	internal IntPtr GetInitCmdPtr() { }

	internal void Init(DLSSCommandInitializationData initSettings, uint featureSlot) { }

	internal void Reset() { }

}

