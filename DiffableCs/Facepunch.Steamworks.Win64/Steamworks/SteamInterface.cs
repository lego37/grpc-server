namespace Steamworks;

internal abstract class SteamInterface
{
	public IntPtr Self; //Field offset: 0x10
	public IntPtr SelfGlobal; //Field offset: 0x18
	public IntPtr SelfServer; //Field offset: 0x20
	public IntPtr SelfClient; //Field offset: 0x28
	[CompilerGenerated]
	private bool <IsServer>k__BackingField; //Field offset: 0x30

	public private bool IsServer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public bool IsValid
	{
		 get { } //Length: 9
	}

	protected SteamInterface() { }

	[CompilerGenerated]
	public bool get_IsServer() { }

	public bool get_IsValid() { }

	public override IntPtr GetGlobalInterfacePointer() { }

	public override IntPtr GetServerInterfacePointer() { }

	public override IntPtr GetUserInterfacePointer() { }

	[CompilerGenerated]
	private void set_IsServer(bool value) { }

	internal void SetupInterface(bool gameServer) { }

	internal void ShutdownInterface() { }

}

