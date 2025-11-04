namespace HonkPerf.NET.Core;

[Nullable(0)]
[NullableContext(1)]
public struct CapturingValueDelegate : IValueDelegate<TIn, TOut>
{
	private readonly TCapture capture; //Field offset: 0x0
	private readonly Func<TIn, TCapture, TOut> deleg; //Field offset: 0x0

	public CapturingValueDelegate`3(Func<TIn, TCapture, TOut> func, TCapture capture) { }

	public override TOut Invoke(TIn arg) { }

}

