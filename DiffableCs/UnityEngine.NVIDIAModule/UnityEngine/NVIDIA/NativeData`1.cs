namespace UnityEngine.NVIDIA;

internal class NativeData : IDisposable
{
	private IntPtr m_MarshalledValue; //Field offset: 0x0
	public T Value; //Field offset: 0x0

	public IntPtr Ptr
	{
		 get { } //Length: 92
	}

	public NativeData`1() { }

	public override void Dispose() { }

	protected override void Dispose(bool disposing) { }

	protected virtual void Finalize() { }

	public IntPtr get_Ptr() { }

}

