namespace UnityEngine.VFX;

public struct VFXOutputEventArgs
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private readonly int <nameId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private readonly VFXEventAttribute <eventAttribute>k__BackingField; //Field offset: 0x8

	public VFXEventAttribute eventAttribute
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
	}

	public int nameId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 3
	}

	public VFXOutputEventArgs(int nameId, VFXEventAttribute eventAttribute) { }

	[CompilerGenerated]
	[IsReadOnly]
	public VFXEventAttribute get_eventAttribute() { }

	[CompilerGenerated]
	[IsReadOnly]
	public int get_nameId() { }

}

