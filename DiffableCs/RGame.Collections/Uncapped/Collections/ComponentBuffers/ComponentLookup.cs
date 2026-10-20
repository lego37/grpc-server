namespace Uncapped.Collections.ComponentBuffers;

public class ComponentLookup
{
	private EntityIdSet[] _entitiesByValue; //Field offset: 0x10
	private IReadOnlyComponentBuffer<UInt32> _componentBuffer; //Field offset: 0x18

	public ComponentLookup(IReadOnlyComponentBuffer<UInt32> componentBuffer, uint maxValue) { }

	public ReadOnlySpan<UInt32> GetEntitiesByValue(uint value) { }

	public IReadOnlySet<UInt32> GetEntitySetByValue(uint value) { }

	private EntityIdSet GetOrCreateEntitySet(uint value) { }

	public void Rebuild() { }

}

