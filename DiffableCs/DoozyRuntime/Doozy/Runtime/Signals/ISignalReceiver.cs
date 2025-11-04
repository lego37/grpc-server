namespace Doozy.Runtime.Signals;

public interface ISignalReceiver
{

	public bool isConnected
	{
		 get { } //Length: 0
	}

	public ProviderId providerId
	{
		 get { } //Length: 0
	}

	public SignalProvider providerReference
	{
		 get { } //Length: 0
	}

	public SignalStream stream
	{
		 get { } //Length: 0
	}

	public StreamConnection streamConnection
	{
		 get { } //Length: 0
	}

	public StreamId streamId
	{
		 get { } //Length: 0
	}

	public void Connect() { }

	public void Disconnect() { }

	public bool get_isConnected() { }

	public ProviderId get_providerId() { }

	public SignalProvider get_providerReference() { }

	public SignalStream get_stream() { }

	public StreamConnection get_streamConnection() { }

	public StreamId get_streamId() { }

	public void OnSignal(Signal signal) { }

}

