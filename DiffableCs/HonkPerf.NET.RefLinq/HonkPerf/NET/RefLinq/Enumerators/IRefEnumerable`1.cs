namespace HonkPerf.NET.RefLinq.Enumerators;

[NullableContext(1)]
public interface IRefEnumerable
{

	public T Current
	{
		 get { } //Length: 0
	}

	public T get_Current() { }

	public bool MoveNext() { }

}

