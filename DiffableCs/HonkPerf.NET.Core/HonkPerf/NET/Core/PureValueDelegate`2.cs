namespace HonkPerf.NET.Core;

[Nullable(0)]
[NullableContext(1)]
public struct PureValueDelegate : IValueDelegate<TIn, TOut>
{
	private readonly Func<TIn, TOut> deleg; //Field offset: 0x0

	public PureValueDelegate`2(Func<TIn, TOut> func) { }

	public override TOut Invoke(TIn arg) { }

}

