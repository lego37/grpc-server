namespace Grpc.Core;

public class VerifyPeerContext
{
	[CompilerGenerated]
	private readonly string <TargetName>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <PeerPem>k__BackingField; //Field offset: 0x18

	public string PeerPem
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string TargetName
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	internal VerifyPeerContext(string targetName, string peerPem) { }

	[CompilerGenerated]
	public string get_PeerPem() { }

	[CompilerGenerated]
	public string get_TargetName() { }

}

