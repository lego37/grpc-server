namespace UnityEngine.NVIDIA;

[IsReadOnly]
public struct DLSSDebugFeatureInfos
{
	private readonly bool m_ValidFeature; //Field offset: 0x0
	private readonly uint m_FeatureSlot; //Field offset: 0x4
	private readonly DLSSCommandExecutionData m_ExecData; //Field offset: 0x8
	private readonly DLSSCommandInitializationData m_InitData; //Field offset: 0x40

	public DLSSCommandExecutionData execData
	{
		 get { } //Length: 37
	}

	public uint featureSlot
	{
		 get { } //Length: 6
	}

	public DLSSCommandInitializationData initData
	{
		 get { } //Length: 27
	}

	public bool validFeature
	{
		 get { } //Length: 6
	}

	public DLSSCommandExecutionData get_execData() { }

	public uint get_featureSlot() { }

	public DLSSCommandInitializationData get_initData() { }

	public bool get_validFeature() { }

}

