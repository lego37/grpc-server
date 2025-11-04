namespace UnityEngine.NVIDIA;

public struct DLSSCommandInitializationData
{
	private uint m_InputRTWidth; //Field offset: 0x0
	private uint m_InputRTHeight; //Field offset: 0x4
	private uint m_OutputRTWidth; //Field offset: 0x8
	private uint m_OutputRTHeight; //Field offset: 0xC
	private DLSSQuality m_Quality; //Field offset: 0x10
	private DLSSFeatureFlags m_Flags; //Field offset: 0x14
	private uint m_FeatureSlot; //Field offset: 0x18

	internal uint featureSlot
	{
		internal get { } //Length: 6
		internal set { } //Length: 4
	}

	public uint inputRTHeight
	{
		 set { } //Length: 4
	}

	public uint inputRTWidth
	{
		 set { } //Length: 3
	}

	public uint outputRTHeight
	{
		 get { } //Length: 6
		 set { } //Length: 4
	}

	public uint outputRTWidth
	{
		 get { } //Length: 6
		 set { } //Length: 4
	}

	public DLSSQuality quality
	{
		 get { } //Length: 6
		 set { } //Length: 876
	}

	internal uint get_featureSlot() { }

	public uint get_outputRTHeight() { }

	public uint get_outputRTWidth() { }

	public DLSSQuality get_quality() { }

	internal void set_featureSlot(uint value) { }

	public void set_inputRTHeight(uint value) { }

	public void set_inputRTWidth(uint value) { }

	public void set_outputRTHeight(uint value) { }

	public void set_outputRTWidth(uint value) { }

	public void set_quality(DLSSQuality value) { }

	public void SetFlag(DLSSFeatureFlags flag, bool value) { }

}

