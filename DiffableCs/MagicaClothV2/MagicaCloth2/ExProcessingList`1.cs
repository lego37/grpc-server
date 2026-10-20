namespace MagicaCloth2;

public class ExProcessingList : IDisposable, IValid
{
	public NativeReference<Int32> Counter; //Field offset: 0x0
	public NativeArray<T> Buffer; //Field offset: 0x0

	public ExProcessingList`1() { }

	public override void Dispose() { }

	public Int32* GetJobSchedulePtr() { }

	public override bool IsValid() { }

	public virtual string ToString() { }

	public void UpdateBuffer(int capacity) { }

}

