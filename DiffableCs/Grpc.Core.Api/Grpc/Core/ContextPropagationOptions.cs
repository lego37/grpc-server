namespace Grpc.Core;

public class ContextPropagationOptions
{
	public static readonly ContextPropagationOptions Default; //Field offset: 0x0
	private bool propagateDeadline; //Field offset: 0x10
	private bool propagateCancellation; //Field offset: 0x11

	public bool IsPropagateCancellation
	{
		 get { } //Length: 5
	}

	public bool IsPropagateDeadline
	{
		 get { } //Length: 5
	}

	private static ContextPropagationOptions() { }

	public ContextPropagationOptions(bool propagateDeadline = true, bool propagateCancellation = true) { }

	public bool get_IsPropagateCancellation() { }

	public bool get_IsPropagateDeadline() { }

}

