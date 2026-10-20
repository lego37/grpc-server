namespace Uncapped;

public class BlurCustomPass : CustomPass
{
	[SerializeField]
	private float _radius; //Field offset: 0x90
	[SerializeField]
	private int _sampleCount; //Field offset: 0x94
	private RTHandle _blurIntermediateSink; //Field offset: 0x98
	private RTHandle _blurOutput; //Field offset: 0xA0
	private Vector4 _rtHandleScaleLastFrame; //Field offset: 0xA8
	[CompilerGenerated]
	private EventHandler Rescale; //Field offset: 0xB8
	[CompilerGenerated]
	private EventHandler Reload; //Field offset: 0xC0

	public event EventHandler Reload
	{
		[CompilerGenerated]
		 add { } //Length: 235
		[CompilerGenerated]
		 remove { } //Length: 235
	}

	public event EventHandler Rescale
	{
		[CompilerGenerated]
		 add { } //Length: 235
		[CompilerGenerated]
		 remove { } //Length: 235
	}

	public RTHandle BlurredMainCameraRTV
	{
		 get { } //Length: 8
	}

	public BlurCustomPass() { }

	[CompilerGenerated]
	public void add_Reload(EventHandler value) { }

	[CompilerGenerated]
	public void add_Rescale(EventHandler value) { }

	protected virtual void Cleanup() { }

	protected virtual void Execute(CustomPassContext ctx) { }

	public RTHandle get_BlurredMainCameraRTV() { }

	[CompilerGenerated]
	public void remove_Reload(EventHandler value) { }

	[CompilerGenerated]
	public void remove_Rescale(EventHandler value) { }

	protected virtual void Setup(ScriptableRenderContext renderContext, CommandBuffer cmd) { }

}

