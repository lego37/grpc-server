namespace Doozy.Runtime.Signals;

public interface ISignalProvider
{

	public ProviderAttributes attributes
	{
		 get { } //Length: 0
	}

	public bool isConnected
	{
		 get { } //Length: 0
	}

	public SignalStream stream
	{
		 get { } //Length: 0
	}

	public void CloseStream() { }

	public ProviderAttributes get_attributes() { }

	public bool get_isConnected() { }

	public SignalStream get_stream() { }

	public void OpenStream() { }

	public bool SendSignal() { }

	public bool SendSignal(T signalValue) { }

}

