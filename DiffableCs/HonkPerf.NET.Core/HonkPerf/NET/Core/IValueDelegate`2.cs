namespace HonkPerf.NET.Core;

[NullableContext(2)]
public interface IValueDelegate
{

	[NullableContext(1)]
	public TOut Invoke(TIn arg) { }

}

