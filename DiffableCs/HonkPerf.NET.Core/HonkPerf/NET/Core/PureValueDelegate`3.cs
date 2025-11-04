namespace HonkPerf.NET.Core;

[Nullable(0)]
[NullableContext(1)]
public struct PureValueDelegate : IValueDelegate<TIn1, TIn2, TOut>
{
	private readonly Func<TIn1, TIn2, TOut> deleg; //Field offset: 0x0

	public PureValueDelegate`3(Func<TIn1, TIn2, TOut> func) { }

	public override TOut Invoke(TIn1 arg1, TIn2 arg2) { }

}

