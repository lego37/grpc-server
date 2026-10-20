namespace UnityEngine.Rendering.HighDefinition;

public struct GlobalPostProcessSettings
{
	public const int k_MinLutSize = 16; //Field offset: 0x0
	public const int k_MaxLutSize = 65; //Field offset: 0x0
	[Range(16, 65)]
	[SerializeField]
	private int m_LutSize; //Field offset: 0x0
	[FormerlySerializedAs("m_LutFormat")]
	public GradingLutFormat lutFormat; //Field offset: 0x4
	public PostProcessBufferFormat bufferFormat; //Field offset: 0x8

	public int lutSize
	{
		 get { } //Length: 3
		 set { } //Length: 27
	}

	internal bool supportsAlpha
	{
		internal get { } //Length: 8
	}

	public int get_lutSize() { }

	internal bool get_supportsAlpha() { }

	internal static GlobalPostProcessSettings NewDefault() { }

	public void set_lutSize(int value) { }

}

