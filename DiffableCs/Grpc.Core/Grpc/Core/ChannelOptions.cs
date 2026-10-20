namespace Grpc.Core;

public static class ChannelOptions
{
	public const string SslTargetNameOverride = "grpc.ssl_target_name_override"; //Field offset: 0x0
	public const string Census = "grpc.census"; //Field offset: 0x0
	public const string MaxConcurrentStreams = "grpc.max_concurrent_streams"; //Field offset: 0x0
	public const string MaxReceiveMessageLength = "grpc.max_receive_message_length"; //Field offset: 0x0
	public const string MaxSendMessageLength = "grpc.max_send_message_length"; //Field offset: 0x0
	[Obsolete("Use MaxReceiveMessageLength instead.")]
	public const string MaxMessageLength = "grpc.max_receive_message_length"; //Field offset: 0x0
	public const string Http2InitialSequenceNumber = "grpc.http2.initial_sequence_number"; //Field offset: 0x0
	public const string DefaultAuthority = "grpc.default_authority"; //Field offset: 0x0
	public const string PrimaryUserAgentString = "grpc.primary_user_agent"; //Field offset: 0x0
	public const string SecondaryUserAgentString = "grpc.secondary_user_agent"; //Field offset: 0x0
	public const string SoReuseport = "grpc.so_reuseport"; //Field offset: 0x0

	internal static ChannelArgsSafeHandle CreateChannelArgs(ICollection<ChannelOption> options) { }

}

