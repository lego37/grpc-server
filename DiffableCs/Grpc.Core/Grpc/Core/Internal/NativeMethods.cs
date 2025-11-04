namespace Grpc.Core.Internal;

internal class NativeMethods
{
	internal class Delegates
	{
		internal sealed class gprsharp_convert_clock_type_delegate : MulticastDelegate
		{

			public gprsharp_convert_clock_type_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(Timespec t, ClockType targetClock, AsyncCallback callback, object object) { }

			public override Timespec EndInvoke(IAsyncResult result) { }

			public override Timespec Invoke(Timespec t, ClockType targetClock) { }

		}

		internal sealed class gprsharp_free_delegate : MulticastDelegate
		{

			public gprsharp_free_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(IntPtr ptr, AsyncCallback callback, object object) { }

			public override void EndInvoke(IAsyncResult result) { }

			public override void Invoke(IntPtr ptr) { }

		}

		internal sealed class gprsharp_inf_future_delegate : MulticastDelegate
		{

			public gprsharp_inf_future_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(ClockType clockType, AsyncCallback callback, object object) { }

			public override Timespec EndInvoke(IAsyncResult result) { }

			public override Timespec Invoke(ClockType clockType) { }

		}

		internal sealed class gprsharp_inf_past_delegate : MulticastDelegate
		{

			public gprsharp_inf_past_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(ClockType clockType, AsyncCallback callback, object object) { }

			public override Timespec EndInvoke(IAsyncResult result) { }

			public override Timespec Invoke(ClockType clockType) { }

		}

		internal sealed class gprsharp_now_delegate : MulticastDelegate
		{

			public gprsharp_now_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(ClockType clockType, AsyncCallback callback, object object) { }

			public override Timespec EndInvoke(IAsyncResult result) { }

			public override Timespec Invoke(ClockType clockType) { }

		}

		internal sealed class gprsharp_sizeof_timespec_delegate : MulticastDelegate
		{

			public gprsharp_sizeof_timespec_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(AsyncCallback callback, object object) { }

			public override int EndInvoke(IAsyncResult result) { }

			public override int Invoke() { }

		}

		internal sealed class grpcsharp_auth_context_peer_identity_property_name_delegate : MulticastDelegate
		{

			public grpcsharp_auth_context_peer_identity_property_name_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(AuthContextSafeHandle authContext, AsyncCallback callback, object object) { }

			public override IntPtr EndInvoke(IAsyncResult result) { }

			public override IntPtr Invoke(AuthContextSafeHandle authContext) { }

		}

		internal sealed class grpcsharp_auth_context_property_iterator_delegate : MulticastDelegate
		{

			public grpcsharp_auth_context_property_iterator_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(AuthContextSafeHandle authContext, AsyncCallback callback, object object) { }

			public override NativeAuthPropertyIterator EndInvoke(IAsyncResult result) { }

			public override NativeAuthPropertyIterator Invoke(AuthContextSafeHandle authContext) { }

		}

		internal sealed class grpcsharp_auth_context_release_delegate : MulticastDelegate
		{

			public grpcsharp_auth_context_release_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(IntPtr authContext, AsyncCallback callback, object object) { }

			public override void EndInvoke(IAsyncResult result) { }

			public override void Invoke(IntPtr authContext) { }

		}

		internal sealed class grpcsharp_auth_property_iterator_next_delegate : MulticastDelegate
		{

			public grpcsharp_auth_property_iterator_next_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(ref NativeAuthPropertyIterator iterator, AsyncCallback callback, object object) { }

			public override IntPtr EndInvoke(ref NativeAuthPropertyIterator iterator, IAsyncResult result) { }

			public override IntPtr Invoke(ref NativeAuthPropertyIterator iterator) { }

		}

		internal sealed class grpcsharp_batch_context_create_delegate : MulticastDelegate
		{

			public grpcsharp_batch_context_create_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(AsyncCallback callback, object object) { }

			public override BatchContextSafeHandle EndInvoke(IAsyncResult result) { }

			public override BatchContextSafeHandle Invoke() { }

		}

		internal sealed class grpcsharp_batch_context_destroy_delegate : MulticastDelegate
		{

			public grpcsharp_batch_context_destroy_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(IntPtr ctx, AsyncCallback callback, object object) { }

			public override void EndInvoke(IAsyncResult result) { }

			public override void Invoke(IntPtr ctx) { }

		}

		internal sealed class grpcsharp_batch_context_recv_close_on_server_cancelled_delegate : MulticastDelegate
		{

			public grpcsharp_batch_context_recv_close_on_server_cancelled_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(BatchContextSafeHandle ctx, AsyncCallback callback, object object) { }

			public override int EndInvoke(IAsyncResult result) { }

			public override int Invoke(BatchContextSafeHandle ctx) { }

		}

		internal sealed class grpcsharp_batch_context_recv_initial_metadata_delegate : MulticastDelegate
		{

			public grpcsharp_batch_context_recv_initial_metadata_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(BatchContextSafeHandle ctx, AsyncCallback callback, object object) { }

			public override IntPtr EndInvoke(IAsyncResult result) { }

			public override IntPtr Invoke(BatchContextSafeHandle ctx) { }

		}

		internal sealed class grpcsharp_batch_context_recv_message_length_delegate : MulticastDelegate
		{

			public grpcsharp_batch_context_recv_message_length_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(BatchContextSafeHandle ctx, AsyncCallback callback, object object) { }

			public override IntPtr EndInvoke(IAsyncResult result) { }

			public override IntPtr Invoke(BatchContextSafeHandle ctx) { }

		}

		internal sealed class grpcsharp_batch_context_recv_message_next_slice_peek_delegate : MulticastDelegate
		{

			public grpcsharp_batch_context_recv_message_next_slice_peek_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(BatchContextSafeHandle ctx, out UIntPtr sliceLen, out IntPtr sliceDataPtr, AsyncCallback callback, object object) { }

			public override int EndInvoke(out UIntPtr sliceLen, out IntPtr sliceDataPtr, IAsyncResult result) { }

			public override int Invoke(BatchContextSafeHandle ctx, out UIntPtr sliceLen, out IntPtr sliceDataPtr) { }

		}

		internal sealed class grpcsharp_batch_context_recv_status_on_client_details_delegate : MulticastDelegate
		{

			public grpcsharp_batch_context_recv_status_on_client_details_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(BatchContextSafeHandle ctx, out UIntPtr detailsLength, AsyncCallback callback, object object) { }

			public override IntPtr EndInvoke(out UIntPtr detailsLength, IAsyncResult result) { }

			public override IntPtr Invoke(BatchContextSafeHandle ctx, out UIntPtr detailsLength) { }

		}

		internal sealed class grpcsharp_batch_context_recv_status_on_client_error_string_delegate : MulticastDelegate
		{

			public grpcsharp_batch_context_recv_status_on_client_error_string_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(BatchContextSafeHandle ctx, AsyncCallback callback, object object) { }

			public override IntPtr EndInvoke(IAsyncResult result) { }

			public override IntPtr Invoke(BatchContextSafeHandle ctx) { }

		}

		internal sealed class grpcsharp_batch_context_recv_status_on_client_status_delegate : MulticastDelegate
		{

			public grpcsharp_batch_context_recv_status_on_client_status_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(BatchContextSafeHandle ctx, AsyncCallback callback, object object) { }

			public override StatusCode EndInvoke(IAsyncResult result) { }

			public override StatusCode Invoke(BatchContextSafeHandle ctx) { }

		}

		internal sealed class grpcsharp_batch_context_recv_status_on_client_trailing_metadata_delegate : MulticastDelegate
		{

			public grpcsharp_batch_context_recv_status_on_client_trailing_metadata_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(BatchContextSafeHandle ctx, AsyncCallback callback, object object) { }

			public override IntPtr EndInvoke(IAsyncResult result) { }

			public override IntPtr Invoke(BatchContextSafeHandle ctx) { }

		}

		internal sealed class grpcsharp_batch_context_reset_delegate : MulticastDelegate
		{

			public grpcsharp_batch_context_reset_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(BatchContextSafeHandle ctx, AsyncCallback callback, object object) { }

			public override void EndInvoke(IAsyncResult result) { }

			public override void Invoke(BatchContextSafeHandle ctx) { }

		}

		internal sealed class grpcsharp_call_auth_context_delegate : MulticastDelegate
		{

			public grpcsharp_call_auth_context_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(CallSafeHandle call, AsyncCallback callback, object object) { }

			public override AuthContextSafeHandle EndInvoke(IAsyncResult result) { }

			public override AuthContextSafeHandle Invoke(CallSafeHandle call) { }

		}

		internal sealed class grpcsharp_call_cancel_delegate : MulticastDelegate
		{

			public grpcsharp_call_cancel_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(CallSafeHandle call, AsyncCallback callback, object object) { }

			public override CallError EndInvoke(IAsyncResult result) { }

			public override CallError Invoke(CallSafeHandle call) { }

		}

		internal sealed class grpcsharp_call_cancel_with_status_delegate : MulticastDelegate
		{

			public grpcsharp_call_cancel_with_status_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(CallSafeHandle call, StatusCode status, string description, AsyncCallback callback, object object) { }

			public override CallError EndInvoke(IAsyncResult result) { }

			public override CallError Invoke(CallSafeHandle call, StatusCode status, string description) { }

		}

		internal sealed class grpcsharp_call_credentials_release_delegate : MulticastDelegate
		{

			public grpcsharp_call_credentials_release_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(IntPtr credentials, AsyncCallback callback, object object) { }

			public override void EndInvoke(IAsyncResult result) { }

			public override void Invoke(IntPtr credentials) { }

		}

		internal sealed class grpcsharp_call_destroy_delegate : MulticastDelegate
		{

			public grpcsharp_call_destroy_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(IntPtr call, AsyncCallback callback, object object) { }

			public override void EndInvoke(IAsyncResult result) { }

			public override void Invoke(IntPtr call) { }

		}

		internal sealed class grpcsharp_call_get_peer_delegate : MulticastDelegate
		{

			public grpcsharp_call_get_peer_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(CallSafeHandle call, AsyncCallback callback, object object) { }

			public override CStringSafeHandle EndInvoke(IAsyncResult result) { }

			public override CStringSafeHandle Invoke(CallSafeHandle call) { }

		}

		internal sealed class grpcsharp_call_recv_initial_metadata_delegate : MulticastDelegate
		{

			public grpcsharp_call_recv_initial_metadata_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(CallSafeHandle call, BatchContextSafeHandle ctx, AsyncCallback callback, object object) { }

			public override CallError EndInvoke(IAsyncResult result) { }

			public override CallError Invoke(CallSafeHandle call, BatchContextSafeHandle ctx) { }

		}

		internal sealed class grpcsharp_call_recv_message_delegate : MulticastDelegate
		{

			public grpcsharp_call_recv_message_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(CallSafeHandle call, BatchContextSafeHandle ctx, AsyncCallback callback, object object) { }

			public override CallError EndInvoke(IAsyncResult result) { }

			public override CallError Invoke(CallSafeHandle call, BatchContextSafeHandle ctx) { }

		}

		internal sealed class grpcsharp_call_send_close_from_client_delegate : MulticastDelegate
		{

			public grpcsharp_call_send_close_from_client_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(CallSafeHandle call, BatchContextSafeHandle ctx, AsyncCallback callback, object object) { }

			public override CallError EndInvoke(IAsyncResult result) { }

			public override CallError Invoke(CallSafeHandle call, BatchContextSafeHandle ctx) { }

		}

		internal sealed class grpcsharp_call_send_initial_metadata_delegate : MulticastDelegate
		{

			public grpcsharp_call_send_initial_metadata_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(CallSafeHandle call, BatchContextSafeHandle ctx, MetadataArraySafeHandle metadataArray, AsyncCallback callback, object object) { }

			public override CallError EndInvoke(IAsyncResult result) { }

			public override CallError Invoke(CallSafeHandle call, BatchContextSafeHandle ctx, MetadataArraySafeHandle metadataArray) { }

		}

		internal sealed class grpcsharp_call_send_message_delegate : MulticastDelegate
		{

			public grpcsharp_call_send_message_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(CallSafeHandle call, BatchContextSafeHandle ctx, SliceBufferSafeHandle sendBuffer, WriteFlags writeFlags, int sendEmptyInitialMetadata, AsyncCallback callback, object object) { }

			public override CallError EndInvoke(IAsyncResult result) { }

			public override CallError Invoke(CallSafeHandle call, BatchContextSafeHandle ctx, SliceBufferSafeHandle sendBuffer, WriteFlags writeFlags, int sendEmptyInitialMetadata) { }

		}

		internal sealed class grpcsharp_call_send_status_from_server_delegate : MulticastDelegate
		{

			public grpcsharp_call_send_status_from_server_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(CallSafeHandle call, BatchContextSafeHandle ctx, StatusCode statusCode, IntPtr statusMessage, UIntPtr statusMessageLen, MetadataArraySafeHandle metadataArray, int sendEmptyInitialMetadata, SliceBufferSafeHandle optionalSendBuffer, WriteFlags writeFlags, AsyncCallback callback, object object) { }

			public override CallError EndInvoke(IAsyncResult result) { }

			public override CallError Invoke(CallSafeHandle call, BatchContextSafeHandle ctx, StatusCode statusCode, IntPtr statusMessage, UIntPtr statusMessageLen, MetadataArraySafeHandle metadataArray, int sendEmptyInitialMetadata, SliceBufferSafeHandle optionalSendBuffer, WriteFlags writeFlags) { }

		}

		internal sealed class grpcsharp_call_set_credentials_delegate : MulticastDelegate
		{

			public grpcsharp_call_set_credentials_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(CallSafeHandle call, CallCredentialsSafeHandle credentials, AsyncCallback callback, object object) { }

			public override CallError EndInvoke(IAsyncResult result) { }

			public override CallError Invoke(CallSafeHandle call, CallCredentialsSafeHandle credentials) { }

		}

		internal sealed class grpcsharp_call_start_client_streaming_delegate : MulticastDelegate
		{

			public grpcsharp_call_start_client_streaming_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(CallSafeHandle call, BatchContextSafeHandle ctx, MetadataArraySafeHandle metadataArray, CallFlags metadataFlags, AsyncCallback callback, object object) { }

			public override CallError EndInvoke(IAsyncResult result) { }

			public override CallError Invoke(CallSafeHandle call, BatchContextSafeHandle ctx, MetadataArraySafeHandle metadataArray, CallFlags metadataFlags) { }

		}

		internal sealed class grpcsharp_call_start_duplex_streaming_delegate : MulticastDelegate
		{

			public grpcsharp_call_start_duplex_streaming_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(CallSafeHandle call, BatchContextSafeHandle ctx, MetadataArraySafeHandle metadataArray, CallFlags metadataFlags, AsyncCallback callback, object object) { }

			public override CallError EndInvoke(IAsyncResult result) { }

			public override CallError Invoke(CallSafeHandle call, BatchContextSafeHandle ctx, MetadataArraySafeHandle metadataArray, CallFlags metadataFlags) { }

		}

		internal sealed class grpcsharp_call_start_server_streaming_delegate : MulticastDelegate
		{

			public grpcsharp_call_start_server_streaming_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(CallSafeHandle call, BatchContextSafeHandle ctx, SliceBufferSafeHandle sendBuffer, WriteFlags writeFlags, MetadataArraySafeHandle metadataArray, CallFlags metadataFlags, AsyncCallback callback, object object) { }

			public override CallError EndInvoke(IAsyncResult result) { }

			public override CallError Invoke(CallSafeHandle call, BatchContextSafeHandle ctx, SliceBufferSafeHandle sendBuffer, WriteFlags writeFlags, MetadataArraySafeHandle metadataArray, CallFlags metadataFlags) { }

		}

		internal sealed class grpcsharp_call_start_serverside_delegate : MulticastDelegate
		{

			public grpcsharp_call_start_serverside_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(CallSafeHandle call, BatchContextSafeHandle ctx, AsyncCallback callback, object object) { }

			public override CallError EndInvoke(IAsyncResult result) { }

			public override CallError Invoke(CallSafeHandle call, BatchContextSafeHandle ctx) { }

		}

		internal sealed class grpcsharp_call_start_unary_delegate : MulticastDelegate
		{

			public grpcsharp_call_start_unary_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(CallSafeHandle call, BatchContextSafeHandle ctx, SliceBufferSafeHandle sendBuffer, WriteFlags writeFlags, MetadataArraySafeHandle metadataArray, CallFlags metadataFlags, AsyncCallback callback, object object) { }

			public override CallError EndInvoke(IAsyncResult result) { }

			public override CallError Invoke(CallSafeHandle call, BatchContextSafeHandle ctx, SliceBufferSafeHandle sendBuffer, WriteFlags writeFlags, MetadataArraySafeHandle metadataArray, CallFlags metadataFlags) { }

		}

		internal sealed class grpcsharp_channel_args_create_delegate : MulticastDelegate
		{

			public grpcsharp_channel_args_create_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(UIntPtr numArgs, AsyncCallback callback, object object) { }

			public override ChannelArgsSafeHandle EndInvoke(IAsyncResult result) { }

			public override ChannelArgsSafeHandle Invoke(UIntPtr numArgs) { }

		}

		internal sealed class grpcsharp_channel_args_destroy_delegate : MulticastDelegate
		{

			public grpcsharp_channel_args_destroy_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(IntPtr args, AsyncCallback callback, object object) { }

			public override void EndInvoke(IAsyncResult result) { }

			public override void Invoke(IntPtr args) { }

		}

		internal sealed class grpcsharp_channel_args_set_integer_delegate : MulticastDelegate
		{

			public grpcsharp_channel_args_set_integer_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(ChannelArgsSafeHandle args, UIntPtr index, string key, int value, AsyncCallback callback, object object) { }

			public override void EndInvoke(IAsyncResult result) { }

			public override void Invoke(ChannelArgsSafeHandle args, UIntPtr index, string key, int value) { }

		}

		internal sealed class grpcsharp_channel_args_set_string_delegate : MulticastDelegate
		{

			public grpcsharp_channel_args_set_string_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(ChannelArgsSafeHandle args, UIntPtr index, string key, string value, AsyncCallback callback, object object) { }

			public override void EndInvoke(IAsyncResult result) { }

			public override void Invoke(ChannelArgsSafeHandle args, UIntPtr index, string key, string value) { }

		}

		internal sealed class grpcsharp_channel_check_connectivity_state_delegate : MulticastDelegate
		{

			public grpcsharp_channel_check_connectivity_state_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(ChannelSafeHandle channel, int tryToConnect, AsyncCallback callback, object object) { }

			public override ChannelState EndInvoke(IAsyncResult result) { }

			public override ChannelState Invoke(ChannelSafeHandle channel, int tryToConnect) { }

		}

		internal sealed class grpcsharp_channel_create_call_delegate : MulticastDelegate
		{

			public grpcsharp_channel_create_call_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(ChannelSafeHandle channel, CallSafeHandle parentCall, ContextPropagationFlags propagationMask, CompletionQueueSafeHandle cq, string method, string host, Timespec deadline, AsyncCallback callback, object object) { }

			public override CallSafeHandle EndInvoke(IAsyncResult result) { }

			public override CallSafeHandle Invoke(ChannelSafeHandle channel, CallSafeHandle parentCall, ContextPropagationFlags propagationMask, CompletionQueueSafeHandle cq, string method, string host, Timespec deadline) { }

		}

		internal sealed class grpcsharp_channel_credentials_release_delegate : MulticastDelegate
		{

			public grpcsharp_channel_credentials_release_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(IntPtr credentials, AsyncCallback callback, object object) { }

			public override void EndInvoke(IAsyncResult result) { }

			public override void Invoke(IntPtr credentials) { }

		}

		internal sealed class grpcsharp_channel_destroy_delegate : MulticastDelegate
		{

			public grpcsharp_channel_destroy_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(IntPtr channel, AsyncCallback callback, object object) { }

			public override void EndInvoke(IAsyncResult result) { }

			public override void Invoke(IntPtr channel) { }

		}

		internal sealed class grpcsharp_channel_get_target_delegate : MulticastDelegate
		{

			public grpcsharp_channel_get_target_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(ChannelSafeHandle call, AsyncCallback callback, object object) { }

			public override CStringSafeHandle EndInvoke(IAsyncResult result) { }

			public override CStringSafeHandle Invoke(ChannelSafeHandle call) { }

		}

		internal sealed class grpcsharp_channel_watch_connectivity_state_delegate : MulticastDelegate
		{

			public grpcsharp_channel_watch_connectivity_state_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(ChannelSafeHandle channel, ChannelState lastObservedState, Timespec deadline, CompletionQueueSafeHandle cq, BatchContextSafeHandle ctx, AsyncCallback callback, object object) { }

			public override void EndInvoke(IAsyncResult result) { }

			public override void Invoke(ChannelSafeHandle channel, ChannelState lastObservedState, Timespec deadline, CompletionQueueSafeHandle cq, BatchContextSafeHandle ctx) { }

		}

		internal sealed class grpcsharp_completion_queue_create_async_delegate : MulticastDelegate
		{

			public grpcsharp_completion_queue_create_async_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(AsyncCallback callback, object object) { }

			public override CompletionQueueSafeHandle EndInvoke(IAsyncResult result) { }

			public override CompletionQueueSafeHandle Invoke() { }

		}

		internal sealed class grpcsharp_completion_queue_create_sync_delegate : MulticastDelegate
		{

			public grpcsharp_completion_queue_create_sync_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(AsyncCallback callback, object object) { }

			public override CompletionQueueSafeHandle EndInvoke(IAsyncResult result) { }

			public override CompletionQueueSafeHandle Invoke() { }

		}

		internal sealed class grpcsharp_completion_queue_destroy_delegate : MulticastDelegate
		{

			public grpcsharp_completion_queue_destroy_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(IntPtr cq, AsyncCallback callback, object object) { }

			public override void EndInvoke(IAsyncResult result) { }

			public override void Invoke(IntPtr cq) { }

		}

		internal sealed class grpcsharp_completion_queue_next_delegate : MulticastDelegate
		{

			public grpcsharp_completion_queue_next_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(CompletionQueueSafeHandle cq, AsyncCallback callback, object object) { }

			public override CompletionQueueEvent EndInvoke(IAsyncResult result) { }

			public override CompletionQueueEvent Invoke(CompletionQueueSafeHandle cq) { }

		}

		internal sealed class grpcsharp_completion_queue_pluck_delegate : MulticastDelegate
		{

			public grpcsharp_completion_queue_pluck_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(CompletionQueueSafeHandle cq, IntPtr tag, AsyncCallback callback, object object) { }

			public override CompletionQueueEvent EndInvoke(IAsyncResult result) { }

			public override CompletionQueueEvent Invoke(CompletionQueueSafeHandle cq, IntPtr tag) { }

		}

		internal sealed class grpcsharp_completion_queue_shutdown_delegate : MulticastDelegate
		{

			public grpcsharp_completion_queue_shutdown_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(CompletionQueueSafeHandle cq, AsyncCallback callback, object object) { }

			public override void EndInvoke(IAsyncResult result) { }

			public override void Invoke(CompletionQueueSafeHandle cq) { }

		}

		internal sealed class grpcsharp_composite_call_credentials_create_delegate : MulticastDelegate
		{

			public grpcsharp_composite_call_credentials_create_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(CallCredentialsSafeHandle creds1, CallCredentialsSafeHandle creds2, AsyncCallback callback, object object) { }

			public override CallCredentialsSafeHandle EndInvoke(IAsyncResult result) { }

			public override CallCredentialsSafeHandle Invoke(CallCredentialsSafeHandle creds1, CallCredentialsSafeHandle creds2) { }

		}

		internal sealed class grpcsharp_composite_channel_credentials_create_delegate : MulticastDelegate
		{

			public grpcsharp_composite_channel_credentials_create_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(ChannelCredentialsSafeHandle channelCreds, CallCredentialsSafeHandle callCreds, AsyncCallback callback, object object) { }

			public override ChannelCredentialsSafeHandle EndInvoke(IAsyncResult result) { }

			public override ChannelCredentialsSafeHandle Invoke(ChannelCredentialsSafeHandle channelCreds, CallCredentialsSafeHandle callCreds) { }

		}

		internal sealed class grpcsharp_init_delegate : MulticastDelegate
		{

			public grpcsharp_init_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(AsyncCallback callback, object object) { }

			public override void EndInvoke(IAsyncResult result) { }

			public override void Invoke() { }

		}

		internal sealed class grpcsharp_insecure_channel_create_delegate : MulticastDelegate
		{

			public grpcsharp_insecure_channel_create_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(string target, ChannelArgsSafeHandle channelArgs, AsyncCallback callback, object object) { }

			public override ChannelSafeHandle EndInvoke(IAsyncResult result) { }

			public override ChannelSafeHandle Invoke(string target, ChannelArgsSafeHandle channelArgs) { }

		}

		internal sealed class grpcsharp_metadata_array_add_delegate : MulticastDelegate
		{

			public grpcsharp_metadata_array_add_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(MetadataArraySafeHandle array, string key, Byte[] value, UIntPtr valueLength, AsyncCallback callback, object object) { }

			public override void EndInvoke(IAsyncResult result) { }

			public override void Invoke(MetadataArraySafeHandle array, string key, Byte[] value, UIntPtr valueLength) { }

		}

		internal sealed class grpcsharp_metadata_array_count_delegate : MulticastDelegate
		{

			public grpcsharp_metadata_array_count_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(IntPtr metadataArray, AsyncCallback callback, object object) { }

			public override UIntPtr EndInvoke(IAsyncResult result) { }

			public override UIntPtr Invoke(IntPtr metadataArray) { }

		}

		internal sealed class grpcsharp_metadata_array_create_delegate : MulticastDelegate
		{

			public grpcsharp_metadata_array_create_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(UIntPtr capacity, AsyncCallback callback, object object) { }

			public override MetadataArraySafeHandle EndInvoke(IAsyncResult result) { }

			public override MetadataArraySafeHandle Invoke(UIntPtr capacity) { }

		}

		internal sealed class grpcsharp_metadata_array_destroy_full_delegate : MulticastDelegate
		{

			public grpcsharp_metadata_array_destroy_full_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(IntPtr array, AsyncCallback callback, object object) { }

			public override void EndInvoke(IAsyncResult result) { }

			public override void Invoke(IntPtr array) { }

		}

		internal sealed class grpcsharp_metadata_array_get_key_delegate : MulticastDelegate
		{

			public grpcsharp_metadata_array_get_key_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(IntPtr metadataArray, UIntPtr index, out UIntPtr keyLength, AsyncCallback callback, object object) { }

			public override IntPtr EndInvoke(out UIntPtr keyLength, IAsyncResult result) { }

			public override IntPtr Invoke(IntPtr metadataArray, UIntPtr index, out UIntPtr keyLength) { }

		}

		internal sealed class grpcsharp_metadata_array_get_value_delegate : MulticastDelegate
		{

			public grpcsharp_metadata_array_get_value_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(IntPtr metadataArray, UIntPtr index, out UIntPtr valueLength, AsyncCallback callback, object object) { }

			public override IntPtr EndInvoke(out UIntPtr valueLength, IAsyncResult result) { }

			public override IntPtr Invoke(IntPtr metadataArray, UIntPtr index, out UIntPtr valueLength) { }

		}

		internal sealed class grpcsharp_metadata_credentials_create_from_plugin_delegate : MulticastDelegate
		{

			public grpcsharp_metadata_credentials_create_from_plugin_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(IntPtr nativeCallbackTag, AsyncCallback callback, object object) { }

			public override CallCredentialsSafeHandle EndInvoke(IAsyncResult result) { }

			public override CallCredentialsSafeHandle Invoke(IntPtr nativeCallbackTag) { }

		}

		internal sealed class grpcsharp_metadata_credentials_notify_from_plugin_delegate : MulticastDelegate
		{

			public grpcsharp_metadata_credentials_notify_from_plugin_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(IntPtr callbackPtr, IntPtr userData, MetadataArraySafeHandle metadataArray, StatusCode statusCode, string errorDetails, AsyncCallback callback, object object) { }

			public override void EndInvoke(IAsyncResult result) { }

			public override void Invoke(IntPtr callbackPtr, IntPtr userData, MetadataArraySafeHandle metadataArray, StatusCode statusCode, string errorDetails) { }

		}

		internal sealed class grpcsharp_native_callback_dispatcher_init_delegate : MulticastDelegate
		{

			public grpcsharp_native_callback_dispatcher_init_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(NativeCallbackDispatcherCallback dispatcher, AsyncCallback callback, object object) { }

			public override void EndInvoke(IAsyncResult result) { }

			public override void Invoke(NativeCallbackDispatcherCallback dispatcher) { }

		}

		internal sealed class grpcsharp_override_default_ssl_roots_delegate : MulticastDelegate
		{

			public grpcsharp_override_default_ssl_roots_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(string pemRootCerts, AsyncCallback callback, object object) { }

			public override void EndInvoke(IAsyncResult result) { }

			public override void Invoke(string pemRootCerts) { }

		}

		internal sealed class grpcsharp_redirect_log_delegate : MulticastDelegate
		{

			public grpcsharp_redirect_log_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(GprLogDelegate callback, AsyncCallback __callback, object object) { }

			public override void EndInvoke(IAsyncResult result) { }

			public override void Invoke(GprLogDelegate callback) { }

		}

		internal sealed class grpcsharp_request_call_context_call_delegate : MulticastDelegate
		{

			public grpcsharp_request_call_context_call_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(RequestCallContextSafeHandle ctx, AsyncCallback callback, object object) { }

			public override CallSafeHandle EndInvoke(IAsyncResult result) { }

			public override CallSafeHandle Invoke(RequestCallContextSafeHandle ctx) { }

		}

		internal sealed class grpcsharp_request_call_context_create_delegate : MulticastDelegate
		{

			public grpcsharp_request_call_context_create_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(AsyncCallback callback, object object) { }

			public override RequestCallContextSafeHandle EndInvoke(IAsyncResult result) { }

			public override RequestCallContextSafeHandle Invoke() { }

		}

		internal sealed class grpcsharp_request_call_context_deadline_delegate : MulticastDelegate
		{

			public grpcsharp_request_call_context_deadline_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(RequestCallContextSafeHandle ctx, AsyncCallback callback, object object) { }

			public override Timespec EndInvoke(IAsyncResult result) { }

			public override Timespec Invoke(RequestCallContextSafeHandle ctx) { }

		}

		internal sealed class grpcsharp_request_call_context_destroy_delegate : MulticastDelegate
		{

			public grpcsharp_request_call_context_destroy_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(IntPtr ctx, AsyncCallback callback, object object) { }

			public override void EndInvoke(IAsyncResult result) { }

			public override void Invoke(IntPtr ctx) { }

		}

		internal sealed class grpcsharp_request_call_context_host_delegate : MulticastDelegate
		{

			public grpcsharp_request_call_context_host_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(RequestCallContextSafeHandle ctx, out UIntPtr hostLength, AsyncCallback callback, object object) { }

			public override IntPtr EndInvoke(out UIntPtr hostLength, IAsyncResult result) { }

			public override IntPtr Invoke(RequestCallContextSafeHandle ctx, out UIntPtr hostLength) { }

		}

		internal sealed class grpcsharp_request_call_context_method_delegate : MulticastDelegate
		{

			public grpcsharp_request_call_context_method_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(RequestCallContextSafeHandle ctx, out UIntPtr methodLength, AsyncCallback callback, object object) { }

			public override IntPtr EndInvoke(out UIntPtr methodLength, IAsyncResult result) { }

			public override IntPtr Invoke(RequestCallContextSafeHandle ctx, out UIntPtr methodLength) { }

		}

		internal sealed class grpcsharp_request_call_context_request_metadata_delegate : MulticastDelegate
		{

			public grpcsharp_request_call_context_request_metadata_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(RequestCallContextSafeHandle ctx, AsyncCallback callback, object object) { }

			public override IntPtr EndInvoke(IAsyncResult result) { }

			public override IntPtr Invoke(RequestCallContextSafeHandle ctx) { }

		}

		internal sealed class grpcsharp_request_call_context_reset_delegate : MulticastDelegate
		{

			public grpcsharp_request_call_context_reset_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(RequestCallContextSafeHandle ctx, AsyncCallback callback, object object) { }

			public override void EndInvoke(IAsyncResult result) { }

			public override void Invoke(RequestCallContextSafeHandle ctx) { }

		}

		internal sealed class grpcsharp_secure_channel_create_delegate : MulticastDelegate
		{

			public grpcsharp_secure_channel_create_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(ChannelCredentialsSafeHandle credentials, string target, ChannelArgsSafeHandle channelArgs, AsyncCallback callback, object object) { }

			public override ChannelSafeHandle EndInvoke(IAsyncResult result) { }

			public override ChannelSafeHandle Invoke(ChannelCredentialsSafeHandle credentials, string target, ChannelArgsSafeHandle channelArgs) { }

		}

		internal sealed class grpcsharp_server_add_insecure_http2_port_delegate : MulticastDelegate
		{

			public grpcsharp_server_add_insecure_http2_port_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(ServerSafeHandle server, string addr, AsyncCallback callback, object object) { }

			public override int EndInvoke(IAsyncResult result) { }

			public override int Invoke(ServerSafeHandle server, string addr) { }

		}

		internal sealed class grpcsharp_server_add_secure_http2_port_delegate : MulticastDelegate
		{

			public grpcsharp_server_add_secure_http2_port_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(ServerSafeHandle server, string addr, ServerCredentialsSafeHandle creds, AsyncCallback callback, object object) { }

			public override int EndInvoke(IAsyncResult result) { }

			public override int Invoke(ServerSafeHandle server, string addr, ServerCredentialsSafeHandle creds) { }

		}

		internal sealed class grpcsharp_server_cancel_all_calls_delegate : MulticastDelegate
		{

			public grpcsharp_server_cancel_all_calls_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(ServerSafeHandle server, AsyncCallback callback, object object) { }

			public override void EndInvoke(IAsyncResult result) { }

			public override void Invoke(ServerSafeHandle server) { }

		}

		internal sealed class grpcsharp_server_create_delegate : MulticastDelegate
		{

			public grpcsharp_server_create_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(ChannelArgsSafeHandle args, AsyncCallback callback, object object) { }

			public override ServerSafeHandle EndInvoke(IAsyncResult result) { }

			public override ServerSafeHandle Invoke(ChannelArgsSafeHandle args) { }

		}

		internal sealed class grpcsharp_server_credentials_release_delegate : MulticastDelegate
		{

			public grpcsharp_server_credentials_release_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(IntPtr credentials, AsyncCallback callback, object object) { }

			public override void EndInvoke(IAsyncResult result) { }

			public override void Invoke(IntPtr credentials) { }

		}

		internal sealed class grpcsharp_server_destroy_delegate : MulticastDelegate
		{

			public grpcsharp_server_destroy_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(IntPtr server, AsyncCallback callback, object object) { }

			public override void EndInvoke(IAsyncResult result) { }

			public override void Invoke(IntPtr server) { }

		}

		internal sealed class grpcsharp_server_register_completion_queue_delegate : MulticastDelegate
		{

			public grpcsharp_server_register_completion_queue_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(ServerSafeHandle server, CompletionQueueSafeHandle cq, AsyncCallback callback, object object) { }

			public override void EndInvoke(IAsyncResult result) { }

			public override void Invoke(ServerSafeHandle server, CompletionQueueSafeHandle cq) { }

		}

		internal sealed class grpcsharp_server_request_call_delegate : MulticastDelegate
		{

			public grpcsharp_server_request_call_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(ServerSafeHandle server, CompletionQueueSafeHandle cq, RequestCallContextSafeHandle ctx, AsyncCallback callback, object object) { }

			public override CallError EndInvoke(IAsyncResult result) { }

			public override CallError Invoke(ServerSafeHandle server, CompletionQueueSafeHandle cq, RequestCallContextSafeHandle ctx) { }

		}

		internal sealed class grpcsharp_server_shutdown_and_notify_callback_delegate : MulticastDelegate
		{

			public grpcsharp_server_shutdown_and_notify_callback_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(ServerSafeHandle server, CompletionQueueSafeHandle cq, BatchContextSafeHandle ctx, AsyncCallback callback, object object) { }

			public override void EndInvoke(IAsyncResult result) { }

			public override void Invoke(ServerSafeHandle server, CompletionQueueSafeHandle cq, BatchContextSafeHandle ctx) { }

		}

		internal sealed class grpcsharp_server_start_delegate : MulticastDelegate
		{

			public grpcsharp_server_start_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(ServerSafeHandle server, AsyncCallback callback, object object) { }

			public override void EndInvoke(IAsyncResult result) { }

			public override void Invoke(ServerSafeHandle server) { }

		}

		internal sealed class grpcsharp_shutdown_delegate : MulticastDelegate
		{

			public grpcsharp_shutdown_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(AsyncCallback callback, object object) { }

			public override void EndInvoke(IAsyncResult result) { }

			public override void Invoke() { }

		}

		internal sealed class grpcsharp_sizeof_grpc_event_delegate : MulticastDelegate
		{

			public grpcsharp_sizeof_grpc_event_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(AsyncCallback callback, object object) { }

			public override int EndInvoke(IAsyncResult result) { }

			public override int Invoke() { }

		}

		internal sealed class grpcsharp_slice_buffer_adjust_tail_space_delegate : MulticastDelegate
		{

			public grpcsharp_slice_buffer_adjust_tail_space_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(SliceBufferSafeHandle sliceBuffer, UIntPtr availableTailSpace, UIntPtr requestedTailSpace, AsyncCallback callback, object object) { }

			public override IntPtr EndInvoke(IAsyncResult result) { }

			public override IntPtr Invoke(SliceBufferSafeHandle sliceBuffer, UIntPtr availableTailSpace, UIntPtr requestedTailSpace) { }

		}

		internal sealed class grpcsharp_slice_buffer_create_delegate : MulticastDelegate
		{

			public grpcsharp_slice_buffer_create_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(AsyncCallback callback, object object) { }

			public override SliceBufferSafeHandle EndInvoke(IAsyncResult result) { }

			public override SliceBufferSafeHandle Invoke() { }

		}

		internal sealed class grpcsharp_slice_buffer_destroy_delegate : MulticastDelegate
		{

			public grpcsharp_slice_buffer_destroy_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(IntPtr sliceBuffer, AsyncCallback callback, object object) { }

			public override void EndInvoke(IAsyncResult result) { }

			public override void Invoke(IntPtr sliceBuffer) { }

		}

		internal sealed class grpcsharp_slice_buffer_reset_and_unref_delegate : MulticastDelegate
		{

			public grpcsharp_slice_buffer_reset_and_unref_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(SliceBufferSafeHandle sliceBuffer, AsyncCallback callback, object object) { }

			public override void EndInvoke(IAsyncResult result) { }

			public override void Invoke(SliceBufferSafeHandle sliceBuffer) { }

		}

		internal sealed class grpcsharp_slice_buffer_slice_count_delegate : MulticastDelegate
		{

			public grpcsharp_slice_buffer_slice_count_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(SliceBufferSafeHandle sliceBuffer, AsyncCallback callback, object object) { }

			public override UIntPtr EndInvoke(IAsyncResult result) { }

			public override UIntPtr Invoke(SliceBufferSafeHandle sliceBuffer) { }

		}

		internal sealed class grpcsharp_slice_buffer_slice_peek_delegate : MulticastDelegate
		{

			public grpcsharp_slice_buffer_slice_peek_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(SliceBufferSafeHandle sliceBuffer, UIntPtr index, out UIntPtr sliceLen, out IntPtr sliceDataPtr, AsyncCallback callback, object object) { }

			public override void EndInvoke(out UIntPtr sliceLen, out IntPtr sliceDataPtr, IAsyncResult result) { }

			public override void Invoke(SliceBufferSafeHandle sliceBuffer, UIntPtr index, out UIntPtr sliceLen, out IntPtr sliceDataPtr) { }

		}

		internal sealed class grpcsharp_ssl_credentials_create_delegate : MulticastDelegate
		{

			public grpcsharp_ssl_credentials_create_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(string pemRootCerts, string keyCertPairCertChain, string keyCertPairPrivateKey, IntPtr verifyPeerCallbackTag, AsyncCallback callback, object object) { }

			public override ChannelCredentialsSafeHandle EndInvoke(IAsyncResult result) { }

			public override ChannelCredentialsSafeHandle Invoke(string pemRootCerts, string keyCertPairCertChain, string keyCertPairPrivateKey, IntPtr verifyPeerCallbackTag) { }

		}

		internal sealed class grpcsharp_ssl_server_credentials_create_delegate : MulticastDelegate
		{

			public grpcsharp_ssl_server_credentials_create_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(string pemRootCerts, String[] keyCertPairCertChainArray, String[] keyCertPairPrivateKeyArray, UIntPtr numKeyCertPairs, SslClientCertificateRequestType clientCertificateRequest, AsyncCallback callback, object object) { }

			public override ServerCredentialsSafeHandle EndInvoke(IAsyncResult result) { }

			public override ServerCredentialsSafeHandle Invoke(string pemRootCerts, String[] keyCertPairCertChainArray, String[] keyCertPairPrivateKeyArray, UIntPtr numKeyCertPairs, SslClientCertificateRequestType clientCertificateRequest) { }

		}

		internal sealed class grpcsharp_test_call_start_unary_echo_delegate : MulticastDelegate
		{

			public grpcsharp_test_call_start_unary_echo_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(CallSafeHandle call, BatchContextSafeHandle ctx, SliceBufferSafeHandle sendBuffer, WriteFlags writeFlags, MetadataArraySafeHandle metadataArray, CallFlags metadataFlags, AsyncCallback callback, object object) { }

			public override CallError EndInvoke(IAsyncResult result) { }

			public override CallError Invoke(CallSafeHandle call, BatchContextSafeHandle ctx, SliceBufferSafeHandle sendBuffer, WriteFlags writeFlags, MetadataArraySafeHandle metadataArray, CallFlags metadataFlags) { }

		}

		internal sealed class grpcsharp_test_callback_delegate : MulticastDelegate
		{

			public grpcsharp_test_callback_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(NativeCallbackTestDelegate callback, AsyncCallback __callback, object object) { }

			public override CallError EndInvoke(IAsyncResult result) { }

			public override CallError Invoke(NativeCallbackTestDelegate callback) { }

		}

		internal sealed class grpcsharp_test_nop_delegate : MulticastDelegate
		{

			public grpcsharp_test_nop_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(IntPtr ptr, AsyncCallback callback, object object) { }

			public override IntPtr EndInvoke(IAsyncResult result) { }

			public override IntPtr Invoke(IntPtr ptr) { }

		}

		internal sealed class grpcsharp_test_override_method_delegate : MulticastDelegate
		{

			public grpcsharp_test_override_method_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(string methodName, string variant, AsyncCallback callback, object object) { }

			public override void EndInvoke(IAsyncResult result) { }

			public override void Invoke(string methodName, string variant) { }

		}

		internal sealed class grpcsharp_version_string_delegate : MulticastDelegate
		{

			public grpcsharp_version_string_delegate(object object, IntPtr method) { }

			public override IAsyncResult BeginInvoke(AsyncCallback callback, object object) { }

			public override IntPtr EndInvoke(IAsyncResult result) { }

			public override IntPtr Invoke() { }

		}


		public Delegates() { }

	}

	public class DllImportsFromSharedLib
	{
		private const string ImportName = "grpc_csharp_ext"; //Field offset: 0x0

		public DllImportsFromSharedLib() { }

		public static Timespec gprsharp_convert_clock_type(Timespec t, ClockType targetClock) { }

		public static void gprsharp_free(IntPtr ptr) { }

		public static Timespec gprsharp_inf_future(ClockType clockType) { }

		public static Timespec gprsharp_inf_past(ClockType clockType) { }

		public static Timespec gprsharp_now(ClockType clockType) { }

		public static int gprsharp_sizeof_timespec() { }

		public static IntPtr grpcsharp_auth_context_peer_identity_property_name(AuthContextSafeHandle authContext) { }

		public static NativeAuthPropertyIterator grpcsharp_auth_context_property_iterator(AuthContextSafeHandle authContext) { }

		public static void grpcsharp_auth_context_release(IntPtr authContext) { }

		public static IntPtr grpcsharp_auth_property_iterator_next(ref NativeAuthPropertyIterator iterator) { }

		public static BatchContextSafeHandle grpcsharp_batch_context_create() { }

		public static void grpcsharp_batch_context_destroy(IntPtr ctx) { }

		public static int grpcsharp_batch_context_recv_close_on_server_cancelled(BatchContextSafeHandle ctx) { }

		public static IntPtr grpcsharp_batch_context_recv_initial_metadata(BatchContextSafeHandle ctx) { }

		public static IntPtr grpcsharp_batch_context_recv_message_length(BatchContextSafeHandle ctx) { }

		public static int grpcsharp_batch_context_recv_message_next_slice_peek(BatchContextSafeHandle ctx, out UIntPtr sliceLen, out IntPtr sliceDataPtr) { }

		public static IntPtr grpcsharp_batch_context_recv_status_on_client_details(BatchContextSafeHandle ctx, out UIntPtr detailsLength) { }

		public static IntPtr grpcsharp_batch_context_recv_status_on_client_error_string(BatchContextSafeHandle ctx) { }

		public static StatusCode grpcsharp_batch_context_recv_status_on_client_status(BatchContextSafeHandle ctx) { }

		public static IntPtr grpcsharp_batch_context_recv_status_on_client_trailing_metadata(BatchContextSafeHandle ctx) { }

		public static void grpcsharp_batch_context_reset(BatchContextSafeHandle ctx) { }

		public static AuthContextSafeHandle grpcsharp_call_auth_context(CallSafeHandle call) { }

		public static CallError grpcsharp_call_cancel(CallSafeHandle call) { }

		public static CallError grpcsharp_call_cancel_with_status(CallSafeHandle call, StatusCode status, string description) { }

		public static void grpcsharp_call_credentials_release(IntPtr credentials) { }

		public static void grpcsharp_call_destroy(IntPtr call) { }

		public static CStringSafeHandle grpcsharp_call_get_peer(CallSafeHandle call) { }

		public static CallError grpcsharp_call_recv_initial_metadata(CallSafeHandle call, BatchContextSafeHandle ctx) { }

		public static CallError grpcsharp_call_recv_message(CallSafeHandle call, BatchContextSafeHandle ctx) { }

		public static CallError grpcsharp_call_send_close_from_client(CallSafeHandle call, BatchContextSafeHandle ctx) { }

		public static CallError grpcsharp_call_send_initial_metadata(CallSafeHandle call, BatchContextSafeHandle ctx, MetadataArraySafeHandle metadataArray) { }

		public static CallError grpcsharp_call_send_message(CallSafeHandle call, BatchContextSafeHandle ctx, SliceBufferSafeHandle sendBuffer, WriteFlags writeFlags, int sendEmptyInitialMetadata) { }

		public static CallError grpcsharp_call_send_status_from_server(CallSafeHandle call, BatchContextSafeHandle ctx, StatusCode statusCode, IntPtr statusMessage, UIntPtr statusMessageLen, MetadataArraySafeHandle metadataArray, int sendEmptyInitialMetadata, SliceBufferSafeHandle optionalSendBuffer, WriteFlags writeFlags) { }

		public static CallError grpcsharp_call_set_credentials(CallSafeHandle call, CallCredentialsSafeHandle credentials) { }

		public static CallError grpcsharp_call_start_client_streaming(CallSafeHandle call, BatchContextSafeHandle ctx, MetadataArraySafeHandle metadataArray, CallFlags metadataFlags) { }

		public static CallError grpcsharp_call_start_duplex_streaming(CallSafeHandle call, BatchContextSafeHandle ctx, MetadataArraySafeHandle metadataArray, CallFlags metadataFlags) { }

		public static CallError grpcsharp_call_start_server_streaming(CallSafeHandle call, BatchContextSafeHandle ctx, SliceBufferSafeHandle sendBuffer, WriteFlags writeFlags, MetadataArraySafeHandle metadataArray, CallFlags metadataFlags) { }

		public static CallError grpcsharp_call_start_serverside(CallSafeHandle call, BatchContextSafeHandle ctx) { }

		public static CallError grpcsharp_call_start_unary(CallSafeHandle call, BatchContextSafeHandle ctx, SliceBufferSafeHandle sendBuffer, WriteFlags writeFlags, MetadataArraySafeHandle metadataArray, CallFlags metadataFlags) { }

		public static ChannelArgsSafeHandle grpcsharp_channel_args_create(UIntPtr numArgs) { }

		public static void grpcsharp_channel_args_destroy(IntPtr args) { }

		public static void grpcsharp_channel_args_set_integer(ChannelArgsSafeHandle args, UIntPtr index, string key, int value) { }

		public static void grpcsharp_channel_args_set_string(ChannelArgsSafeHandle args, UIntPtr index, string key, string value) { }

		public static ChannelState grpcsharp_channel_check_connectivity_state(ChannelSafeHandle channel, int tryToConnect) { }

		public static CallSafeHandle grpcsharp_channel_create_call(ChannelSafeHandle channel, CallSafeHandle parentCall, ContextPropagationFlags propagationMask, CompletionQueueSafeHandle cq, string method, string host, Timespec deadline) { }

		public static void grpcsharp_channel_credentials_release(IntPtr credentials) { }

		public static void grpcsharp_channel_destroy(IntPtr channel) { }

		public static CStringSafeHandle grpcsharp_channel_get_target(ChannelSafeHandle call) { }

		public static void grpcsharp_channel_watch_connectivity_state(ChannelSafeHandle channel, ChannelState lastObservedState, Timespec deadline, CompletionQueueSafeHandle cq, BatchContextSafeHandle ctx) { }

		public static CompletionQueueSafeHandle grpcsharp_completion_queue_create_async() { }

		public static CompletionQueueSafeHandle grpcsharp_completion_queue_create_sync() { }

		public static void grpcsharp_completion_queue_destroy(IntPtr cq) { }

		public static CompletionQueueEvent grpcsharp_completion_queue_next(CompletionQueueSafeHandle cq) { }

		public static CompletionQueueEvent grpcsharp_completion_queue_pluck(CompletionQueueSafeHandle cq, IntPtr tag) { }

		public static void grpcsharp_completion_queue_shutdown(CompletionQueueSafeHandle cq) { }

		public static CallCredentialsSafeHandle grpcsharp_composite_call_credentials_create(CallCredentialsSafeHandle creds1, CallCredentialsSafeHandle creds2) { }

		public static ChannelCredentialsSafeHandle grpcsharp_composite_channel_credentials_create(ChannelCredentialsSafeHandle channelCreds, CallCredentialsSafeHandle callCreds) { }

		public static void grpcsharp_init() { }

		public static ChannelSafeHandle grpcsharp_insecure_channel_create(string target, ChannelArgsSafeHandle channelArgs) { }

		public static void grpcsharp_metadata_array_add(MetadataArraySafeHandle array, string key, Byte[] value, UIntPtr valueLength) { }

		public static UIntPtr grpcsharp_metadata_array_count(IntPtr metadataArray) { }

		public static MetadataArraySafeHandle grpcsharp_metadata_array_create(UIntPtr capacity) { }

		public static void grpcsharp_metadata_array_destroy_full(IntPtr array) { }

		public static IntPtr grpcsharp_metadata_array_get_key(IntPtr metadataArray, UIntPtr index, out UIntPtr keyLength) { }

		public static IntPtr grpcsharp_metadata_array_get_value(IntPtr metadataArray, UIntPtr index, out UIntPtr valueLength) { }

		public static CallCredentialsSafeHandle grpcsharp_metadata_credentials_create_from_plugin(IntPtr nativeCallbackTag) { }

		public static void grpcsharp_metadata_credentials_notify_from_plugin(IntPtr callbackPtr, IntPtr userData, MetadataArraySafeHandle metadataArray, StatusCode statusCode, string errorDetails) { }

		public static void grpcsharp_native_callback_dispatcher_init(NativeCallbackDispatcherCallback dispatcher) { }

		public static void grpcsharp_override_default_ssl_roots(string pemRootCerts) { }

		public static void grpcsharp_redirect_log(GprLogDelegate callback) { }

		public static CallSafeHandle grpcsharp_request_call_context_call(RequestCallContextSafeHandle ctx) { }

		public static RequestCallContextSafeHandle grpcsharp_request_call_context_create() { }

		public static Timespec grpcsharp_request_call_context_deadline(RequestCallContextSafeHandle ctx) { }

		public static void grpcsharp_request_call_context_destroy(IntPtr ctx) { }

		public static IntPtr grpcsharp_request_call_context_host(RequestCallContextSafeHandle ctx, out UIntPtr hostLength) { }

		public static IntPtr grpcsharp_request_call_context_method(RequestCallContextSafeHandle ctx, out UIntPtr methodLength) { }

		public static IntPtr grpcsharp_request_call_context_request_metadata(RequestCallContextSafeHandle ctx) { }

		public static void grpcsharp_request_call_context_reset(RequestCallContextSafeHandle ctx) { }

		public static ChannelSafeHandle grpcsharp_secure_channel_create(ChannelCredentialsSafeHandle credentials, string target, ChannelArgsSafeHandle channelArgs) { }

		public static int grpcsharp_server_add_insecure_http2_port(ServerSafeHandle server, string addr) { }

		public static int grpcsharp_server_add_secure_http2_port(ServerSafeHandle server, string addr, ServerCredentialsSafeHandle creds) { }

		public static void grpcsharp_server_cancel_all_calls(ServerSafeHandle server) { }

		public static ServerSafeHandle grpcsharp_server_create(ChannelArgsSafeHandle args) { }

		public static void grpcsharp_server_credentials_release(IntPtr credentials) { }

		public static void grpcsharp_server_destroy(IntPtr server) { }

		public static void grpcsharp_server_register_completion_queue(ServerSafeHandle server, CompletionQueueSafeHandle cq) { }

		public static CallError grpcsharp_server_request_call(ServerSafeHandle server, CompletionQueueSafeHandle cq, RequestCallContextSafeHandle ctx) { }

		public static void grpcsharp_server_shutdown_and_notify_callback(ServerSafeHandle server, CompletionQueueSafeHandle cq, BatchContextSafeHandle ctx) { }

		public static void grpcsharp_server_start(ServerSafeHandle server) { }

		public static void grpcsharp_shutdown() { }

		public static int grpcsharp_sizeof_grpc_event() { }

		public static IntPtr grpcsharp_slice_buffer_adjust_tail_space(SliceBufferSafeHandle sliceBuffer, UIntPtr availableTailSpace, UIntPtr requestedTailSpace) { }

		public static SliceBufferSafeHandle grpcsharp_slice_buffer_create() { }

		public static void grpcsharp_slice_buffer_destroy(IntPtr sliceBuffer) { }

		public static void grpcsharp_slice_buffer_reset_and_unref(SliceBufferSafeHandle sliceBuffer) { }

		public static UIntPtr grpcsharp_slice_buffer_slice_count(SliceBufferSafeHandle sliceBuffer) { }

		public static void grpcsharp_slice_buffer_slice_peek(SliceBufferSafeHandle sliceBuffer, UIntPtr index, out UIntPtr sliceLen, out IntPtr sliceDataPtr) { }

		public static ChannelCredentialsSafeHandle grpcsharp_ssl_credentials_create(string pemRootCerts, string keyCertPairCertChain, string keyCertPairPrivateKey, IntPtr verifyPeerCallbackTag) { }

		public static ServerCredentialsSafeHandle grpcsharp_ssl_server_credentials_create(string pemRootCerts, String[] keyCertPairCertChainArray, String[] keyCertPairPrivateKeyArray, UIntPtr numKeyCertPairs, SslClientCertificateRequestType clientCertificateRequest) { }

		public static CallError grpcsharp_test_call_start_unary_echo(CallSafeHandle call, BatchContextSafeHandle ctx, SliceBufferSafeHandle sendBuffer, WriteFlags writeFlags, MetadataArraySafeHandle metadataArray, CallFlags metadataFlags) { }

		public static CallError grpcsharp_test_callback(NativeCallbackTestDelegate callback) { }

		public static IntPtr grpcsharp_test_nop(IntPtr ptr) { }

		public static void grpcsharp_test_override_method(string methodName, string variant) { }

		public static IntPtr grpcsharp_version_string() { }

	}

	public class DllImportsFromSharedLib_arm64
	{
		private const string ImportName = "grpc_csharp_ext.arm64"; //Field offset: 0x0

		public DllImportsFromSharedLib_arm64() { }

		public static Timespec gprsharp_convert_clock_type(Timespec t, ClockType targetClock) { }

		public static void gprsharp_free(IntPtr ptr) { }

		public static Timespec gprsharp_inf_future(ClockType clockType) { }

		public static Timespec gprsharp_inf_past(ClockType clockType) { }

		public static Timespec gprsharp_now(ClockType clockType) { }

		public static int gprsharp_sizeof_timespec() { }

		public static IntPtr grpcsharp_auth_context_peer_identity_property_name(AuthContextSafeHandle authContext) { }

		public static NativeAuthPropertyIterator grpcsharp_auth_context_property_iterator(AuthContextSafeHandle authContext) { }

		public static void grpcsharp_auth_context_release(IntPtr authContext) { }

		public static IntPtr grpcsharp_auth_property_iterator_next(ref NativeAuthPropertyIterator iterator) { }

		public static BatchContextSafeHandle grpcsharp_batch_context_create() { }

		public static void grpcsharp_batch_context_destroy(IntPtr ctx) { }

		public static int grpcsharp_batch_context_recv_close_on_server_cancelled(BatchContextSafeHandle ctx) { }

		public static IntPtr grpcsharp_batch_context_recv_initial_metadata(BatchContextSafeHandle ctx) { }

		public static IntPtr grpcsharp_batch_context_recv_message_length(BatchContextSafeHandle ctx) { }

		public static int grpcsharp_batch_context_recv_message_next_slice_peek(BatchContextSafeHandle ctx, out UIntPtr sliceLen, out IntPtr sliceDataPtr) { }

		public static IntPtr grpcsharp_batch_context_recv_status_on_client_details(BatchContextSafeHandle ctx, out UIntPtr detailsLength) { }

		public static IntPtr grpcsharp_batch_context_recv_status_on_client_error_string(BatchContextSafeHandle ctx) { }

		public static StatusCode grpcsharp_batch_context_recv_status_on_client_status(BatchContextSafeHandle ctx) { }

		public static IntPtr grpcsharp_batch_context_recv_status_on_client_trailing_metadata(BatchContextSafeHandle ctx) { }

		public static void grpcsharp_batch_context_reset(BatchContextSafeHandle ctx) { }

		public static AuthContextSafeHandle grpcsharp_call_auth_context(CallSafeHandle call) { }

		public static CallError grpcsharp_call_cancel(CallSafeHandle call) { }

		public static CallError grpcsharp_call_cancel_with_status(CallSafeHandle call, StatusCode status, string description) { }

		public static void grpcsharp_call_credentials_release(IntPtr credentials) { }

		public static void grpcsharp_call_destroy(IntPtr call) { }

		public static CStringSafeHandle grpcsharp_call_get_peer(CallSafeHandle call) { }

		public static CallError grpcsharp_call_recv_initial_metadata(CallSafeHandle call, BatchContextSafeHandle ctx) { }

		public static CallError grpcsharp_call_recv_message(CallSafeHandle call, BatchContextSafeHandle ctx) { }

		public static CallError grpcsharp_call_send_close_from_client(CallSafeHandle call, BatchContextSafeHandle ctx) { }

		public static CallError grpcsharp_call_send_initial_metadata(CallSafeHandle call, BatchContextSafeHandle ctx, MetadataArraySafeHandle metadataArray) { }

		public static CallError grpcsharp_call_send_message(CallSafeHandle call, BatchContextSafeHandle ctx, SliceBufferSafeHandle sendBuffer, WriteFlags writeFlags, int sendEmptyInitialMetadata) { }

		public static CallError grpcsharp_call_send_status_from_server(CallSafeHandle call, BatchContextSafeHandle ctx, StatusCode statusCode, IntPtr statusMessage, UIntPtr statusMessageLen, MetadataArraySafeHandle metadataArray, int sendEmptyInitialMetadata, SliceBufferSafeHandle optionalSendBuffer, WriteFlags writeFlags) { }

		public static CallError grpcsharp_call_set_credentials(CallSafeHandle call, CallCredentialsSafeHandle credentials) { }

		public static CallError grpcsharp_call_start_client_streaming(CallSafeHandle call, BatchContextSafeHandle ctx, MetadataArraySafeHandle metadataArray, CallFlags metadataFlags) { }

		public static CallError grpcsharp_call_start_duplex_streaming(CallSafeHandle call, BatchContextSafeHandle ctx, MetadataArraySafeHandle metadataArray, CallFlags metadataFlags) { }

		public static CallError grpcsharp_call_start_server_streaming(CallSafeHandle call, BatchContextSafeHandle ctx, SliceBufferSafeHandle sendBuffer, WriteFlags writeFlags, MetadataArraySafeHandle metadataArray, CallFlags metadataFlags) { }

		public static CallError grpcsharp_call_start_serverside(CallSafeHandle call, BatchContextSafeHandle ctx) { }

		public static CallError grpcsharp_call_start_unary(CallSafeHandle call, BatchContextSafeHandle ctx, SliceBufferSafeHandle sendBuffer, WriteFlags writeFlags, MetadataArraySafeHandle metadataArray, CallFlags metadataFlags) { }

		public static ChannelArgsSafeHandle grpcsharp_channel_args_create(UIntPtr numArgs) { }

		public static void grpcsharp_channel_args_destroy(IntPtr args) { }

		public static void grpcsharp_channel_args_set_integer(ChannelArgsSafeHandle args, UIntPtr index, string key, int value) { }

		public static void grpcsharp_channel_args_set_string(ChannelArgsSafeHandle args, UIntPtr index, string key, string value) { }

		public static ChannelState grpcsharp_channel_check_connectivity_state(ChannelSafeHandle channel, int tryToConnect) { }

		public static CallSafeHandle grpcsharp_channel_create_call(ChannelSafeHandle channel, CallSafeHandle parentCall, ContextPropagationFlags propagationMask, CompletionQueueSafeHandle cq, string method, string host, Timespec deadline) { }

		public static void grpcsharp_channel_credentials_release(IntPtr credentials) { }

		public static void grpcsharp_channel_destroy(IntPtr channel) { }

		public static CStringSafeHandle grpcsharp_channel_get_target(ChannelSafeHandle call) { }

		public static void grpcsharp_channel_watch_connectivity_state(ChannelSafeHandle channel, ChannelState lastObservedState, Timespec deadline, CompletionQueueSafeHandle cq, BatchContextSafeHandle ctx) { }

		public static CompletionQueueSafeHandle grpcsharp_completion_queue_create_async() { }

		public static CompletionQueueSafeHandle grpcsharp_completion_queue_create_sync() { }

		public static void grpcsharp_completion_queue_destroy(IntPtr cq) { }

		public static CompletionQueueEvent grpcsharp_completion_queue_next(CompletionQueueSafeHandle cq) { }

		public static CompletionQueueEvent grpcsharp_completion_queue_pluck(CompletionQueueSafeHandle cq, IntPtr tag) { }

		public static void grpcsharp_completion_queue_shutdown(CompletionQueueSafeHandle cq) { }

		public static CallCredentialsSafeHandle grpcsharp_composite_call_credentials_create(CallCredentialsSafeHandle creds1, CallCredentialsSafeHandle creds2) { }

		public static ChannelCredentialsSafeHandle grpcsharp_composite_channel_credentials_create(ChannelCredentialsSafeHandle channelCreds, CallCredentialsSafeHandle callCreds) { }

		public static void grpcsharp_init() { }

		public static ChannelSafeHandle grpcsharp_insecure_channel_create(string target, ChannelArgsSafeHandle channelArgs) { }

		public static void grpcsharp_metadata_array_add(MetadataArraySafeHandle array, string key, Byte[] value, UIntPtr valueLength) { }

		public static UIntPtr grpcsharp_metadata_array_count(IntPtr metadataArray) { }

		public static MetadataArraySafeHandle grpcsharp_metadata_array_create(UIntPtr capacity) { }

		public static void grpcsharp_metadata_array_destroy_full(IntPtr array) { }

		public static IntPtr grpcsharp_metadata_array_get_key(IntPtr metadataArray, UIntPtr index, out UIntPtr keyLength) { }

		public static IntPtr grpcsharp_metadata_array_get_value(IntPtr metadataArray, UIntPtr index, out UIntPtr valueLength) { }

		public static CallCredentialsSafeHandle grpcsharp_metadata_credentials_create_from_plugin(IntPtr nativeCallbackTag) { }

		public static void grpcsharp_metadata_credentials_notify_from_plugin(IntPtr callbackPtr, IntPtr userData, MetadataArraySafeHandle metadataArray, StatusCode statusCode, string errorDetails) { }

		public static void grpcsharp_native_callback_dispatcher_init(NativeCallbackDispatcherCallback dispatcher) { }

		public static void grpcsharp_override_default_ssl_roots(string pemRootCerts) { }

		public static void grpcsharp_redirect_log(GprLogDelegate callback) { }

		public static CallSafeHandle grpcsharp_request_call_context_call(RequestCallContextSafeHandle ctx) { }

		public static RequestCallContextSafeHandle grpcsharp_request_call_context_create() { }

		public static Timespec grpcsharp_request_call_context_deadline(RequestCallContextSafeHandle ctx) { }

		public static void grpcsharp_request_call_context_destroy(IntPtr ctx) { }

		public static IntPtr grpcsharp_request_call_context_host(RequestCallContextSafeHandle ctx, out UIntPtr hostLength) { }

		public static IntPtr grpcsharp_request_call_context_method(RequestCallContextSafeHandle ctx, out UIntPtr methodLength) { }

		public static IntPtr grpcsharp_request_call_context_request_metadata(RequestCallContextSafeHandle ctx) { }

		public static void grpcsharp_request_call_context_reset(RequestCallContextSafeHandle ctx) { }

		public static ChannelSafeHandle grpcsharp_secure_channel_create(ChannelCredentialsSafeHandle credentials, string target, ChannelArgsSafeHandle channelArgs) { }

		public static int grpcsharp_server_add_insecure_http2_port(ServerSafeHandle server, string addr) { }

		public static int grpcsharp_server_add_secure_http2_port(ServerSafeHandle server, string addr, ServerCredentialsSafeHandle creds) { }

		public static void grpcsharp_server_cancel_all_calls(ServerSafeHandle server) { }

		public static ServerSafeHandle grpcsharp_server_create(ChannelArgsSafeHandle args) { }

		public static void grpcsharp_server_credentials_release(IntPtr credentials) { }

		public static void grpcsharp_server_destroy(IntPtr server) { }

		public static void grpcsharp_server_register_completion_queue(ServerSafeHandle server, CompletionQueueSafeHandle cq) { }

		public static CallError grpcsharp_server_request_call(ServerSafeHandle server, CompletionQueueSafeHandle cq, RequestCallContextSafeHandle ctx) { }

		public static void grpcsharp_server_shutdown_and_notify_callback(ServerSafeHandle server, CompletionQueueSafeHandle cq, BatchContextSafeHandle ctx) { }

		public static void grpcsharp_server_start(ServerSafeHandle server) { }

		public static void grpcsharp_shutdown() { }

		public static int grpcsharp_sizeof_grpc_event() { }

		public static IntPtr grpcsharp_slice_buffer_adjust_tail_space(SliceBufferSafeHandle sliceBuffer, UIntPtr availableTailSpace, UIntPtr requestedTailSpace) { }

		public static SliceBufferSafeHandle grpcsharp_slice_buffer_create() { }

		public static void grpcsharp_slice_buffer_destroy(IntPtr sliceBuffer) { }

		public static void grpcsharp_slice_buffer_reset_and_unref(SliceBufferSafeHandle sliceBuffer) { }

		public static UIntPtr grpcsharp_slice_buffer_slice_count(SliceBufferSafeHandle sliceBuffer) { }

		public static void grpcsharp_slice_buffer_slice_peek(SliceBufferSafeHandle sliceBuffer, UIntPtr index, out UIntPtr sliceLen, out IntPtr sliceDataPtr) { }

		public static ChannelCredentialsSafeHandle grpcsharp_ssl_credentials_create(string pemRootCerts, string keyCertPairCertChain, string keyCertPairPrivateKey, IntPtr verifyPeerCallbackTag) { }

		public static ServerCredentialsSafeHandle grpcsharp_ssl_server_credentials_create(string pemRootCerts, String[] keyCertPairCertChainArray, String[] keyCertPairPrivateKeyArray, UIntPtr numKeyCertPairs, SslClientCertificateRequestType clientCertificateRequest) { }

		public static CallError grpcsharp_test_call_start_unary_echo(CallSafeHandle call, BatchContextSafeHandle ctx, SliceBufferSafeHandle sendBuffer, WriteFlags writeFlags, MetadataArraySafeHandle metadataArray, CallFlags metadataFlags) { }

		public static CallError grpcsharp_test_callback(NativeCallbackTestDelegate callback) { }

		public static IntPtr grpcsharp_test_nop(IntPtr ptr) { }

		public static void grpcsharp_test_override_method(string methodName, string variant) { }

		public static IntPtr grpcsharp_version_string() { }

	}

	public class DllImportsFromSharedLib_x64
	{
		private const string ImportName = "grpc_csharp_ext.x64"; //Field offset: 0x0

		public DllImportsFromSharedLib_x64() { }

		public static Timespec gprsharp_convert_clock_type(Timespec t, ClockType targetClock) { }

		public static void gprsharp_free(IntPtr ptr) { }

		public static Timespec gprsharp_inf_future(ClockType clockType) { }

		public static Timespec gprsharp_inf_past(ClockType clockType) { }

		public static Timespec gprsharp_now(ClockType clockType) { }

		public static int gprsharp_sizeof_timespec() { }

		public static IntPtr grpcsharp_auth_context_peer_identity_property_name(AuthContextSafeHandle authContext) { }

		public static NativeAuthPropertyIterator grpcsharp_auth_context_property_iterator(AuthContextSafeHandle authContext) { }

		public static void grpcsharp_auth_context_release(IntPtr authContext) { }

		public static IntPtr grpcsharp_auth_property_iterator_next(ref NativeAuthPropertyIterator iterator) { }

		public static BatchContextSafeHandle grpcsharp_batch_context_create() { }

		public static void grpcsharp_batch_context_destroy(IntPtr ctx) { }

		public static int grpcsharp_batch_context_recv_close_on_server_cancelled(BatchContextSafeHandle ctx) { }

		public static IntPtr grpcsharp_batch_context_recv_initial_metadata(BatchContextSafeHandle ctx) { }

		public static IntPtr grpcsharp_batch_context_recv_message_length(BatchContextSafeHandle ctx) { }

		public static int grpcsharp_batch_context_recv_message_next_slice_peek(BatchContextSafeHandle ctx, out UIntPtr sliceLen, out IntPtr sliceDataPtr) { }

		public static IntPtr grpcsharp_batch_context_recv_status_on_client_details(BatchContextSafeHandle ctx, out UIntPtr detailsLength) { }

		public static IntPtr grpcsharp_batch_context_recv_status_on_client_error_string(BatchContextSafeHandle ctx) { }

		public static StatusCode grpcsharp_batch_context_recv_status_on_client_status(BatchContextSafeHandle ctx) { }

		public static IntPtr grpcsharp_batch_context_recv_status_on_client_trailing_metadata(BatchContextSafeHandle ctx) { }

		public static void grpcsharp_batch_context_reset(BatchContextSafeHandle ctx) { }

		public static AuthContextSafeHandle grpcsharp_call_auth_context(CallSafeHandle call) { }

		public static CallError grpcsharp_call_cancel(CallSafeHandle call) { }

		public static CallError grpcsharp_call_cancel_with_status(CallSafeHandle call, StatusCode status, string description) { }

		public static void grpcsharp_call_credentials_release(IntPtr credentials) { }

		public static void grpcsharp_call_destroy(IntPtr call) { }

		public static CStringSafeHandle grpcsharp_call_get_peer(CallSafeHandle call) { }

		public static CallError grpcsharp_call_recv_initial_metadata(CallSafeHandle call, BatchContextSafeHandle ctx) { }

		public static CallError grpcsharp_call_recv_message(CallSafeHandle call, BatchContextSafeHandle ctx) { }

		public static CallError grpcsharp_call_send_close_from_client(CallSafeHandle call, BatchContextSafeHandle ctx) { }

		public static CallError grpcsharp_call_send_initial_metadata(CallSafeHandle call, BatchContextSafeHandle ctx, MetadataArraySafeHandle metadataArray) { }

		public static CallError grpcsharp_call_send_message(CallSafeHandle call, BatchContextSafeHandle ctx, SliceBufferSafeHandle sendBuffer, WriteFlags writeFlags, int sendEmptyInitialMetadata) { }

		public static CallError grpcsharp_call_send_status_from_server(CallSafeHandle call, BatchContextSafeHandle ctx, StatusCode statusCode, IntPtr statusMessage, UIntPtr statusMessageLen, MetadataArraySafeHandle metadataArray, int sendEmptyInitialMetadata, SliceBufferSafeHandle optionalSendBuffer, WriteFlags writeFlags) { }

		public static CallError grpcsharp_call_set_credentials(CallSafeHandle call, CallCredentialsSafeHandle credentials) { }

		public static CallError grpcsharp_call_start_client_streaming(CallSafeHandle call, BatchContextSafeHandle ctx, MetadataArraySafeHandle metadataArray, CallFlags metadataFlags) { }

		public static CallError grpcsharp_call_start_duplex_streaming(CallSafeHandle call, BatchContextSafeHandle ctx, MetadataArraySafeHandle metadataArray, CallFlags metadataFlags) { }

		public static CallError grpcsharp_call_start_server_streaming(CallSafeHandle call, BatchContextSafeHandle ctx, SliceBufferSafeHandle sendBuffer, WriteFlags writeFlags, MetadataArraySafeHandle metadataArray, CallFlags metadataFlags) { }

		public static CallError grpcsharp_call_start_serverside(CallSafeHandle call, BatchContextSafeHandle ctx) { }

		public static CallError grpcsharp_call_start_unary(CallSafeHandle call, BatchContextSafeHandle ctx, SliceBufferSafeHandle sendBuffer, WriteFlags writeFlags, MetadataArraySafeHandle metadataArray, CallFlags metadataFlags) { }

		public static ChannelArgsSafeHandle grpcsharp_channel_args_create(UIntPtr numArgs) { }

		public static void grpcsharp_channel_args_destroy(IntPtr args) { }

		public static void grpcsharp_channel_args_set_integer(ChannelArgsSafeHandle args, UIntPtr index, string key, int value) { }

		public static void grpcsharp_channel_args_set_string(ChannelArgsSafeHandle args, UIntPtr index, string key, string value) { }

		public static ChannelState grpcsharp_channel_check_connectivity_state(ChannelSafeHandle channel, int tryToConnect) { }

		public static CallSafeHandle grpcsharp_channel_create_call(ChannelSafeHandle channel, CallSafeHandle parentCall, ContextPropagationFlags propagationMask, CompletionQueueSafeHandle cq, string method, string host, Timespec deadline) { }

		public static void grpcsharp_channel_credentials_release(IntPtr credentials) { }

		public static void grpcsharp_channel_destroy(IntPtr channel) { }

		public static CStringSafeHandle grpcsharp_channel_get_target(ChannelSafeHandle call) { }

		public static void grpcsharp_channel_watch_connectivity_state(ChannelSafeHandle channel, ChannelState lastObservedState, Timespec deadline, CompletionQueueSafeHandle cq, BatchContextSafeHandle ctx) { }

		public static CompletionQueueSafeHandle grpcsharp_completion_queue_create_async() { }

		public static CompletionQueueSafeHandle grpcsharp_completion_queue_create_sync() { }

		public static void grpcsharp_completion_queue_destroy(IntPtr cq) { }

		public static CompletionQueueEvent grpcsharp_completion_queue_next(CompletionQueueSafeHandle cq) { }

		public static CompletionQueueEvent grpcsharp_completion_queue_pluck(CompletionQueueSafeHandle cq, IntPtr tag) { }

		public static void grpcsharp_completion_queue_shutdown(CompletionQueueSafeHandle cq) { }

		public static CallCredentialsSafeHandle grpcsharp_composite_call_credentials_create(CallCredentialsSafeHandle creds1, CallCredentialsSafeHandle creds2) { }

		public static ChannelCredentialsSafeHandle grpcsharp_composite_channel_credentials_create(ChannelCredentialsSafeHandle channelCreds, CallCredentialsSafeHandle callCreds) { }

		public static void grpcsharp_init() { }

		public static ChannelSafeHandle grpcsharp_insecure_channel_create(string target, ChannelArgsSafeHandle channelArgs) { }

		public static void grpcsharp_metadata_array_add(MetadataArraySafeHandle array, string key, Byte[] value, UIntPtr valueLength) { }

		public static UIntPtr grpcsharp_metadata_array_count(IntPtr metadataArray) { }

		public static MetadataArraySafeHandle grpcsharp_metadata_array_create(UIntPtr capacity) { }

		public static void grpcsharp_metadata_array_destroy_full(IntPtr array) { }

		public static IntPtr grpcsharp_metadata_array_get_key(IntPtr metadataArray, UIntPtr index, out UIntPtr keyLength) { }

		public static IntPtr grpcsharp_metadata_array_get_value(IntPtr metadataArray, UIntPtr index, out UIntPtr valueLength) { }

		public static CallCredentialsSafeHandle grpcsharp_metadata_credentials_create_from_plugin(IntPtr nativeCallbackTag) { }

		public static void grpcsharp_metadata_credentials_notify_from_plugin(IntPtr callbackPtr, IntPtr userData, MetadataArraySafeHandle metadataArray, StatusCode statusCode, string errorDetails) { }

		public static void grpcsharp_native_callback_dispatcher_init(NativeCallbackDispatcherCallback dispatcher) { }

		public static void grpcsharp_override_default_ssl_roots(string pemRootCerts) { }

		public static void grpcsharp_redirect_log(GprLogDelegate callback) { }

		public static CallSafeHandle grpcsharp_request_call_context_call(RequestCallContextSafeHandle ctx) { }

		public static RequestCallContextSafeHandle grpcsharp_request_call_context_create() { }

		public static Timespec grpcsharp_request_call_context_deadline(RequestCallContextSafeHandle ctx) { }

		public static void grpcsharp_request_call_context_destroy(IntPtr ctx) { }

		public static IntPtr grpcsharp_request_call_context_host(RequestCallContextSafeHandle ctx, out UIntPtr hostLength) { }

		public static IntPtr grpcsharp_request_call_context_method(RequestCallContextSafeHandle ctx, out UIntPtr methodLength) { }

		public static IntPtr grpcsharp_request_call_context_request_metadata(RequestCallContextSafeHandle ctx) { }

		public static void grpcsharp_request_call_context_reset(RequestCallContextSafeHandle ctx) { }

		public static ChannelSafeHandle grpcsharp_secure_channel_create(ChannelCredentialsSafeHandle credentials, string target, ChannelArgsSafeHandle channelArgs) { }

		public static int grpcsharp_server_add_insecure_http2_port(ServerSafeHandle server, string addr) { }

		public static int grpcsharp_server_add_secure_http2_port(ServerSafeHandle server, string addr, ServerCredentialsSafeHandle creds) { }

		public static void grpcsharp_server_cancel_all_calls(ServerSafeHandle server) { }

		public static ServerSafeHandle grpcsharp_server_create(ChannelArgsSafeHandle args) { }

		public static void grpcsharp_server_credentials_release(IntPtr credentials) { }

		public static void grpcsharp_server_destroy(IntPtr server) { }

		public static void grpcsharp_server_register_completion_queue(ServerSafeHandle server, CompletionQueueSafeHandle cq) { }

		public static CallError grpcsharp_server_request_call(ServerSafeHandle server, CompletionQueueSafeHandle cq, RequestCallContextSafeHandle ctx) { }

		public static void grpcsharp_server_shutdown_and_notify_callback(ServerSafeHandle server, CompletionQueueSafeHandle cq, BatchContextSafeHandle ctx) { }

		public static void grpcsharp_server_start(ServerSafeHandle server) { }

		public static void grpcsharp_shutdown() { }

		public static int grpcsharp_sizeof_grpc_event() { }

		public static IntPtr grpcsharp_slice_buffer_adjust_tail_space(SliceBufferSafeHandle sliceBuffer, UIntPtr availableTailSpace, UIntPtr requestedTailSpace) { }

		public static SliceBufferSafeHandle grpcsharp_slice_buffer_create() { }

		public static void grpcsharp_slice_buffer_destroy(IntPtr sliceBuffer) { }

		public static void grpcsharp_slice_buffer_reset_and_unref(SliceBufferSafeHandle sliceBuffer) { }

		public static UIntPtr grpcsharp_slice_buffer_slice_count(SliceBufferSafeHandle sliceBuffer) { }

		public static void grpcsharp_slice_buffer_slice_peek(SliceBufferSafeHandle sliceBuffer, UIntPtr index, out UIntPtr sliceLen, out IntPtr sliceDataPtr) { }

		public static ChannelCredentialsSafeHandle grpcsharp_ssl_credentials_create(string pemRootCerts, string keyCertPairCertChain, string keyCertPairPrivateKey, IntPtr verifyPeerCallbackTag) { }

		public static ServerCredentialsSafeHandle grpcsharp_ssl_server_credentials_create(string pemRootCerts, String[] keyCertPairCertChainArray, String[] keyCertPairPrivateKeyArray, UIntPtr numKeyCertPairs, SslClientCertificateRequestType clientCertificateRequest) { }

		public static CallError grpcsharp_test_call_start_unary_echo(CallSafeHandle call, BatchContextSafeHandle ctx, SliceBufferSafeHandle sendBuffer, WriteFlags writeFlags, MetadataArraySafeHandle metadataArray, CallFlags metadataFlags) { }

		public static CallError grpcsharp_test_callback(NativeCallbackTestDelegate callback) { }

		public static IntPtr grpcsharp_test_nop(IntPtr ptr) { }

		public static void grpcsharp_test_override_method(string methodName, string variant) { }

		public static IntPtr grpcsharp_version_string() { }

	}

	public class DllImportsFromSharedLib_x64_dll
	{
		private const string ImportName = "grpc_csharp_ext.x64.dll"; //Field offset: 0x0

		public DllImportsFromSharedLib_x64_dll() { }

		public static Timespec gprsharp_convert_clock_type(Timespec t, ClockType targetClock) { }

		public static void gprsharp_free(IntPtr ptr) { }

		public static Timespec gprsharp_inf_future(ClockType clockType) { }

		public static Timespec gprsharp_inf_past(ClockType clockType) { }

		public static Timespec gprsharp_now(ClockType clockType) { }

		public static int gprsharp_sizeof_timespec() { }

		public static IntPtr grpcsharp_auth_context_peer_identity_property_name(AuthContextSafeHandle authContext) { }

		public static NativeAuthPropertyIterator grpcsharp_auth_context_property_iterator(AuthContextSafeHandle authContext) { }

		public static void grpcsharp_auth_context_release(IntPtr authContext) { }

		public static IntPtr grpcsharp_auth_property_iterator_next(ref NativeAuthPropertyIterator iterator) { }

		public static BatchContextSafeHandle grpcsharp_batch_context_create() { }

		public static void grpcsharp_batch_context_destroy(IntPtr ctx) { }

		public static int grpcsharp_batch_context_recv_close_on_server_cancelled(BatchContextSafeHandle ctx) { }

		public static IntPtr grpcsharp_batch_context_recv_initial_metadata(BatchContextSafeHandle ctx) { }

		public static IntPtr grpcsharp_batch_context_recv_message_length(BatchContextSafeHandle ctx) { }

		public static int grpcsharp_batch_context_recv_message_next_slice_peek(BatchContextSafeHandle ctx, out UIntPtr sliceLen, out IntPtr sliceDataPtr) { }

		public static IntPtr grpcsharp_batch_context_recv_status_on_client_details(BatchContextSafeHandle ctx, out UIntPtr detailsLength) { }

		public static IntPtr grpcsharp_batch_context_recv_status_on_client_error_string(BatchContextSafeHandle ctx) { }

		public static StatusCode grpcsharp_batch_context_recv_status_on_client_status(BatchContextSafeHandle ctx) { }

		public static IntPtr grpcsharp_batch_context_recv_status_on_client_trailing_metadata(BatchContextSafeHandle ctx) { }

		public static void grpcsharp_batch_context_reset(BatchContextSafeHandle ctx) { }

		public static AuthContextSafeHandle grpcsharp_call_auth_context(CallSafeHandle call) { }

		public static CallError grpcsharp_call_cancel(CallSafeHandle call) { }

		public static CallError grpcsharp_call_cancel_with_status(CallSafeHandle call, StatusCode status, string description) { }

		public static void grpcsharp_call_credentials_release(IntPtr credentials) { }

		public static void grpcsharp_call_destroy(IntPtr call) { }

		public static CStringSafeHandle grpcsharp_call_get_peer(CallSafeHandle call) { }

		public static CallError grpcsharp_call_recv_initial_metadata(CallSafeHandle call, BatchContextSafeHandle ctx) { }

		public static CallError grpcsharp_call_recv_message(CallSafeHandle call, BatchContextSafeHandle ctx) { }

		public static CallError grpcsharp_call_send_close_from_client(CallSafeHandle call, BatchContextSafeHandle ctx) { }

		public static CallError grpcsharp_call_send_initial_metadata(CallSafeHandle call, BatchContextSafeHandle ctx, MetadataArraySafeHandle metadataArray) { }

		public static CallError grpcsharp_call_send_message(CallSafeHandle call, BatchContextSafeHandle ctx, SliceBufferSafeHandle sendBuffer, WriteFlags writeFlags, int sendEmptyInitialMetadata) { }

		public static CallError grpcsharp_call_send_status_from_server(CallSafeHandle call, BatchContextSafeHandle ctx, StatusCode statusCode, IntPtr statusMessage, UIntPtr statusMessageLen, MetadataArraySafeHandle metadataArray, int sendEmptyInitialMetadata, SliceBufferSafeHandle optionalSendBuffer, WriteFlags writeFlags) { }

		public static CallError grpcsharp_call_set_credentials(CallSafeHandle call, CallCredentialsSafeHandle credentials) { }

		public static CallError grpcsharp_call_start_client_streaming(CallSafeHandle call, BatchContextSafeHandle ctx, MetadataArraySafeHandle metadataArray, CallFlags metadataFlags) { }

		public static CallError grpcsharp_call_start_duplex_streaming(CallSafeHandle call, BatchContextSafeHandle ctx, MetadataArraySafeHandle metadataArray, CallFlags metadataFlags) { }

		public static CallError grpcsharp_call_start_server_streaming(CallSafeHandle call, BatchContextSafeHandle ctx, SliceBufferSafeHandle sendBuffer, WriteFlags writeFlags, MetadataArraySafeHandle metadataArray, CallFlags metadataFlags) { }

		public static CallError grpcsharp_call_start_serverside(CallSafeHandle call, BatchContextSafeHandle ctx) { }

		public static CallError grpcsharp_call_start_unary(CallSafeHandle call, BatchContextSafeHandle ctx, SliceBufferSafeHandle sendBuffer, WriteFlags writeFlags, MetadataArraySafeHandle metadataArray, CallFlags metadataFlags) { }

		public static ChannelArgsSafeHandle grpcsharp_channel_args_create(UIntPtr numArgs) { }

		public static void grpcsharp_channel_args_destroy(IntPtr args) { }

		public static void grpcsharp_channel_args_set_integer(ChannelArgsSafeHandle args, UIntPtr index, string key, int value) { }

		public static void grpcsharp_channel_args_set_string(ChannelArgsSafeHandle args, UIntPtr index, string key, string value) { }

		public static ChannelState grpcsharp_channel_check_connectivity_state(ChannelSafeHandle channel, int tryToConnect) { }

		public static CallSafeHandle grpcsharp_channel_create_call(ChannelSafeHandle channel, CallSafeHandle parentCall, ContextPropagationFlags propagationMask, CompletionQueueSafeHandle cq, string method, string host, Timespec deadline) { }

		public static void grpcsharp_channel_credentials_release(IntPtr credentials) { }

		public static void grpcsharp_channel_destroy(IntPtr channel) { }

		public static CStringSafeHandle grpcsharp_channel_get_target(ChannelSafeHandle call) { }

		public static void grpcsharp_channel_watch_connectivity_state(ChannelSafeHandle channel, ChannelState lastObservedState, Timespec deadline, CompletionQueueSafeHandle cq, BatchContextSafeHandle ctx) { }

		public static CompletionQueueSafeHandle grpcsharp_completion_queue_create_async() { }

		public static CompletionQueueSafeHandle grpcsharp_completion_queue_create_sync() { }

		public static void grpcsharp_completion_queue_destroy(IntPtr cq) { }

		public static CompletionQueueEvent grpcsharp_completion_queue_next(CompletionQueueSafeHandle cq) { }

		public static CompletionQueueEvent grpcsharp_completion_queue_pluck(CompletionQueueSafeHandle cq, IntPtr tag) { }

		public static void grpcsharp_completion_queue_shutdown(CompletionQueueSafeHandle cq) { }

		public static CallCredentialsSafeHandle grpcsharp_composite_call_credentials_create(CallCredentialsSafeHandle creds1, CallCredentialsSafeHandle creds2) { }

		public static ChannelCredentialsSafeHandle grpcsharp_composite_channel_credentials_create(ChannelCredentialsSafeHandle channelCreds, CallCredentialsSafeHandle callCreds) { }

		public static void grpcsharp_init() { }

		public static ChannelSafeHandle grpcsharp_insecure_channel_create(string target, ChannelArgsSafeHandle channelArgs) { }

		public static void grpcsharp_metadata_array_add(MetadataArraySafeHandle array, string key, Byte[] value, UIntPtr valueLength) { }

		public static UIntPtr grpcsharp_metadata_array_count(IntPtr metadataArray) { }

		public static MetadataArraySafeHandle grpcsharp_metadata_array_create(UIntPtr capacity) { }

		public static void grpcsharp_metadata_array_destroy_full(IntPtr array) { }

		public static IntPtr grpcsharp_metadata_array_get_key(IntPtr metadataArray, UIntPtr index, out UIntPtr keyLength) { }

		public static IntPtr grpcsharp_metadata_array_get_value(IntPtr metadataArray, UIntPtr index, out UIntPtr valueLength) { }

		public static CallCredentialsSafeHandle grpcsharp_metadata_credentials_create_from_plugin(IntPtr nativeCallbackTag) { }

		public static void grpcsharp_metadata_credentials_notify_from_plugin(IntPtr callbackPtr, IntPtr userData, MetadataArraySafeHandle metadataArray, StatusCode statusCode, string errorDetails) { }

		public static void grpcsharp_native_callback_dispatcher_init(NativeCallbackDispatcherCallback dispatcher) { }

		public static void grpcsharp_override_default_ssl_roots(string pemRootCerts) { }

		public static void grpcsharp_redirect_log(GprLogDelegate callback) { }

		public static CallSafeHandle grpcsharp_request_call_context_call(RequestCallContextSafeHandle ctx) { }

		public static RequestCallContextSafeHandle grpcsharp_request_call_context_create() { }

		public static Timespec grpcsharp_request_call_context_deadline(RequestCallContextSafeHandle ctx) { }

		public static void grpcsharp_request_call_context_destroy(IntPtr ctx) { }

		public static IntPtr grpcsharp_request_call_context_host(RequestCallContextSafeHandle ctx, out UIntPtr hostLength) { }

		public static IntPtr grpcsharp_request_call_context_method(RequestCallContextSafeHandle ctx, out UIntPtr methodLength) { }

		public static IntPtr grpcsharp_request_call_context_request_metadata(RequestCallContextSafeHandle ctx) { }

		public static void grpcsharp_request_call_context_reset(RequestCallContextSafeHandle ctx) { }

		public static ChannelSafeHandle grpcsharp_secure_channel_create(ChannelCredentialsSafeHandle credentials, string target, ChannelArgsSafeHandle channelArgs) { }

		public static int grpcsharp_server_add_insecure_http2_port(ServerSafeHandle server, string addr) { }

		public static int grpcsharp_server_add_secure_http2_port(ServerSafeHandle server, string addr, ServerCredentialsSafeHandle creds) { }

		public static void grpcsharp_server_cancel_all_calls(ServerSafeHandle server) { }

		public static ServerSafeHandle grpcsharp_server_create(ChannelArgsSafeHandle args) { }

		public static void grpcsharp_server_credentials_release(IntPtr credentials) { }

		public static void grpcsharp_server_destroy(IntPtr server) { }

		public static void grpcsharp_server_register_completion_queue(ServerSafeHandle server, CompletionQueueSafeHandle cq) { }

		public static CallError grpcsharp_server_request_call(ServerSafeHandle server, CompletionQueueSafeHandle cq, RequestCallContextSafeHandle ctx) { }

		public static void grpcsharp_server_shutdown_and_notify_callback(ServerSafeHandle server, CompletionQueueSafeHandle cq, BatchContextSafeHandle ctx) { }

		public static void grpcsharp_server_start(ServerSafeHandle server) { }

		public static void grpcsharp_shutdown() { }

		public static int grpcsharp_sizeof_grpc_event() { }

		public static IntPtr grpcsharp_slice_buffer_adjust_tail_space(SliceBufferSafeHandle sliceBuffer, UIntPtr availableTailSpace, UIntPtr requestedTailSpace) { }

		public static SliceBufferSafeHandle grpcsharp_slice_buffer_create() { }

		public static void grpcsharp_slice_buffer_destroy(IntPtr sliceBuffer) { }

		public static void grpcsharp_slice_buffer_reset_and_unref(SliceBufferSafeHandle sliceBuffer) { }

		public static UIntPtr grpcsharp_slice_buffer_slice_count(SliceBufferSafeHandle sliceBuffer) { }

		public static void grpcsharp_slice_buffer_slice_peek(SliceBufferSafeHandle sliceBuffer, UIntPtr index, out UIntPtr sliceLen, out IntPtr sliceDataPtr) { }

		public static ChannelCredentialsSafeHandle grpcsharp_ssl_credentials_create(string pemRootCerts, string keyCertPairCertChain, string keyCertPairPrivateKey, IntPtr verifyPeerCallbackTag) { }

		public static ServerCredentialsSafeHandle grpcsharp_ssl_server_credentials_create(string pemRootCerts, String[] keyCertPairCertChainArray, String[] keyCertPairPrivateKeyArray, UIntPtr numKeyCertPairs, SslClientCertificateRequestType clientCertificateRequest) { }

		public static CallError grpcsharp_test_call_start_unary_echo(CallSafeHandle call, BatchContextSafeHandle ctx, SliceBufferSafeHandle sendBuffer, WriteFlags writeFlags, MetadataArraySafeHandle metadataArray, CallFlags metadataFlags) { }

		public static CallError grpcsharp_test_callback(NativeCallbackTestDelegate callback) { }

		public static IntPtr grpcsharp_test_nop(IntPtr ptr) { }

		public static void grpcsharp_test_override_method(string methodName, string variant) { }

		public static IntPtr grpcsharp_version_string() { }

	}

	public class DllImportsFromSharedLib_x86
	{
		private const string ImportName = "grpc_csharp_ext.x86"; //Field offset: 0x0

		public DllImportsFromSharedLib_x86() { }

		public static Timespec gprsharp_convert_clock_type(Timespec t, ClockType targetClock) { }

		public static void gprsharp_free(IntPtr ptr) { }

		public static Timespec gprsharp_inf_future(ClockType clockType) { }

		public static Timespec gprsharp_inf_past(ClockType clockType) { }

		public static Timespec gprsharp_now(ClockType clockType) { }

		public static int gprsharp_sizeof_timespec() { }

		public static IntPtr grpcsharp_auth_context_peer_identity_property_name(AuthContextSafeHandle authContext) { }

		public static NativeAuthPropertyIterator grpcsharp_auth_context_property_iterator(AuthContextSafeHandle authContext) { }

		public static void grpcsharp_auth_context_release(IntPtr authContext) { }

		public static IntPtr grpcsharp_auth_property_iterator_next(ref NativeAuthPropertyIterator iterator) { }

		public static BatchContextSafeHandle grpcsharp_batch_context_create() { }

		public static void grpcsharp_batch_context_destroy(IntPtr ctx) { }

		public static int grpcsharp_batch_context_recv_close_on_server_cancelled(BatchContextSafeHandle ctx) { }

		public static IntPtr grpcsharp_batch_context_recv_initial_metadata(BatchContextSafeHandle ctx) { }

		public static IntPtr grpcsharp_batch_context_recv_message_length(BatchContextSafeHandle ctx) { }

		public static int grpcsharp_batch_context_recv_message_next_slice_peek(BatchContextSafeHandle ctx, out UIntPtr sliceLen, out IntPtr sliceDataPtr) { }

		public static IntPtr grpcsharp_batch_context_recv_status_on_client_details(BatchContextSafeHandle ctx, out UIntPtr detailsLength) { }

		public static IntPtr grpcsharp_batch_context_recv_status_on_client_error_string(BatchContextSafeHandle ctx) { }

		public static StatusCode grpcsharp_batch_context_recv_status_on_client_status(BatchContextSafeHandle ctx) { }

		public static IntPtr grpcsharp_batch_context_recv_status_on_client_trailing_metadata(BatchContextSafeHandle ctx) { }

		public static void grpcsharp_batch_context_reset(BatchContextSafeHandle ctx) { }

		public static AuthContextSafeHandle grpcsharp_call_auth_context(CallSafeHandle call) { }

		public static CallError grpcsharp_call_cancel(CallSafeHandle call) { }

		public static CallError grpcsharp_call_cancel_with_status(CallSafeHandle call, StatusCode status, string description) { }

		public static void grpcsharp_call_credentials_release(IntPtr credentials) { }

		public static void grpcsharp_call_destroy(IntPtr call) { }

		public static CStringSafeHandle grpcsharp_call_get_peer(CallSafeHandle call) { }

		public static CallError grpcsharp_call_recv_initial_metadata(CallSafeHandle call, BatchContextSafeHandle ctx) { }

		public static CallError grpcsharp_call_recv_message(CallSafeHandle call, BatchContextSafeHandle ctx) { }

		public static CallError grpcsharp_call_send_close_from_client(CallSafeHandle call, BatchContextSafeHandle ctx) { }

		public static CallError grpcsharp_call_send_initial_metadata(CallSafeHandle call, BatchContextSafeHandle ctx, MetadataArraySafeHandle metadataArray) { }

		public static CallError grpcsharp_call_send_message(CallSafeHandle call, BatchContextSafeHandle ctx, SliceBufferSafeHandle sendBuffer, WriteFlags writeFlags, int sendEmptyInitialMetadata) { }

		public static CallError grpcsharp_call_send_status_from_server(CallSafeHandle call, BatchContextSafeHandle ctx, StatusCode statusCode, IntPtr statusMessage, UIntPtr statusMessageLen, MetadataArraySafeHandle metadataArray, int sendEmptyInitialMetadata, SliceBufferSafeHandle optionalSendBuffer, WriteFlags writeFlags) { }

		public static CallError grpcsharp_call_set_credentials(CallSafeHandle call, CallCredentialsSafeHandle credentials) { }

		public static CallError grpcsharp_call_start_client_streaming(CallSafeHandle call, BatchContextSafeHandle ctx, MetadataArraySafeHandle metadataArray, CallFlags metadataFlags) { }

		public static CallError grpcsharp_call_start_duplex_streaming(CallSafeHandle call, BatchContextSafeHandle ctx, MetadataArraySafeHandle metadataArray, CallFlags metadataFlags) { }

		public static CallError grpcsharp_call_start_server_streaming(CallSafeHandle call, BatchContextSafeHandle ctx, SliceBufferSafeHandle sendBuffer, WriteFlags writeFlags, MetadataArraySafeHandle metadataArray, CallFlags metadataFlags) { }

		public static CallError grpcsharp_call_start_serverside(CallSafeHandle call, BatchContextSafeHandle ctx) { }

		public static CallError grpcsharp_call_start_unary(CallSafeHandle call, BatchContextSafeHandle ctx, SliceBufferSafeHandle sendBuffer, WriteFlags writeFlags, MetadataArraySafeHandle metadataArray, CallFlags metadataFlags) { }

		public static ChannelArgsSafeHandle grpcsharp_channel_args_create(UIntPtr numArgs) { }

		public static void grpcsharp_channel_args_destroy(IntPtr args) { }

		public static void grpcsharp_channel_args_set_integer(ChannelArgsSafeHandle args, UIntPtr index, string key, int value) { }

		public static void grpcsharp_channel_args_set_string(ChannelArgsSafeHandle args, UIntPtr index, string key, string value) { }

		public static ChannelState grpcsharp_channel_check_connectivity_state(ChannelSafeHandle channel, int tryToConnect) { }

		public static CallSafeHandle grpcsharp_channel_create_call(ChannelSafeHandle channel, CallSafeHandle parentCall, ContextPropagationFlags propagationMask, CompletionQueueSafeHandle cq, string method, string host, Timespec deadline) { }

		public static void grpcsharp_channel_credentials_release(IntPtr credentials) { }

		public static void grpcsharp_channel_destroy(IntPtr channel) { }

		public static CStringSafeHandle grpcsharp_channel_get_target(ChannelSafeHandle call) { }

		public static void grpcsharp_channel_watch_connectivity_state(ChannelSafeHandle channel, ChannelState lastObservedState, Timespec deadline, CompletionQueueSafeHandle cq, BatchContextSafeHandle ctx) { }

		public static CompletionQueueSafeHandle grpcsharp_completion_queue_create_async() { }

		public static CompletionQueueSafeHandle grpcsharp_completion_queue_create_sync() { }

		public static void grpcsharp_completion_queue_destroy(IntPtr cq) { }

		public static CompletionQueueEvent grpcsharp_completion_queue_next(CompletionQueueSafeHandle cq) { }

		public static CompletionQueueEvent grpcsharp_completion_queue_pluck(CompletionQueueSafeHandle cq, IntPtr tag) { }

		public static void grpcsharp_completion_queue_shutdown(CompletionQueueSafeHandle cq) { }

		public static CallCredentialsSafeHandle grpcsharp_composite_call_credentials_create(CallCredentialsSafeHandle creds1, CallCredentialsSafeHandle creds2) { }

		public static ChannelCredentialsSafeHandle grpcsharp_composite_channel_credentials_create(ChannelCredentialsSafeHandle channelCreds, CallCredentialsSafeHandle callCreds) { }

		public static void grpcsharp_init() { }

		public static ChannelSafeHandle grpcsharp_insecure_channel_create(string target, ChannelArgsSafeHandle channelArgs) { }

		public static void grpcsharp_metadata_array_add(MetadataArraySafeHandle array, string key, Byte[] value, UIntPtr valueLength) { }

		public static UIntPtr grpcsharp_metadata_array_count(IntPtr metadataArray) { }

		public static MetadataArraySafeHandle grpcsharp_metadata_array_create(UIntPtr capacity) { }

		public static void grpcsharp_metadata_array_destroy_full(IntPtr array) { }

		public static IntPtr grpcsharp_metadata_array_get_key(IntPtr metadataArray, UIntPtr index, out UIntPtr keyLength) { }

		public static IntPtr grpcsharp_metadata_array_get_value(IntPtr metadataArray, UIntPtr index, out UIntPtr valueLength) { }

		public static CallCredentialsSafeHandle grpcsharp_metadata_credentials_create_from_plugin(IntPtr nativeCallbackTag) { }

		public static void grpcsharp_metadata_credentials_notify_from_plugin(IntPtr callbackPtr, IntPtr userData, MetadataArraySafeHandle metadataArray, StatusCode statusCode, string errorDetails) { }

		public static void grpcsharp_native_callback_dispatcher_init(NativeCallbackDispatcherCallback dispatcher) { }

		public static void grpcsharp_override_default_ssl_roots(string pemRootCerts) { }

		public static void grpcsharp_redirect_log(GprLogDelegate callback) { }

		public static CallSafeHandle grpcsharp_request_call_context_call(RequestCallContextSafeHandle ctx) { }

		public static RequestCallContextSafeHandle grpcsharp_request_call_context_create() { }

		public static Timespec grpcsharp_request_call_context_deadline(RequestCallContextSafeHandle ctx) { }

		public static void grpcsharp_request_call_context_destroy(IntPtr ctx) { }

		public static IntPtr grpcsharp_request_call_context_host(RequestCallContextSafeHandle ctx, out UIntPtr hostLength) { }

		public static IntPtr grpcsharp_request_call_context_method(RequestCallContextSafeHandle ctx, out UIntPtr methodLength) { }

		public static IntPtr grpcsharp_request_call_context_request_metadata(RequestCallContextSafeHandle ctx) { }

		public static void grpcsharp_request_call_context_reset(RequestCallContextSafeHandle ctx) { }

		public static ChannelSafeHandle grpcsharp_secure_channel_create(ChannelCredentialsSafeHandle credentials, string target, ChannelArgsSafeHandle channelArgs) { }

		public static int grpcsharp_server_add_insecure_http2_port(ServerSafeHandle server, string addr) { }

		public static int grpcsharp_server_add_secure_http2_port(ServerSafeHandle server, string addr, ServerCredentialsSafeHandle creds) { }

		public static void grpcsharp_server_cancel_all_calls(ServerSafeHandle server) { }

		public static ServerSafeHandle grpcsharp_server_create(ChannelArgsSafeHandle args) { }

		public static void grpcsharp_server_credentials_release(IntPtr credentials) { }

		public static void grpcsharp_server_destroy(IntPtr server) { }

		public static void grpcsharp_server_register_completion_queue(ServerSafeHandle server, CompletionQueueSafeHandle cq) { }

		public static CallError grpcsharp_server_request_call(ServerSafeHandle server, CompletionQueueSafeHandle cq, RequestCallContextSafeHandle ctx) { }

		public static void grpcsharp_server_shutdown_and_notify_callback(ServerSafeHandle server, CompletionQueueSafeHandle cq, BatchContextSafeHandle ctx) { }

		public static void grpcsharp_server_start(ServerSafeHandle server) { }

		public static void grpcsharp_shutdown() { }

		public static int grpcsharp_sizeof_grpc_event() { }

		public static IntPtr grpcsharp_slice_buffer_adjust_tail_space(SliceBufferSafeHandle sliceBuffer, UIntPtr availableTailSpace, UIntPtr requestedTailSpace) { }

		public static SliceBufferSafeHandle grpcsharp_slice_buffer_create() { }

		public static void grpcsharp_slice_buffer_destroy(IntPtr sliceBuffer) { }

		public static void grpcsharp_slice_buffer_reset_and_unref(SliceBufferSafeHandle sliceBuffer) { }

		public static UIntPtr grpcsharp_slice_buffer_slice_count(SliceBufferSafeHandle sliceBuffer) { }

		public static void grpcsharp_slice_buffer_slice_peek(SliceBufferSafeHandle sliceBuffer, UIntPtr index, out UIntPtr sliceLen, out IntPtr sliceDataPtr) { }

		public static ChannelCredentialsSafeHandle grpcsharp_ssl_credentials_create(string pemRootCerts, string keyCertPairCertChain, string keyCertPairPrivateKey, IntPtr verifyPeerCallbackTag) { }

		public static ServerCredentialsSafeHandle grpcsharp_ssl_server_credentials_create(string pemRootCerts, String[] keyCertPairCertChainArray, String[] keyCertPairPrivateKeyArray, UIntPtr numKeyCertPairs, SslClientCertificateRequestType clientCertificateRequest) { }

		public static CallError grpcsharp_test_call_start_unary_echo(CallSafeHandle call, BatchContextSafeHandle ctx, SliceBufferSafeHandle sendBuffer, WriteFlags writeFlags, MetadataArraySafeHandle metadataArray, CallFlags metadataFlags) { }

		public static CallError grpcsharp_test_callback(NativeCallbackTestDelegate callback) { }

		public static IntPtr grpcsharp_test_nop(IntPtr ptr) { }

		public static void grpcsharp_test_override_method(string methodName, string variant) { }

		public static IntPtr grpcsharp_version_string() { }

	}

	public class DllImportsFromSharedLib_x86_dll
	{
		private const string ImportName = "grpc_csharp_ext.x86.dll"; //Field offset: 0x0

		public DllImportsFromSharedLib_x86_dll() { }

		public static Timespec gprsharp_convert_clock_type(Timespec t, ClockType targetClock) { }

		public static void gprsharp_free(IntPtr ptr) { }

		public static Timespec gprsharp_inf_future(ClockType clockType) { }

		public static Timespec gprsharp_inf_past(ClockType clockType) { }

		public static Timespec gprsharp_now(ClockType clockType) { }

		public static int gprsharp_sizeof_timespec() { }

		public static IntPtr grpcsharp_auth_context_peer_identity_property_name(AuthContextSafeHandle authContext) { }

		public static NativeAuthPropertyIterator grpcsharp_auth_context_property_iterator(AuthContextSafeHandle authContext) { }

		public static void grpcsharp_auth_context_release(IntPtr authContext) { }

		public static IntPtr grpcsharp_auth_property_iterator_next(ref NativeAuthPropertyIterator iterator) { }

		public static BatchContextSafeHandle grpcsharp_batch_context_create() { }

		public static void grpcsharp_batch_context_destroy(IntPtr ctx) { }

		public static int grpcsharp_batch_context_recv_close_on_server_cancelled(BatchContextSafeHandle ctx) { }

		public static IntPtr grpcsharp_batch_context_recv_initial_metadata(BatchContextSafeHandle ctx) { }

		public static IntPtr grpcsharp_batch_context_recv_message_length(BatchContextSafeHandle ctx) { }

		public static int grpcsharp_batch_context_recv_message_next_slice_peek(BatchContextSafeHandle ctx, out UIntPtr sliceLen, out IntPtr sliceDataPtr) { }

		public static IntPtr grpcsharp_batch_context_recv_status_on_client_details(BatchContextSafeHandle ctx, out UIntPtr detailsLength) { }

		public static IntPtr grpcsharp_batch_context_recv_status_on_client_error_string(BatchContextSafeHandle ctx) { }

		public static StatusCode grpcsharp_batch_context_recv_status_on_client_status(BatchContextSafeHandle ctx) { }

		public static IntPtr grpcsharp_batch_context_recv_status_on_client_trailing_metadata(BatchContextSafeHandle ctx) { }

		public static void grpcsharp_batch_context_reset(BatchContextSafeHandle ctx) { }

		public static AuthContextSafeHandle grpcsharp_call_auth_context(CallSafeHandle call) { }

		public static CallError grpcsharp_call_cancel(CallSafeHandle call) { }

		public static CallError grpcsharp_call_cancel_with_status(CallSafeHandle call, StatusCode status, string description) { }

		public static void grpcsharp_call_credentials_release(IntPtr credentials) { }

		public static void grpcsharp_call_destroy(IntPtr call) { }

		public static CStringSafeHandle grpcsharp_call_get_peer(CallSafeHandle call) { }

		public static CallError grpcsharp_call_recv_initial_metadata(CallSafeHandle call, BatchContextSafeHandle ctx) { }

		public static CallError grpcsharp_call_recv_message(CallSafeHandle call, BatchContextSafeHandle ctx) { }

		public static CallError grpcsharp_call_send_close_from_client(CallSafeHandle call, BatchContextSafeHandle ctx) { }

		public static CallError grpcsharp_call_send_initial_metadata(CallSafeHandle call, BatchContextSafeHandle ctx, MetadataArraySafeHandle metadataArray) { }

		public static CallError grpcsharp_call_send_message(CallSafeHandle call, BatchContextSafeHandle ctx, SliceBufferSafeHandle sendBuffer, WriteFlags writeFlags, int sendEmptyInitialMetadata) { }

		public static CallError grpcsharp_call_send_status_from_server(CallSafeHandle call, BatchContextSafeHandle ctx, StatusCode statusCode, IntPtr statusMessage, UIntPtr statusMessageLen, MetadataArraySafeHandle metadataArray, int sendEmptyInitialMetadata, SliceBufferSafeHandle optionalSendBuffer, WriteFlags writeFlags) { }

		public static CallError grpcsharp_call_set_credentials(CallSafeHandle call, CallCredentialsSafeHandle credentials) { }

		public static CallError grpcsharp_call_start_client_streaming(CallSafeHandle call, BatchContextSafeHandle ctx, MetadataArraySafeHandle metadataArray, CallFlags metadataFlags) { }

		public static CallError grpcsharp_call_start_duplex_streaming(CallSafeHandle call, BatchContextSafeHandle ctx, MetadataArraySafeHandle metadataArray, CallFlags metadataFlags) { }

		public static CallError grpcsharp_call_start_server_streaming(CallSafeHandle call, BatchContextSafeHandle ctx, SliceBufferSafeHandle sendBuffer, WriteFlags writeFlags, MetadataArraySafeHandle metadataArray, CallFlags metadataFlags) { }

		public static CallError grpcsharp_call_start_serverside(CallSafeHandle call, BatchContextSafeHandle ctx) { }

		public static CallError grpcsharp_call_start_unary(CallSafeHandle call, BatchContextSafeHandle ctx, SliceBufferSafeHandle sendBuffer, WriteFlags writeFlags, MetadataArraySafeHandle metadataArray, CallFlags metadataFlags) { }

		public static ChannelArgsSafeHandle grpcsharp_channel_args_create(UIntPtr numArgs) { }

		public static void grpcsharp_channel_args_destroy(IntPtr args) { }

		public static void grpcsharp_channel_args_set_integer(ChannelArgsSafeHandle args, UIntPtr index, string key, int value) { }

		public static void grpcsharp_channel_args_set_string(ChannelArgsSafeHandle args, UIntPtr index, string key, string value) { }

		public static ChannelState grpcsharp_channel_check_connectivity_state(ChannelSafeHandle channel, int tryToConnect) { }

		public static CallSafeHandle grpcsharp_channel_create_call(ChannelSafeHandle channel, CallSafeHandle parentCall, ContextPropagationFlags propagationMask, CompletionQueueSafeHandle cq, string method, string host, Timespec deadline) { }

		public static void grpcsharp_channel_credentials_release(IntPtr credentials) { }

		public static void grpcsharp_channel_destroy(IntPtr channel) { }

		public static CStringSafeHandle grpcsharp_channel_get_target(ChannelSafeHandle call) { }

		public static void grpcsharp_channel_watch_connectivity_state(ChannelSafeHandle channel, ChannelState lastObservedState, Timespec deadline, CompletionQueueSafeHandle cq, BatchContextSafeHandle ctx) { }

		public static CompletionQueueSafeHandle grpcsharp_completion_queue_create_async() { }

		public static CompletionQueueSafeHandle grpcsharp_completion_queue_create_sync() { }

		public static void grpcsharp_completion_queue_destroy(IntPtr cq) { }

		public static CompletionQueueEvent grpcsharp_completion_queue_next(CompletionQueueSafeHandle cq) { }

		public static CompletionQueueEvent grpcsharp_completion_queue_pluck(CompletionQueueSafeHandle cq, IntPtr tag) { }

		public static void grpcsharp_completion_queue_shutdown(CompletionQueueSafeHandle cq) { }

		public static CallCredentialsSafeHandle grpcsharp_composite_call_credentials_create(CallCredentialsSafeHandle creds1, CallCredentialsSafeHandle creds2) { }

		public static ChannelCredentialsSafeHandle grpcsharp_composite_channel_credentials_create(ChannelCredentialsSafeHandle channelCreds, CallCredentialsSafeHandle callCreds) { }

		public static void grpcsharp_init() { }

		public static ChannelSafeHandle grpcsharp_insecure_channel_create(string target, ChannelArgsSafeHandle channelArgs) { }

		public static void grpcsharp_metadata_array_add(MetadataArraySafeHandle array, string key, Byte[] value, UIntPtr valueLength) { }

		public static UIntPtr grpcsharp_metadata_array_count(IntPtr metadataArray) { }

		public static MetadataArraySafeHandle grpcsharp_metadata_array_create(UIntPtr capacity) { }

		public static void grpcsharp_metadata_array_destroy_full(IntPtr array) { }

		public static IntPtr grpcsharp_metadata_array_get_key(IntPtr metadataArray, UIntPtr index, out UIntPtr keyLength) { }

		public static IntPtr grpcsharp_metadata_array_get_value(IntPtr metadataArray, UIntPtr index, out UIntPtr valueLength) { }

		public static CallCredentialsSafeHandle grpcsharp_metadata_credentials_create_from_plugin(IntPtr nativeCallbackTag) { }

		public static void grpcsharp_metadata_credentials_notify_from_plugin(IntPtr callbackPtr, IntPtr userData, MetadataArraySafeHandle metadataArray, StatusCode statusCode, string errorDetails) { }

		public static void grpcsharp_native_callback_dispatcher_init(NativeCallbackDispatcherCallback dispatcher) { }

		public static void grpcsharp_override_default_ssl_roots(string pemRootCerts) { }

		public static void grpcsharp_redirect_log(GprLogDelegate callback) { }

		public static CallSafeHandle grpcsharp_request_call_context_call(RequestCallContextSafeHandle ctx) { }

		public static RequestCallContextSafeHandle grpcsharp_request_call_context_create() { }

		public static Timespec grpcsharp_request_call_context_deadline(RequestCallContextSafeHandle ctx) { }

		public static void grpcsharp_request_call_context_destroy(IntPtr ctx) { }

		public static IntPtr grpcsharp_request_call_context_host(RequestCallContextSafeHandle ctx, out UIntPtr hostLength) { }

		public static IntPtr grpcsharp_request_call_context_method(RequestCallContextSafeHandle ctx, out UIntPtr methodLength) { }

		public static IntPtr grpcsharp_request_call_context_request_metadata(RequestCallContextSafeHandle ctx) { }

		public static void grpcsharp_request_call_context_reset(RequestCallContextSafeHandle ctx) { }

		public static ChannelSafeHandle grpcsharp_secure_channel_create(ChannelCredentialsSafeHandle credentials, string target, ChannelArgsSafeHandle channelArgs) { }

		public static int grpcsharp_server_add_insecure_http2_port(ServerSafeHandle server, string addr) { }

		public static int grpcsharp_server_add_secure_http2_port(ServerSafeHandle server, string addr, ServerCredentialsSafeHandle creds) { }

		public static void grpcsharp_server_cancel_all_calls(ServerSafeHandle server) { }

		public static ServerSafeHandle grpcsharp_server_create(ChannelArgsSafeHandle args) { }

		public static void grpcsharp_server_credentials_release(IntPtr credentials) { }

		public static void grpcsharp_server_destroy(IntPtr server) { }

		public static void grpcsharp_server_register_completion_queue(ServerSafeHandle server, CompletionQueueSafeHandle cq) { }

		public static CallError grpcsharp_server_request_call(ServerSafeHandle server, CompletionQueueSafeHandle cq, RequestCallContextSafeHandle ctx) { }

		public static void grpcsharp_server_shutdown_and_notify_callback(ServerSafeHandle server, CompletionQueueSafeHandle cq, BatchContextSafeHandle ctx) { }

		public static void grpcsharp_server_start(ServerSafeHandle server) { }

		public static void grpcsharp_shutdown() { }

		public static int grpcsharp_sizeof_grpc_event() { }

		public static IntPtr grpcsharp_slice_buffer_adjust_tail_space(SliceBufferSafeHandle sliceBuffer, UIntPtr availableTailSpace, UIntPtr requestedTailSpace) { }

		public static SliceBufferSafeHandle grpcsharp_slice_buffer_create() { }

		public static void grpcsharp_slice_buffer_destroy(IntPtr sliceBuffer) { }

		public static void grpcsharp_slice_buffer_reset_and_unref(SliceBufferSafeHandle sliceBuffer) { }

		public static UIntPtr grpcsharp_slice_buffer_slice_count(SliceBufferSafeHandle sliceBuffer) { }

		public static void grpcsharp_slice_buffer_slice_peek(SliceBufferSafeHandle sliceBuffer, UIntPtr index, out UIntPtr sliceLen, out IntPtr sliceDataPtr) { }

		public static ChannelCredentialsSafeHandle grpcsharp_ssl_credentials_create(string pemRootCerts, string keyCertPairCertChain, string keyCertPairPrivateKey, IntPtr verifyPeerCallbackTag) { }

		public static ServerCredentialsSafeHandle grpcsharp_ssl_server_credentials_create(string pemRootCerts, String[] keyCertPairCertChainArray, String[] keyCertPairPrivateKeyArray, UIntPtr numKeyCertPairs, SslClientCertificateRequestType clientCertificateRequest) { }

		public static CallError grpcsharp_test_call_start_unary_echo(CallSafeHandle call, BatchContextSafeHandle ctx, SliceBufferSafeHandle sendBuffer, WriteFlags writeFlags, MetadataArraySafeHandle metadataArray, CallFlags metadataFlags) { }

		public static CallError grpcsharp_test_callback(NativeCallbackTestDelegate callback) { }

		public static IntPtr grpcsharp_test_nop(IntPtr ptr) { }

		public static void grpcsharp_test_override_method(string methodName, string variant) { }

		public static IntPtr grpcsharp_version_string() { }

	}

	public class DllImportsFromStaticLib
	{
		private const string ImportName = "__Internal"; //Field offset: 0x0

		public DllImportsFromStaticLib() { }

		public static Timespec gprsharp_convert_clock_type(Timespec t, ClockType targetClock) { }

		public static void gprsharp_free(IntPtr ptr) { }

		public static Timespec gprsharp_inf_future(ClockType clockType) { }

		public static Timespec gprsharp_inf_past(ClockType clockType) { }

		public static Timespec gprsharp_now(ClockType clockType) { }

		public static int gprsharp_sizeof_timespec() { }

		public static IntPtr grpcsharp_auth_context_peer_identity_property_name(AuthContextSafeHandle authContext) { }

		public static NativeAuthPropertyIterator grpcsharp_auth_context_property_iterator(AuthContextSafeHandle authContext) { }

		public static void grpcsharp_auth_context_release(IntPtr authContext) { }

		public static IntPtr grpcsharp_auth_property_iterator_next(ref NativeAuthPropertyIterator iterator) { }

		public static BatchContextSafeHandle grpcsharp_batch_context_create() { }

		public static void grpcsharp_batch_context_destroy(IntPtr ctx) { }

		public static int grpcsharp_batch_context_recv_close_on_server_cancelled(BatchContextSafeHandle ctx) { }

		public static IntPtr grpcsharp_batch_context_recv_initial_metadata(BatchContextSafeHandle ctx) { }

		public static IntPtr grpcsharp_batch_context_recv_message_length(BatchContextSafeHandle ctx) { }

		public static int grpcsharp_batch_context_recv_message_next_slice_peek(BatchContextSafeHandle ctx, out UIntPtr sliceLen, out IntPtr sliceDataPtr) { }

		public static IntPtr grpcsharp_batch_context_recv_status_on_client_details(BatchContextSafeHandle ctx, out UIntPtr detailsLength) { }

		public static IntPtr grpcsharp_batch_context_recv_status_on_client_error_string(BatchContextSafeHandle ctx) { }

		public static StatusCode grpcsharp_batch_context_recv_status_on_client_status(BatchContextSafeHandle ctx) { }

		public static IntPtr grpcsharp_batch_context_recv_status_on_client_trailing_metadata(BatchContextSafeHandle ctx) { }

		public static void grpcsharp_batch_context_reset(BatchContextSafeHandle ctx) { }

		public static AuthContextSafeHandle grpcsharp_call_auth_context(CallSafeHandle call) { }

		public static CallError grpcsharp_call_cancel(CallSafeHandle call) { }

		public static CallError grpcsharp_call_cancel_with_status(CallSafeHandle call, StatusCode status, string description) { }

		public static void grpcsharp_call_credentials_release(IntPtr credentials) { }

		public static void grpcsharp_call_destroy(IntPtr call) { }

		public static CStringSafeHandle grpcsharp_call_get_peer(CallSafeHandle call) { }

		public static CallError grpcsharp_call_recv_initial_metadata(CallSafeHandle call, BatchContextSafeHandle ctx) { }

		public static CallError grpcsharp_call_recv_message(CallSafeHandle call, BatchContextSafeHandle ctx) { }

		public static CallError grpcsharp_call_send_close_from_client(CallSafeHandle call, BatchContextSafeHandle ctx) { }

		public static CallError grpcsharp_call_send_initial_metadata(CallSafeHandle call, BatchContextSafeHandle ctx, MetadataArraySafeHandle metadataArray) { }

		public static CallError grpcsharp_call_send_message(CallSafeHandle call, BatchContextSafeHandle ctx, SliceBufferSafeHandle sendBuffer, WriteFlags writeFlags, int sendEmptyInitialMetadata) { }

		public static CallError grpcsharp_call_send_status_from_server(CallSafeHandle call, BatchContextSafeHandle ctx, StatusCode statusCode, IntPtr statusMessage, UIntPtr statusMessageLen, MetadataArraySafeHandle metadataArray, int sendEmptyInitialMetadata, SliceBufferSafeHandle optionalSendBuffer, WriteFlags writeFlags) { }

		public static CallError grpcsharp_call_set_credentials(CallSafeHandle call, CallCredentialsSafeHandle credentials) { }

		public static CallError grpcsharp_call_start_client_streaming(CallSafeHandle call, BatchContextSafeHandle ctx, MetadataArraySafeHandle metadataArray, CallFlags metadataFlags) { }

		public static CallError grpcsharp_call_start_duplex_streaming(CallSafeHandle call, BatchContextSafeHandle ctx, MetadataArraySafeHandle metadataArray, CallFlags metadataFlags) { }

		public static CallError grpcsharp_call_start_server_streaming(CallSafeHandle call, BatchContextSafeHandle ctx, SliceBufferSafeHandle sendBuffer, WriteFlags writeFlags, MetadataArraySafeHandle metadataArray, CallFlags metadataFlags) { }

		public static CallError grpcsharp_call_start_serverside(CallSafeHandle call, BatchContextSafeHandle ctx) { }

		public static CallError grpcsharp_call_start_unary(CallSafeHandle call, BatchContextSafeHandle ctx, SliceBufferSafeHandle sendBuffer, WriteFlags writeFlags, MetadataArraySafeHandle metadataArray, CallFlags metadataFlags) { }

		public static ChannelArgsSafeHandle grpcsharp_channel_args_create(UIntPtr numArgs) { }

		public static void grpcsharp_channel_args_destroy(IntPtr args) { }

		public static void grpcsharp_channel_args_set_integer(ChannelArgsSafeHandle args, UIntPtr index, string key, int value) { }

		public static void grpcsharp_channel_args_set_string(ChannelArgsSafeHandle args, UIntPtr index, string key, string value) { }

		public static ChannelState grpcsharp_channel_check_connectivity_state(ChannelSafeHandle channel, int tryToConnect) { }

		public static CallSafeHandle grpcsharp_channel_create_call(ChannelSafeHandle channel, CallSafeHandle parentCall, ContextPropagationFlags propagationMask, CompletionQueueSafeHandle cq, string method, string host, Timespec deadline) { }

		public static void grpcsharp_channel_credentials_release(IntPtr credentials) { }

		public static void grpcsharp_channel_destroy(IntPtr channel) { }

		public static CStringSafeHandle grpcsharp_channel_get_target(ChannelSafeHandle call) { }

		public static void grpcsharp_channel_watch_connectivity_state(ChannelSafeHandle channel, ChannelState lastObservedState, Timespec deadline, CompletionQueueSafeHandle cq, BatchContextSafeHandle ctx) { }

		public static CompletionQueueSafeHandle grpcsharp_completion_queue_create_async() { }

		public static CompletionQueueSafeHandle grpcsharp_completion_queue_create_sync() { }

		public static void grpcsharp_completion_queue_destroy(IntPtr cq) { }

		public static CompletionQueueEvent grpcsharp_completion_queue_next(CompletionQueueSafeHandle cq) { }

		public static CompletionQueueEvent grpcsharp_completion_queue_pluck(CompletionQueueSafeHandle cq, IntPtr tag) { }

		public static void grpcsharp_completion_queue_shutdown(CompletionQueueSafeHandle cq) { }

		public static CallCredentialsSafeHandle grpcsharp_composite_call_credentials_create(CallCredentialsSafeHandle creds1, CallCredentialsSafeHandle creds2) { }

		public static ChannelCredentialsSafeHandle grpcsharp_composite_channel_credentials_create(ChannelCredentialsSafeHandle channelCreds, CallCredentialsSafeHandle callCreds) { }

		public static void grpcsharp_init() { }

		public static ChannelSafeHandle grpcsharp_insecure_channel_create(string target, ChannelArgsSafeHandle channelArgs) { }

		public static void grpcsharp_metadata_array_add(MetadataArraySafeHandle array, string key, Byte[] value, UIntPtr valueLength) { }

		public static UIntPtr grpcsharp_metadata_array_count(IntPtr metadataArray) { }

		public static MetadataArraySafeHandle grpcsharp_metadata_array_create(UIntPtr capacity) { }

		public static void grpcsharp_metadata_array_destroy_full(IntPtr array) { }

		public static IntPtr grpcsharp_metadata_array_get_key(IntPtr metadataArray, UIntPtr index, out UIntPtr keyLength) { }

		public static IntPtr grpcsharp_metadata_array_get_value(IntPtr metadataArray, UIntPtr index, out UIntPtr valueLength) { }

		public static CallCredentialsSafeHandle grpcsharp_metadata_credentials_create_from_plugin(IntPtr nativeCallbackTag) { }

		public static void grpcsharp_metadata_credentials_notify_from_plugin(IntPtr callbackPtr, IntPtr userData, MetadataArraySafeHandle metadataArray, StatusCode statusCode, string errorDetails) { }

		public static void grpcsharp_native_callback_dispatcher_init(NativeCallbackDispatcherCallback dispatcher) { }

		public static void grpcsharp_override_default_ssl_roots(string pemRootCerts) { }

		public static void grpcsharp_redirect_log(GprLogDelegate callback) { }

		public static CallSafeHandle grpcsharp_request_call_context_call(RequestCallContextSafeHandle ctx) { }

		public static RequestCallContextSafeHandle grpcsharp_request_call_context_create() { }

		public static Timespec grpcsharp_request_call_context_deadline(RequestCallContextSafeHandle ctx) { }

		public static void grpcsharp_request_call_context_destroy(IntPtr ctx) { }

		public static IntPtr grpcsharp_request_call_context_host(RequestCallContextSafeHandle ctx, out UIntPtr hostLength) { }

		public static IntPtr grpcsharp_request_call_context_method(RequestCallContextSafeHandle ctx, out UIntPtr methodLength) { }

		public static IntPtr grpcsharp_request_call_context_request_metadata(RequestCallContextSafeHandle ctx) { }

		public static void grpcsharp_request_call_context_reset(RequestCallContextSafeHandle ctx) { }

		public static ChannelSafeHandle grpcsharp_secure_channel_create(ChannelCredentialsSafeHandle credentials, string target, ChannelArgsSafeHandle channelArgs) { }

		public static int grpcsharp_server_add_insecure_http2_port(ServerSafeHandle server, string addr) { }

		public static int grpcsharp_server_add_secure_http2_port(ServerSafeHandle server, string addr, ServerCredentialsSafeHandle creds) { }

		public static void grpcsharp_server_cancel_all_calls(ServerSafeHandle server) { }

		public static ServerSafeHandle grpcsharp_server_create(ChannelArgsSafeHandle args) { }

		public static void grpcsharp_server_credentials_release(IntPtr credentials) { }

		public static void grpcsharp_server_destroy(IntPtr server) { }

		public static void grpcsharp_server_register_completion_queue(ServerSafeHandle server, CompletionQueueSafeHandle cq) { }

		public static CallError grpcsharp_server_request_call(ServerSafeHandle server, CompletionQueueSafeHandle cq, RequestCallContextSafeHandle ctx) { }

		public static void grpcsharp_server_shutdown_and_notify_callback(ServerSafeHandle server, CompletionQueueSafeHandle cq, BatchContextSafeHandle ctx) { }

		public static void grpcsharp_server_start(ServerSafeHandle server) { }

		public static void grpcsharp_shutdown() { }

		public static int grpcsharp_sizeof_grpc_event() { }

		public static IntPtr grpcsharp_slice_buffer_adjust_tail_space(SliceBufferSafeHandle sliceBuffer, UIntPtr availableTailSpace, UIntPtr requestedTailSpace) { }

		public static SliceBufferSafeHandle grpcsharp_slice_buffer_create() { }

		public static void grpcsharp_slice_buffer_destroy(IntPtr sliceBuffer) { }

		public static void grpcsharp_slice_buffer_reset_and_unref(SliceBufferSafeHandle sliceBuffer) { }

		public static UIntPtr grpcsharp_slice_buffer_slice_count(SliceBufferSafeHandle sliceBuffer) { }

		public static void grpcsharp_slice_buffer_slice_peek(SliceBufferSafeHandle sliceBuffer, UIntPtr index, out UIntPtr sliceLen, out IntPtr sliceDataPtr) { }

		public static ChannelCredentialsSafeHandle grpcsharp_ssl_credentials_create(string pemRootCerts, string keyCertPairCertChain, string keyCertPairPrivateKey, IntPtr verifyPeerCallbackTag) { }

		public static ServerCredentialsSafeHandle grpcsharp_ssl_server_credentials_create(string pemRootCerts, String[] keyCertPairCertChainArray, String[] keyCertPairPrivateKeyArray, UIntPtr numKeyCertPairs, SslClientCertificateRequestType clientCertificateRequest) { }

		public static CallError grpcsharp_test_call_start_unary_echo(CallSafeHandle call, BatchContextSafeHandle ctx, SliceBufferSafeHandle sendBuffer, WriteFlags writeFlags, MetadataArraySafeHandle metadataArray, CallFlags metadataFlags) { }

		public static CallError grpcsharp_test_callback(NativeCallbackTestDelegate callback) { }

		public static IntPtr grpcsharp_test_nop(IntPtr ptr) { }

		public static void grpcsharp_test_override_method(string methodName, string variant) { }

		public static IntPtr grpcsharp_version_string() { }

	}

	public readonly grpcsharp_init_delegate grpcsharp_init; //Field offset: 0x10
	public readonly grpcsharp_shutdown_delegate grpcsharp_shutdown; //Field offset: 0x18
	public readonly grpcsharp_version_string_delegate grpcsharp_version_string; //Field offset: 0x20
	public readonly grpcsharp_batch_context_create_delegate grpcsharp_batch_context_create; //Field offset: 0x28
	public readonly grpcsharp_batch_context_recv_initial_metadata_delegate grpcsharp_batch_context_recv_initial_metadata; //Field offset: 0x30
	public readonly grpcsharp_batch_context_recv_message_length_delegate grpcsharp_batch_context_recv_message_length; //Field offset: 0x38
	public readonly grpcsharp_batch_context_recv_message_next_slice_peek_delegate grpcsharp_batch_context_recv_message_next_slice_peek; //Field offset: 0x40
	public readonly grpcsharp_batch_context_recv_status_on_client_status_delegate grpcsharp_batch_context_recv_status_on_client_status; //Field offset: 0x48
	public readonly grpcsharp_batch_context_recv_status_on_client_details_delegate grpcsharp_batch_context_recv_status_on_client_details; //Field offset: 0x50
	public readonly grpcsharp_batch_context_recv_status_on_client_error_string_delegate grpcsharp_batch_context_recv_status_on_client_error_string; //Field offset: 0x58
	public readonly grpcsharp_batch_context_recv_status_on_client_trailing_metadata_delegate grpcsharp_batch_context_recv_status_on_client_trailing_metadata; //Field offset: 0x60
	public readonly grpcsharp_batch_context_recv_close_on_server_cancelled_delegate grpcsharp_batch_context_recv_close_on_server_cancelled; //Field offset: 0x68
	public readonly grpcsharp_batch_context_reset_delegate grpcsharp_batch_context_reset; //Field offset: 0x70
	public readonly grpcsharp_batch_context_destroy_delegate grpcsharp_batch_context_destroy; //Field offset: 0x78
	public readonly grpcsharp_request_call_context_create_delegate grpcsharp_request_call_context_create; //Field offset: 0x80
	public readonly grpcsharp_request_call_context_call_delegate grpcsharp_request_call_context_call; //Field offset: 0x88
	public readonly grpcsharp_request_call_context_method_delegate grpcsharp_request_call_context_method; //Field offset: 0x90
	public readonly grpcsharp_request_call_context_host_delegate grpcsharp_request_call_context_host; //Field offset: 0x98
	public readonly grpcsharp_request_call_context_deadline_delegate grpcsharp_request_call_context_deadline; //Field offset: 0xA0
	public readonly grpcsharp_request_call_context_request_metadata_delegate grpcsharp_request_call_context_request_metadata; //Field offset: 0xA8
	public readonly grpcsharp_request_call_context_reset_delegate grpcsharp_request_call_context_reset; //Field offset: 0xB0
	public readonly grpcsharp_request_call_context_destroy_delegate grpcsharp_request_call_context_destroy; //Field offset: 0xB8
	public readonly grpcsharp_composite_call_credentials_create_delegate grpcsharp_composite_call_credentials_create; //Field offset: 0xC0
	public readonly grpcsharp_call_credentials_release_delegate grpcsharp_call_credentials_release; //Field offset: 0xC8
	public readonly grpcsharp_call_cancel_delegate grpcsharp_call_cancel; //Field offset: 0xD0
	public readonly grpcsharp_call_cancel_with_status_delegate grpcsharp_call_cancel_with_status; //Field offset: 0xD8
	public readonly grpcsharp_call_start_unary_delegate grpcsharp_call_start_unary; //Field offset: 0xE0
	public readonly grpcsharp_call_start_client_streaming_delegate grpcsharp_call_start_client_streaming; //Field offset: 0xE8
	public readonly grpcsharp_call_start_server_streaming_delegate grpcsharp_call_start_server_streaming; //Field offset: 0xF0
	public readonly grpcsharp_call_start_duplex_streaming_delegate grpcsharp_call_start_duplex_streaming; //Field offset: 0xF8
	public readonly grpcsharp_call_send_message_delegate grpcsharp_call_send_message; //Field offset: 0x100
	public readonly grpcsharp_call_send_close_from_client_delegate grpcsharp_call_send_close_from_client; //Field offset: 0x108
	public readonly grpcsharp_call_send_status_from_server_delegate grpcsharp_call_send_status_from_server; //Field offset: 0x110
	public readonly grpcsharp_call_recv_message_delegate grpcsharp_call_recv_message; //Field offset: 0x118
	public readonly grpcsharp_call_recv_initial_metadata_delegate grpcsharp_call_recv_initial_metadata; //Field offset: 0x120
	public readonly grpcsharp_call_start_serverside_delegate grpcsharp_call_start_serverside; //Field offset: 0x128
	public readonly grpcsharp_call_send_initial_metadata_delegate grpcsharp_call_send_initial_metadata; //Field offset: 0x130
	public readonly grpcsharp_call_set_credentials_delegate grpcsharp_call_set_credentials; //Field offset: 0x138
	public readonly grpcsharp_call_get_peer_delegate grpcsharp_call_get_peer; //Field offset: 0x140
	public readonly grpcsharp_call_destroy_delegate grpcsharp_call_destroy; //Field offset: 0x148
	public readonly grpcsharp_channel_args_create_delegate grpcsharp_channel_args_create; //Field offset: 0x150
	public readonly grpcsharp_channel_args_set_string_delegate grpcsharp_channel_args_set_string; //Field offset: 0x158
	public readonly grpcsharp_channel_args_set_integer_delegate grpcsharp_channel_args_set_integer; //Field offset: 0x160
	public readonly grpcsharp_channel_args_destroy_delegate grpcsharp_channel_args_destroy; //Field offset: 0x168
	public readonly grpcsharp_override_default_ssl_roots_delegate grpcsharp_override_default_ssl_roots; //Field offset: 0x170
	public readonly grpcsharp_ssl_credentials_create_delegate grpcsharp_ssl_credentials_create; //Field offset: 0x178
	public readonly grpcsharp_composite_channel_credentials_create_delegate grpcsharp_composite_channel_credentials_create; //Field offset: 0x180
	public readonly grpcsharp_channel_credentials_release_delegate grpcsharp_channel_credentials_release; //Field offset: 0x188
	public readonly grpcsharp_insecure_channel_create_delegate grpcsharp_insecure_channel_create; //Field offset: 0x190
	public readonly grpcsharp_secure_channel_create_delegate grpcsharp_secure_channel_create; //Field offset: 0x198
	public readonly grpcsharp_channel_create_call_delegate grpcsharp_channel_create_call; //Field offset: 0x1A0
	public readonly grpcsharp_channel_check_connectivity_state_delegate grpcsharp_channel_check_connectivity_state; //Field offset: 0x1A8
	public readonly grpcsharp_channel_watch_connectivity_state_delegate grpcsharp_channel_watch_connectivity_state; //Field offset: 0x1B0
	public readonly grpcsharp_channel_get_target_delegate grpcsharp_channel_get_target; //Field offset: 0x1B8
	public readonly grpcsharp_channel_destroy_delegate grpcsharp_channel_destroy; //Field offset: 0x1C0
	public readonly grpcsharp_sizeof_grpc_event_delegate grpcsharp_sizeof_grpc_event; //Field offset: 0x1C8
	public readonly grpcsharp_completion_queue_create_async_delegate grpcsharp_completion_queue_create_async; //Field offset: 0x1D0
	public readonly grpcsharp_completion_queue_create_sync_delegate grpcsharp_completion_queue_create_sync; //Field offset: 0x1D8
	public readonly grpcsharp_completion_queue_shutdown_delegate grpcsharp_completion_queue_shutdown; //Field offset: 0x1E0
	public readonly grpcsharp_completion_queue_next_delegate grpcsharp_completion_queue_next; //Field offset: 0x1E8
	public readonly grpcsharp_completion_queue_pluck_delegate grpcsharp_completion_queue_pluck; //Field offset: 0x1F0
	public readonly grpcsharp_completion_queue_destroy_delegate grpcsharp_completion_queue_destroy; //Field offset: 0x1F8
	public readonly gprsharp_free_delegate gprsharp_free; //Field offset: 0x200
	public readonly grpcsharp_metadata_array_create_delegate grpcsharp_metadata_array_create; //Field offset: 0x208
	public readonly grpcsharp_metadata_array_add_delegate grpcsharp_metadata_array_add; //Field offset: 0x210
	public readonly grpcsharp_metadata_array_count_delegate grpcsharp_metadata_array_count; //Field offset: 0x218
	public readonly grpcsharp_metadata_array_get_key_delegate grpcsharp_metadata_array_get_key; //Field offset: 0x220
	public readonly grpcsharp_metadata_array_get_value_delegate grpcsharp_metadata_array_get_value; //Field offset: 0x228
	public readonly grpcsharp_metadata_array_destroy_full_delegate grpcsharp_metadata_array_destroy_full; //Field offset: 0x230
	public readonly grpcsharp_redirect_log_delegate grpcsharp_redirect_log; //Field offset: 0x238
	public readonly grpcsharp_native_callback_dispatcher_init_delegate grpcsharp_native_callback_dispatcher_init; //Field offset: 0x240
	public readonly grpcsharp_metadata_credentials_create_from_plugin_delegate grpcsharp_metadata_credentials_create_from_plugin; //Field offset: 0x248
	public readonly grpcsharp_metadata_credentials_notify_from_plugin_delegate grpcsharp_metadata_credentials_notify_from_plugin; //Field offset: 0x250
	public readonly grpcsharp_ssl_server_credentials_create_delegate grpcsharp_ssl_server_credentials_create; //Field offset: 0x258
	public readonly grpcsharp_server_credentials_release_delegate grpcsharp_server_credentials_release; //Field offset: 0x260
	public readonly grpcsharp_server_create_delegate grpcsharp_server_create; //Field offset: 0x268
	public readonly grpcsharp_server_register_completion_queue_delegate grpcsharp_server_register_completion_queue; //Field offset: 0x270
	public readonly grpcsharp_server_add_insecure_http2_port_delegate grpcsharp_server_add_insecure_http2_port; //Field offset: 0x278
	public readonly grpcsharp_server_add_secure_http2_port_delegate grpcsharp_server_add_secure_http2_port; //Field offset: 0x280
	public readonly grpcsharp_server_start_delegate grpcsharp_server_start; //Field offset: 0x288
	public readonly grpcsharp_server_request_call_delegate grpcsharp_server_request_call; //Field offset: 0x290
	public readonly grpcsharp_server_cancel_all_calls_delegate grpcsharp_server_cancel_all_calls; //Field offset: 0x298
	public readonly grpcsharp_server_shutdown_and_notify_callback_delegate grpcsharp_server_shutdown_and_notify_callback; //Field offset: 0x2A0
	public readonly grpcsharp_server_destroy_delegate grpcsharp_server_destroy; //Field offset: 0x2A8
	public readonly grpcsharp_call_auth_context_delegate grpcsharp_call_auth_context; //Field offset: 0x2B0
	public readonly grpcsharp_auth_context_peer_identity_property_name_delegate grpcsharp_auth_context_peer_identity_property_name; //Field offset: 0x2B8
	public readonly grpcsharp_auth_context_property_iterator_delegate grpcsharp_auth_context_property_iterator; //Field offset: 0x2C0
	public readonly grpcsharp_auth_property_iterator_next_delegate grpcsharp_auth_property_iterator_next; //Field offset: 0x2C8
	public readonly grpcsharp_auth_context_release_delegate grpcsharp_auth_context_release; //Field offset: 0x2D0
	public readonly grpcsharp_slice_buffer_create_delegate grpcsharp_slice_buffer_create; //Field offset: 0x2D8
	public readonly grpcsharp_slice_buffer_adjust_tail_space_delegate grpcsharp_slice_buffer_adjust_tail_space; //Field offset: 0x2E0
	public readonly grpcsharp_slice_buffer_slice_count_delegate grpcsharp_slice_buffer_slice_count; //Field offset: 0x2E8
	public readonly grpcsharp_slice_buffer_slice_peek_delegate grpcsharp_slice_buffer_slice_peek; //Field offset: 0x2F0
	public readonly grpcsharp_slice_buffer_reset_and_unref_delegate grpcsharp_slice_buffer_reset_and_unref; //Field offset: 0x2F8
	public readonly grpcsharp_slice_buffer_destroy_delegate grpcsharp_slice_buffer_destroy; //Field offset: 0x300
	public readonly gprsharp_now_delegate gprsharp_now; //Field offset: 0x308
	public readonly gprsharp_inf_future_delegate gprsharp_inf_future; //Field offset: 0x310
	public readonly gprsharp_inf_past_delegate gprsharp_inf_past; //Field offset: 0x318
	public readonly gprsharp_convert_clock_type_delegate gprsharp_convert_clock_type; //Field offset: 0x320
	public readonly gprsharp_sizeof_timespec_delegate gprsharp_sizeof_timespec; //Field offset: 0x328
	public readonly grpcsharp_test_callback_delegate grpcsharp_test_callback; //Field offset: 0x330
	public readonly grpcsharp_test_nop_delegate grpcsharp_test_nop; //Field offset: 0x338
	public readonly grpcsharp_test_override_method_delegate grpcsharp_test_override_method; //Field offset: 0x340
	public readonly grpcsharp_test_call_start_unary_echo_delegate grpcsharp_test_call_start_unary_echo; //Field offset: 0x348

	public NativeMethods(UnmanagedLibrary library) { }

	public NativeMethods(DllImportsFromStaticLib unusedInstance) { }

	public NativeMethods(DllImportsFromSharedLib unusedInstance) { }

	public NativeMethods(DllImportsFromSharedLib_x86 unusedInstance) { }

	public NativeMethods(DllImportsFromSharedLib_x64 unusedInstance) { }

	public NativeMethods(DllImportsFromSharedLib_arm64 unusedInstance) { }

	public NativeMethods(DllImportsFromSharedLib_x86_dll unusedInstance) { }

	public NativeMethods(DllImportsFromSharedLib_x64_dll unusedInstance) { }

	public static NativeMethods Get() { }

	private static T GetMethodDelegate(UnmanagedLibrary library) { }

	private static string RemoveStringSuffix(string str, string toRemove) { }

}

