namespace UnityEngine.NVIDIA;

[IsReadOnly]
public struct OptimalDLSSSettingsData
{
	private readonly uint m_OutRenderWidth; //Field offset: 0x0
	private readonly uint m_OutRenderHeight; //Field offset: 0x4
	private readonly float m_Sharpness; //Field offset: 0x8
	private readonly uint m_MaxWidth; //Field offset: 0xC
	private readonly uint m_MaxHeight; //Field offset: 0x10
	private readonly uint m_MinWidth; //Field offset: 0x14
	private readonly uint m_MinHeight; //Field offset: 0x18

	public uint maxHeight
	{
		 get { } //Length: 6
	}

	public uint maxWidth
	{
		 get { } //Length: 6
	}

	public uint minHeight
	{
		 get { } //Length: 6
	}

	public uint minWidth
	{
		 get { } //Length: 6
	}

	public uint outRenderHeight
	{
		 get { } //Length: 6
	}

	public uint outRenderWidth
	{
		 get { } //Length: 5
	}

	public float sharpness
	{
		 get { } //Length: 8
	}

	public uint get_maxHeight() { }

	public uint get_maxWidth() { }

	public uint get_minHeight() { }

	public uint get_minWidth() { }

	public uint get_outRenderHeight() { }

	public uint get_outRenderWidth() { }

	public float get_sharpness() { }

}

