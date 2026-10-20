namespace Grpc.Core;

public abstract class ChannelCredentialsConfiguratorBase
{

	protected ChannelCredentialsConfiguratorBase() { }

	public abstract void SetCompositeCredentials(object state, ChannelCredentials channelCredentials, CallCredentials callCredentials) { }

	public abstract void SetInsecureCredentials(object state) { }

	public abstract void SetSslCredentials(object state, string rootCertificates, KeyCertificatePair keyCertificatePair, VerifyPeerCallback verifyPeerCallback) { }

}

