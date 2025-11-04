namespace HonkPerf.NET.Core;

[Nullable(0)]
[NullableContext(2)]
public struct PureValueDelegate : IValueDelegate<TIn1, TIn2, TIn3, TIn4, TOut>
{
	[Nullable(1)]
	private readonly Func<TIn1, TIn2, TIn3, TIn4, TOut> deleg; //Field offset: 0x0

	[NullableContext(1)]
	public PureValueDelegate`5(Func<TIn1, TIn2, TIn3, TIn4, TOut> func) { }

	[NullableContext(1)]
	public override TOut Invoke(TIn1 arg1, TIn2 arg2, TIn3 arg3, TIn4 arg4) { }

}

