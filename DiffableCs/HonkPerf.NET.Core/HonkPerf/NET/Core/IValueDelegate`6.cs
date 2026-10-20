namespace HonkPerf.NET.Core;

[NullableContext(2)]
public interface IValueDelegate
{

	[NullableContext(1)]
	public TOut Invoke(TIn1 arg1, TIn2 arg2, TIn3 arg3, TIn4 arg4, TIn5 arg5) { }

}

