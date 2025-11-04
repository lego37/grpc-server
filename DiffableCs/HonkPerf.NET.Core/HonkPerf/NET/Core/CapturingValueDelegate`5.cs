namespace HonkPerf.NET.Core;

[Nullable(0)]
[NullableContext(2)]
public struct CapturingValueDelegate : IValueDelegate<TIn1, TIn2, TIn3, TOut>
{
	[Nullable(1)]
	private readonly TCapture capture; //Field offset: 0x0
	[Nullable(1)]
	private readonly Func<TIn1, TIn2, TIn3, TCapture, TOut> deleg; //Field offset: 0x0

	[NullableContext(1)]
	public CapturingValueDelegate`5(Func<TIn1, TIn2, TIn3, TCapture, TOut> func, TCapture capture) { }

	[NullableContext(1)]
	public override TOut Invoke(TIn1 arg1, TIn2 arg2, TIn3 arg3) { }

}

