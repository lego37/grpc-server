namespace Grpc.Core.Internal;

internal class ContextPropagationTokenImpl : ContextPropagationToken
{
	private const ContextPropagationFlags DefaultCoreMask = 65535; //Field offset: 0x0
	internal const ContextPropagationFlags DefaultMask = 65526; //Field offset: 0x0
	private readonly CallSafeHandle parentCall; //Field offset: 0x10
	private readonly DateTime deadline; //Field offset: 0x18
	private readonly CancellationToken cancellationToken; //Field offset: 0x20
	private readonly ContextPropagationOptions options; //Field offset: 0x28

	internal ContextPropagationOptions Options
	{
		internal get { } //Length: 5
	}

	internal CallSafeHandle ParentCall
	{
		internal get { } //Length: 5
	}

	internal CancellationToken ParentCancellationToken
	{
		internal get { } //Length: 5
	}

	internal DateTime ParentDeadline
	{
		internal get { } //Length: 5
	}

	internal ContextPropagationTokenImpl(CallSafeHandle parentCall, DateTime deadline, CancellationToken cancellationToken, ContextPropagationOptions options) { }

	internal ContextPropagationOptions get_Options() { }

	internal CallSafeHandle get_ParentCall() { }

	internal CancellationToken get_ParentCancellationToken() { }

	internal DateTime get_ParentDeadline() { }

}

