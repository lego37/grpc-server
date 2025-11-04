namespace Uncapped;

public interface IVisualEffectEventProperty : IEventProperty
{

	public void PostSpawnApply(EventContext eventContext, VisualEffect ve) { }

	public void PreSpawnApply(EventContext eventContext) { }

}

