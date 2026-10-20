namespace Uncapped;

public class StaticEmitter : AmbientEmitter
{

	public StaticEmitter() { }

	public virtual Transform GetTransformByLabel(IntKey<TransformLabel> transformLabel, bool required) { }

}

