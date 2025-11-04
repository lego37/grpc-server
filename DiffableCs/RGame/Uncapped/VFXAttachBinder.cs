namespace Uncapped;

public class VFXAttachBinder : VFXBinderBase, IDisposable
{
	[VFXType(Usage::GraphicsBuffer (2), null)]
	internal struct AttachData
	{
		public Vector3 Position; //Field offset: 0x0
		public float Moving; //Field offset: 0xC
		public Vector3 Forward; //Field offset: 0x10
		public float Valid; //Field offset: 0x1C
		public float FadeFactor; //Field offset: 0x20

	}

	[VFXPropertyBinding(new IL2CPP_TYPE_STRING[] {"System.Single"}])]
	public ExposedProperty BufferProperty; //Field offset: 0x28
	[VFXPropertyBinding(new IL2CPP_TYPE_STRING[] {"System.Single"}])]
	public ExposedProperty LifetimeProperty; //Field offset: 0x30
	[SerializeField]
	private int _bufferSize; //Field offset: 0x38
	private GraphicsBuffer _buffer; //Field offset: 0x40
	private AttachData[] _data; //Field offset: 0x48
	private bool _dirty; //Field offset: 0x50

	public int MaxInstances
	{
		 get { } //Length: 4
	}

	public VFXAttachBinder() { }

	public override void Dispose() { }

	private void EnsureBuffer() { }

	public int get_MaxInstances() { }

	public virtual bool IsValid(VisualEffect component) { }

	public void SetInvalid(int index) { }

	public void SetPositionDirectionFade(int index, Vector3 position, Vector3 forward, bool moving, float fadeFactor) { }

	public virtual void UpdateBinding(VisualEffect component) { }

}

