namespace Uncapped;

public struct ConnectionStatusSignal
{
	[CompilerGenerated]
	private ConnectionStatus <Status>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private DisconnectContext <DisconnectContext>k__BackingField; //Field offset: 0x4

	public private DisconnectContext DisconnectContext
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private ConnectionStatus Status
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 3
		[CompilerGenerated]
		private set { } //Length: 3
	}

	public ConnectionStatusSignal(ConnectionStatus status, DisconnectContext disconnectContext) { }

	[CompilerGenerated]
	[IsReadOnly]
	public DisconnectContext get_DisconnectContext() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ConnectionStatus get_Status() { }

	[CompilerGenerated]
	private void set_DisconnectContext(DisconnectContext value) { }

	[CompilerGenerated]
	private void set_Status(ConnectionStatus value) { }

}

