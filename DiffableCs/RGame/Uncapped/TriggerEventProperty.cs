namespace Uncapped;

public struct TriggerEventProperty : ISpawnPrefabEventProperty, IEventProperty
{
	public IntKey<EventRequirementDataElement> EventData; //Field offset: 0x0

	private override void Uncapped.ISpawnPrefabEventProperty.Apply(PoolObject<GameObject> spawned, EventContext eventContext) { }

}

