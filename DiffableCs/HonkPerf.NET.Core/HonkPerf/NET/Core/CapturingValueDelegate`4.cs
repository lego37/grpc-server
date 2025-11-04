namespace HonkPerf.NET.Core;

[Nullable(0)]
[NullableContext(1)]
public struct CapturingValueDelegate : IValueDelegate<TIn1, TIn2, TOut>
{
	private readonly TCapture capture; //Field offset: 0x0
	private readonly Func<TIn1, TIn2, TCapture, TOut> deleg; //Field offset: 0x0

	public CapturingValueDelegate`4(Func<TIn1, TIn2, TCapture, TOut> func, TCapture capture) { }

	public override TOut Invoke(TIn1 arg1, TIn2 arg2) { }

}

