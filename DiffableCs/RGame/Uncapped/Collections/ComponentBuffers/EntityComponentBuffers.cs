namespace Uncapped.Collections.ComponentBuffers;

public class EntityComponentBuffers
{
	public const uint InvalidEntityId = 4294967295; //Field offset: 0x0
	[CompilerGenerated]
	private uint <EntityId>k__BackingField; //Field offset: 0x10
	private IReadOnlySimFrameComponentBuffers _lastFrameBuffers; //Field offset: 0x18
	private IReadOnlySimFrameComponentBuffers _currentFrameBuffers; //Field offset: 0x20

	public uint ArmyId
	{
		 get { } //Length: 166
	}

	public private uint EntityId
	{
		[CompilerGenerated]
		 get { } //Length: 112
		[CompilerGenerated]
		private set { } //Length: 876
	}

	public Vector3 LocationAtFrameEnd
	{
		 get { } //Length: 286
	}

	public Vector3 LocationAtFrameStart
	{
		 get { } //Length: 243
	}

	public EntityState PrevState
	{
		 get { } //Length: 166
	}

	public Nullable<ResourceBuildingData> ResourceBuildingData
	{
		 get { } //Length: 154
	}

	public Quaternion RotationAtFrameEnd
	{
		 get { } //Length: 276
	}

	public Quaternion RotationAtFrameStart
	{
		 get { } //Length: 240
	}

	public EntityState State
	{
		 get { } //Length: 166
	}

	public Nullable<TechInfo> TechInfo
	{
		 get { } //Length: 154
	}

	public IntKey<UnitType> UnitType
	{
		 get { } //Length: 141
	}

	public Vector3 VelocityAtFrameEnd
	{
		 get { } //Length: 286
	}

	public EntityComponentBuffers() { }

	public uint get_ArmyId() { }

	[CompilerGenerated]
	public uint get_EntityId() { }

	public Vector3 get_LocationAtFrameEnd() { }

	public Vector3 get_LocationAtFrameStart() { }

	public EntityState get_PrevState() { }

	public Nullable<ResourceBuildingData> get_ResourceBuildingData() { }

	public Quaternion get_RotationAtFrameEnd() { }

	public Quaternion get_RotationAtFrameStart() { }

	public EntityState get_State() { }

	public Nullable<TechInfo> get_TechInfo() { }

	public IntKey<UnitType> get_UnitType() { }

	public Vector3 get_VelocityAtFrameEnd() { }

	public void Initialize(uint entityId, IReadOnlySimFrameComponentBuffers currentFrameBuffers) { }

	[CompilerGenerated]
	private void set_EntityId(uint value) { }

	public void SimFrameUpdate(IReadOnlySimFrameComponentBuffers lastFrameBuffers, IReadOnlySimFrameComponentBuffers currentFrameBuffers) { }

}

