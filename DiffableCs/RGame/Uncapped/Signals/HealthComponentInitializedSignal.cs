namespace Uncapped.Signals;

public struct HealthComponentInitializedSignal
{
	[CompilerGenerated]
	private readonly uint <EntityId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly HealthComponent <HealthComponent>k__BackingField; //Field offset: 0x8

	public uint EntityId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 3
	}

	public HealthComponent HealthComponent
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
	}

	public HealthComponentInitializedSignal(uint entityId, HealthComponent healthComponent) { }

	[CompilerGenerated]
	[IsReadOnly]
	public uint get_EntityId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public HealthComponent get_HealthComponent() { }

}

