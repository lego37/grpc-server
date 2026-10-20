namespace UnityEngine.NVIDIA;

internal class NativeStr : IDisposable
{
	private string m_Str; //Field offset: 0x10
	private IntPtr m_MarshalledString; //Field offset: 0x18

	public IntPtr Ptr
	{
		 get { } //Length: 7
	}

	public string Str
	{
		 set { } //Length: 399
	}

	public NativeStr() { }

	public override void Dispose() { }

	protected override void Dispose(bool disposing) { }

	protected virtual void Finalize() { }

	public IntPtr get_Ptr() { }

	public void set_Str(string value) { }

}

