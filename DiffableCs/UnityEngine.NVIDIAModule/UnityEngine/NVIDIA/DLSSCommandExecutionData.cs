namespace UnityEngine.NVIDIA;

public struct DLSSCommandExecutionData
{
	public enum Textures
	{
		ColorInput = 0,
		ColorOutput = 1,
		Depth = 2,
		MotionVectors = 3,
		TransparencyMask = 4,
		ExposureTexture = 5,
		BiasColorMask = 6,
	}

	private int m_Reset; //Field offset: 0x0
	private float m_Sharpness; //Field offset: 0x4
	private float m_MVScaleX; //Field offset: 0x8
	private float m_MVScaleY; //Field offset: 0xC
	private float m_JitterOffsetX; //Field offset: 0x10
	private float m_JitterOffsetY; //Field offset: 0x14
	private float m_PreExposure; //Field offset: 0x18
	private uint m_SubrectOffsetX; //Field offset: 0x1C
	private uint m_SubrectOffsetY; //Field offset: 0x20
	private uint m_SubrectWidth; //Field offset: 0x24
	private uint m_SubrectHeight; //Field offset: 0x28
	private uint m_InvertXAxis; //Field offset: 0x2C
	private uint m_InvertYAxis; //Field offset: 0x30
	private uint m_FeatureSlot; //Field offset: 0x34

	internal uint featureSlot
	{
		internal set { } //Length: 4
	}

	public uint invertXAxis
	{
		 set { } //Length: 4
	}

	public uint invertYAxis
	{
		 set { } //Length: 4
	}

	public float jitterOffsetX
	{
		 set { } //Length: 6
	}

	public float jitterOffsetY
	{
		 set { } //Length: 6
	}

	public float mvScaleX
	{
		 set { } //Length: 6
	}

	public float mvScaleY
	{
		 set { } //Length: 6
	}

	public float preExposure
	{
		 set { } //Length: 6
	}

	public int reset
	{
		 set { } //Length: 3
	}

	public float sharpness
	{
		 set { } //Length: 6
	}

	public uint subrectHeight
	{
		 get { } //Length: 6
		 set { } //Length: 4
	}

	public uint subrectOffsetX
	{
		 set { } //Length: 4
	}

	public uint subrectOffsetY
	{
		 set { } //Length: 4
	}

	public uint subrectWidth
	{
		 get { } //Length: 6
		 set { } //Length: 4
	}

	public uint get_subrectHeight() { }

	public uint get_subrectWidth() { }

	internal void set_featureSlot(uint value) { }

	public void set_invertXAxis(uint value) { }

	public void set_invertYAxis(uint value) { }

	public void set_jitterOffsetX(float value) { }

	public void set_jitterOffsetY(float value) { }

	public void set_mvScaleX(float value) { }

	public void set_mvScaleY(float value) { }

	public void set_preExposure(float value) { }

	public void set_reset(int value) { }

	public void set_sharpness(float value) { }

	public void set_subrectHeight(uint value) { }

	public void set_subrectOffsetX(uint value) { }

	public void set_subrectOffsetY(uint value) { }

	public void set_subrectWidth(uint value) { }

}

