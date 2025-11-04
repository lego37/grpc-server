namespace HonkPerf.NET.Core;

[Nullable(0)]
[NullableContext(2)]
public struct PureValueDelegate : IValueDelegate<TIn1, TIn2, TIn3, TOut>
{
	[Nullable(1)]
	private readonly Func<TIn1, TIn2, TIn3, TOut> deleg; //Field offset: 0x0

	[NullableContext(1)]
	public PureValueDelegate`4(Func<TIn1, TIn2, TIn3, TOut> func) { }

	[NullableContext(1)]
	public override TOut Invoke(TIn1 arg1, TIn2 arg2, TIn3 arg3) { }

}

